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
    /// An index over the event stream. May be one of several types discriminated by <see cref="IndexedEntityType"/>.
    /// </summary>
    public class IndexEntity: Entity
    {
        /// <summary>
        /// The `Id` of the associated entity (Signal, Alert or Expression index).
        /// </summary>
        public required string IndexedEntityId { get; set; }
        
        /// <summary>
        /// The type of this index.
        /// </summary>
        public IndexedEntityType IndexedEntityType { get; set; }

        /// <summary>
        /// The owner / creator of this index.
        /// </summary>
        public string? OwnerUsername { get; set; }

        /// <summary>
        /// The name of this index. May not be applicable to all index types.
        /// </summary>
        public string? Label { get; set; }

        /// <summary>
        /// The storage used by this index.
        /// </summary>
        public ulong StorageBytes { get; set; }

        /// <summary>
        /// If the last attempt at indexing failed to build this index.
        /// </summary>
        public bool IsIndexingFailing { get; set; }
    }
}
