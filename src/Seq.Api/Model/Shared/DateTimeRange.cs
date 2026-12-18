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

namespace Seq.Api.Model.Shared
{
    /// <summary>
    /// A range represented by a start and end <see cref="DateTime"/>.
    /// </summary>
    public readonly struct DateTimeRangePart
    {
        /// <summary>
        /// The (inclusive) start of the range.
        /// </summary>
        public DateTime Start { get; }
        
        /// <summary>
        /// The (exclusive) end of the range.
        /// </summary>
        public DateTime End { get; }

        /// <summary>
        /// Construct a <see cref="DateTimeRangePart"/>.
        /// </summary>
        /// <param name="start">The (inclusive) start of the range.</param>
        /// <param name="end">The (exclusive) end of the range.</param>
        [JsonConstructor]
        public DateTimeRangePart(DateTime start, DateTime end)
        {
            Start = start;
            End = end;
        }
    }
}