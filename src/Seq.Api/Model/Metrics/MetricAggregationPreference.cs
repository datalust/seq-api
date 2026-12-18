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

namespace Seq.Api.Model.Metrics;

/// <summary>
/// The aggregate function(s) used when aggregating a metric by time interval for display.
/// </summary>
public enum MetricAggregationPreference
{
    /// <summary>
    /// The total count of observed values.
    /// </summary>
    Total,
    
    /// <summary>
    /// The sum of all observed values.
    /// </summary>
    Sum,
    
    /// <summary>
    /// The counts of values falling in each histogram bucket.
    /// </summary>
    BucketSum,
    
    /// <summary>
    /// The smallest observed value.
    /// </summary>
    Min,
    
    /// <summary>
    /// The center observed value.
    /// </summary>
    Mean,
    
    /// <summary>
    /// The largest observed value.
    /// </summary>
    Max,
    
    /// <summary>
    /// The set of values greater than a percentage of all other observed values.
    /// </summary>
    Percentiles,

    /// <summary>
    /// The middle observed value (the 50th percentile).
    /// </summary>
    Median
}