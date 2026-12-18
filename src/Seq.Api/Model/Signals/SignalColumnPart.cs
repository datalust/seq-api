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

namespace Seq.Api.Model.Signals
{
    /// <summary>
    /// An expression that will be displayed as a column when a signal
    /// including it is selected.
    /// </summary>
    public class SignalColumnPart
    {
        /// <summary>
        /// The expression to show as a column.
        /// </summary>
        public string? Expression { get; set; }
    }
}
