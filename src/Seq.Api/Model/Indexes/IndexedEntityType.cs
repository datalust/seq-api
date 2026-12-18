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

namespace Seq.Api.Model.Indexes
{
    /// <summary>
    /// The type of the index.
    /// </summary>
    public enum IndexedEntityType
    {
        /// <summary>
        /// A predicate index for a signal expression.
        /// </summary>
        Signal,
        
        /// <summary>
        /// An expression index.
        /// </summary>
        ExpressionIndex,
        
        /// <summary>
        /// A predicate index for an alert filter.
        /// </summary>
        Alert,
    }
}