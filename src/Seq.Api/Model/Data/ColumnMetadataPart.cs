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

using System.Text.Json.Serialization;

namespace Seq.Api.Model.Data
{
    /// <summary>
    /// The metadata that can be reported for a column.
    /// </summary>
    public class ColumnMetadataPart
    {
        /// <summary>
        /// The error value for a column that is a `Bucket` expression.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public decimal? BucketErrorParameter { get; set; }
        
        /// <summary>
        /// The time grouping in ticks.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public decimal? IntervalTicks { get; set; }
    }
}