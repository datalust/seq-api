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

namespace Seq.Api.Model.Apps
{
    /// <summary>
    /// Describes a value accepted for an <see cref="AppSettingPart"/> with type <c>Select</c>.
    /// </summary>
    public class AppSettingValuePart
    {
        /// <summary>
        /// The value accepted for the setting.
        /// </summary>
        public string? Value { get; set; }
        
        /// <summary>
        /// Optionally, a description of the value, which Seq will use as the value's label in the UI. By default,
        /// the <see cref="Value"/> will be used as the label.
        /// </summary>
        public string? Description { get; set; }
    }
}