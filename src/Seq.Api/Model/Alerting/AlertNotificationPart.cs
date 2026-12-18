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

using Seq.Api.Model.AppInstances;

namespace Seq.Api.Model.Alerting
{
    /// <summary>
    /// A record of the <see cref="NotificationChannelPart"/> that was notified of an alert occurrence.
    /// </summary>
    public class AlertNotificationPart
    {
        /// <summary>
        /// The <see cref="AppInstanceEntity" /> that was notified.
        /// This id is a historical record, so it may be for app instance that no longer exists.
        /// </summary>
        public string? HistoricalAppInstanceId { get; set; }
    }
}
