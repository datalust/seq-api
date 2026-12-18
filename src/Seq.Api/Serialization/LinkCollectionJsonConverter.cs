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
using System.Text.Json;
using System.Text.Json.Serialization;
using Seq.Api.Model;

namespace Seq.Api.Serialization
{
    /// <summary>
    /// Reads and writes a <see cref="LinkCollection"/> as a map of link names to URI templates.
    /// </summary>
    class LinkCollectionJsonConverter : JsonConverter<LinkCollection>
    {
        public override bool HandleNull => true;

        public override LinkCollection Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return new LinkCollection();

            if (reader.TokenType != JsonTokenType.StartObject)
                throw new JsonException("Links are expected to be an object.");

            var links = new LinkCollection();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                var name = reader.GetString()!;
                reader.Read();

                if (reader.TokenType != JsonTokenType.String)
                    throw new JsonException($"The link `{name}` is not a string.");

                links[name] = new Link(reader.GetString()!);
            }

            return links;
        }

        public override void Write(Utf8JsonWriter writer, LinkCollection? value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStartObject();

            foreach (var link in value)
                writer.WriteString(link.Key, link.Value.Template);

            writer.WriteEndObject();
        }
    }
}
