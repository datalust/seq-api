// Copyright © Datalust and contributors.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Seq.Api.Serialization
{
    /// <summary>
    /// Reads values that are declared as <see cref="object"/> into plain .NET values, and writes values according
    /// to their runtime types. See <see cref="SeqApiJson"/> for the types that values are read as.
    /// </summary>
    class UntypedValueJsonConverter : JsonConverter<object>
    {
        public override object? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    return reader.GetString();

                case JsonTokenType.True:
                    return true;

                case JsonTokenType.False:
                    return false;

                case JsonTokenType.Null:
                    return null;

                case JsonTokenType.Number:
                    return ReadNumber(ref reader);

                case JsonTokenType.StartObject:
                {
                    var members = new Dictionary<string, object?>();
                    while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
                    {
                        var name = reader.GetString()!;
                        reader.Read();
                        members[name] = Read(ref reader, typeToConvert, options);
                    }

                    return members;
                }

                case JsonTokenType.StartArray:
                {
                    var elements = new List<object?>();
                    while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                        elements.Add(Read(ref reader, typeToConvert, options));

                    return elements;
                }

                default:
                    throw new JsonException($"Unexpected JSON token `{reader.TokenType}`.");
            }
        }

        static object ReadNumber(ref Utf8JsonReader reader)
        {
            if (reader.TryGetInt64(out var int64))
                return int64;

            var text = Encoding.UTF8.GetString(reader.HasValueSequence ? reader.ValueSequence.ToArray() : reader.ValueSpan.ToArray());
            if (text.IndexOfAny(['.', 'e', 'E']) == -1 &&
                BigInteger.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var bigInteger))
            {
                return bigInteger;
            }

            if (reader.TryGetDecimal(out var number))
                return number;

            return reader.GetDouble();
        }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
        {
            switch (value)
            {
                case string s:
                    writer.WriteStringValue(s);
                    break;

                case bool b:
                    writer.WriteBooleanValue(b);
                    break;

                case long l:
                    writer.WriteNumberValue(l);
                    break;

                case decimal d:
                    writer.WriteNumberValue(d);
                    break;

                // Written with a decimal place even when whole, as the server writes them: without one, the server
                // reads the value back as an integer. `NaN` and the infinities are left to the options.
                case double d when !double.IsNaN(d) && !double.IsInfinity(d):
                    WriteFloatingPoint(writer, d.ToString("R", CultureInfo.InvariantCulture));
                    break;

                case float f when !float.IsNaN(f) && !float.IsInfinity(f):
                    WriteFloatingPoint(writer, f.ToString("R", CultureInfo.InvariantCulture));
                    break;

                // System.Text.Json doesn't have a converter of its own for these.
                case BigInteger bigInteger:
                    writer.WriteRawValue(bigInteger.ToString(CultureInfo.InvariantCulture), skipInputValidation: true);
                    break;

                default:
                    var type = value.GetType();
                    if (type == typeof(object))
                    {
                        writer.WriteStartObject();
                        writer.WriteEndObject();
                    }
                    else
                    {
                        JsonSerializer.Serialize(writer, value, type, options);
                    }

                    break;
            }
        }

        static void WriteFloatingPoint(Utf8JsonWriter writer, string text)
        {
            if (text.IndexOfAny(['.', 'E', 'e']) == -1)
                text += ".0";

            writer.WriteRawValue(text, skipInputValidation: true);
        }
    }
}
