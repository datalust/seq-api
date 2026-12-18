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

namespace Seq.Api.Model.Diagnostics
{
    /// <summary>
    /// Metrics related to cluster activity.
    /// </summary>
    public class ClusterMetricsPart
    {
        /// <summary>
        /// Construct a <see cref="ClusterMetricsPart"/>.
        /// </summary>
        public ClusterMetricsPart()
        {
        }

        /// <summary>
        /// A connection to the leader node was accepted.
        /// </summary>
        public ulong ConnectionAccepted { get; set; }
        
        /// <summary>
        /// A connection to the leader node was rejected due to an invalid authentication key.
        /// </summary>
        public ulong ConnectionInvalidKey { get; set; }
        
        /// <summary>
        /// A connection to the leader node was successfully authenticated and established.
        /// </summary>
        public ulong ConnectionEstablished { get; set; }
        
        /// <summary>
        /// A connection to the leader node was could not be established.
        /// </summary>
        public ulong ConnectionNotEstablished { get; set; }
    }
}