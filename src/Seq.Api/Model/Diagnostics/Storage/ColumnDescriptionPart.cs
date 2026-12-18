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
using System.Text.Json.Serialization;

namespace Seq.Api.Model.Diagnostics.Storage
{
    /// <summary>
    /// A description of a column in a rowset.
    /// </summary>
    public readonly struct ColumnDescriptionPart
    {
        /// <summary>
        /// A label for the column.
        /// </summary>
        public string Label { get; }
        
        /// <summary>
        /// Additional metadata describing the role of the column; this is separate from,
        /// but related to, the runtime type of the column values.
        /// </summary>
        public ColumnType Type { get; }

        /// <summary>
        /// Construct a <see cref="ColumnDescriptionPart"/>.
        /// </summary>
        /// <param name="label">A label for the column.</param>
        /// <param name="type">Additional metadata describing the role of the column; this is separate from,
        /// but related to, the runtime type of the column values.</param>
        [JsonConstructor]
        public ColumnDescriptionPart(string label, ColumnType type)
        {
            Label = label ?? throw new ArgumentNullException(nameof(label));
            Type = type;
        }
    }
}