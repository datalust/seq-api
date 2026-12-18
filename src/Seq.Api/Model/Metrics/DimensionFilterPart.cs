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
/// A filter (requirement) applied to a metric dimension.
/// </summary>
public class DimensionFilterPart
{
    /// <summary>
    /// The dimension. See <see cref="MetricDimensionPart.Accessor"/>.
    /// </summary>
    public required string Accessor { get; set; }

    /// <summary>
    /// How the filter applies to the dimension.
    /// </summary>
    public DimensionFilterOperator Operator { get; set; }
    
    /// <summary>
    /// When <see cref="Operator"/> is <see cref="DimensionFilterOperator.Include"/> or
    /// <see cref="DimensionFilterOperator.Exclude"/>, the value included or excluded by the filter. Ignored otherwise.
    /// </summary>
    public object? Value { get; set; }
}