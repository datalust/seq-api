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
using System.Collections.Generic;
using Seq.Api.Model.LogEvents;
using Seq.Api.Model.Shared;

namespace Seq.Api.Model.Alerting
{
    /// <summary>
    /// An occurrence of an alert that triggered notifications.
    /// </summary>
    public class AlertOccurrencePart
    {
        /// <summary>
        /// The time when the alert was checked and triggered.
        /// </summary>
        public DateTime DetectedAt { get; set; }
        
        /// <summary>
        /// The time grouping that triggered the alert.
        /// </summary>
        public DateTimeRangePart DetectedOverRange { get; set; }

        /// <summary>
        /// The level of notifications sent for this instance.
        /// </summary>
        public LogEventLevel NotificationLevel { get; set; }

        /// <summary>
        /// The <see cref="NotificationChannelPart">NotificationChannelParts</see> that were alerted.
        /// </summary>
        public List<AlertNotificationPart> Notifications { get; set; } = new();
    }
}