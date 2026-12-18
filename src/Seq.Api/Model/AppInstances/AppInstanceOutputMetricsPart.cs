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

namespace Seq.Api.Model.AppInstances
{
    /// <summary>
    /// Describes the events reaching being output from Seq through the app.
    /// </summary>
    public class AppInstanceOutputMetricsPart
    {
        /// <summary>
        /// The number of events per minute sent from Seq to the app. Includes streamed events (if enabled),
        /// manual invocations, and alert notifications. There may be some delay between dispatching an event, and
        /// it being processed by the app.
        /// </summary>
        public int DispatchedEventsPerMinute { get; set; }

        /// <summary>
        /// The number of events per minute that failed to reach the app from Seq. Includes streamed events (if enabled),
        /// manual invocations, and alert notifications. This value doesn't track events the app may have internally
        /// failed to process.
        /// </summary>
        public int FailedEventsPerMinute { get; set; }
    }
}
