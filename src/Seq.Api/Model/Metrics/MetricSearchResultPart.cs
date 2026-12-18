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

using System.Collections.Generic;

namespace Seq.Api.Model.Metrics;

/// <summary>
/// The result of a metric search.
/// </summary>
public class MetricSearchResultPart
{
    /// <summary>
    /// The metrics matched by the search.
    /// </summary>
    public List<MetricPart> Metrics { get; set; } = [];

    /// <summary>
    /// The subset of each included metric's <see cref="MetricPart.Condition"/> not derived
    /// from <see cref="MetricPart.GroupKey"/>, if any. Note that this does not
    /// need to be included when retrieving samples for the metric: this field is supplied so that additional queries
    /// can be generated utilizing the same data condition in the way already facilitated for groupings by
    /// the <see cref="MetricPart.GroupKey"/> property.
    /// </summary>
    public string? NonGroupingCondition { get; set; }
}