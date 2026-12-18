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

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
#if !NET6_0
using System.Text.Json.Serialization.Metadata;
#endif

namespace Seq.Api.Serialization
{
    /// <summary>
    /// The System.Text.Json configuration that the Seq API client reads and writes the API's model types with.
    /// </summary>
    /// <remarks>
    /// <para>Members are written under their declared names, and matched without regard to case. Enums are
    /// written and read as their names.</para>
    /// <para>Values of members that are declared as <see cref="object"/>, such as event property values and
    /// query result rows, are read as plain .NET values: <see cref="string"/>, <see cref="bool"/>,
    /// <see cref="long"/> (or <see cref="System.Numerics.BigInteger"/> for larger whole numbers),
    /// <see cref="decimal"/> (or <see cref="double"/> beyond its range), <c>Dictionary&lt;string, object?&gt;</c>
    /// for objects, and <c>List&lt;object?&gt;</c> for arrays. Strings that look like dates are left as strings.</para>
    /// <para>Responses are read leniently, so that the client works with servers older and newer than itself:
    /// unknown members are ignored, and members that the model marks as <c>required</c> may be missing.</para>
    /// </remarks>
    public static class SeqApiJson
    {
        // Event property values may be nested up to 64 levels below the entity and property that carry them.
        const int MaxDepth = 128;

        /// <summary>
        /// The options. To change them, make a copy with
        /// <see cref="JsonSerializerOptions(JsonSerializerOptions)"/>.
        /// </summary>
        public static JsonSerializerOptions Options { get; } = CreateOptions();

        static JsonSerializerOptions CreateOptions()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                PropertyNameCaseInsensitive = true,
                IncludeFields = true,

                // The server's own responses aren't escaped beyond what JSON requires, and neither are requests.
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                MaxDepth = MaxDepth,

                // `NaN` and the infinities, which JSON numbers can't represent, are strings.
                NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,

#if !NET6_0
                TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { AllowMissingRequiredMembers } },
#endif
                Converters =
                {
                    new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false),
                    new UntypedValueJsonConverter()
                }
            };

#if !NET6_0
            options.MakeReadOnly();
#endif
            return options;
        }

#if !NET6_0
        // C# `required` members describe what the server needs in a request body; a response from a server
        // that predates one of them won't include it.
        static void AllowMissingRequiredMembers(JsonTypeInfo typeInfo)
        {
            if (typeInfo.Kind != JsonTypeInfoKind.Object)
                return;

            foreach (var property in typeInfo.Properties)
                property.IsRequired = false;
        }
#endif
    }
}
