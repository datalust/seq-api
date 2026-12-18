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
/// A simplified representation of the expression encoded in a <see cref="DimensionFilterPart"/>.
/// </summary>
public enum DimensionFilterOperator
{
    /// <summary>
    /// The filter includes samples with <see cref="DimensionFilterPart.Value"/> for the dimension.
    /// </summary>
    Include,

    /// <summary>
    /// The filter excludes samples with <see cref="DimensionFilterPart.Value"/> for the dimension.
    /// </summary>
    Exclude,
    
    /// <summary>
    /// The filter includes samples with any value for the dimension.
    /// </summary>
    Has,
}