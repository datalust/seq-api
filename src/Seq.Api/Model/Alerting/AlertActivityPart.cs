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

// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace Seq.Api.Model.Alerting
{
    /// <summary>
    /// A summary of recent activity on an alert.
    /// </summary>
    
    public class AlertActivityPart
    {
        /// <summary>
        /// When the last check for the alert was performed.
        /// </summary>
        public DateTime? LastCheck { get; set; }
        
        /// <summary>
        /// Whether or not the last check triggered any notifications.
        /// </summary>
        public bool LastCheckTriggered { get; set; }
        
        /// <summary>
        /// Any failures that prevented the last check from completing successfully.
        /// These failures indicate a problem with the alert itself, not with the
        /// data being monitored.
        ///
        /// A value of <c>null</c> indicates the last check succeeded.
        /// </summary>
        public List<string>? LastCheckFailures { get; set; }
        
        /// <summary>
        /// When the alert may be checked again after being triggered.
        /// </summary>
        public DateTime? SuppressedUntil { get; set; }
        
        /// <summary>
        /// The most recent occurrences of the alert that triggered notifications.
        /// </summary>
        public List<AlertOccurrencePart> RecentOccurrences { get; set; } = new();

        /// <summary>
        /// Minimal metrics for the most recent occurrences of the alert that triggered notifications.
        /// The metrics in this list are a superset of <see cref="RecentOccurrences"/>.
        /// </summary>
        public List<AlertOccurrenceRangePart> RecentOccurrenceRanges { get; set; } =
            new();

        /// <summary>
        /// The number of times this alert has been triggered since its creation.
        /// </summary>
        public int TotalOccurrences { get; set; }

        /// <summary>
        /// The detection time of the most recent occurrence not included in <see cref="RecentOccurrences"/>.
        /// </summary>
        public DateTime? LastEarlierOccurrence { get; set; }
    }
}
