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
using System.Net.WebSockets;
using System.Threading.Tasks;
using Seq.Api.Client;

namespace Seq.Api.Streams;

// Async enumerators and try/catch blocks don't play nicely together. These extensions help maintain the
// previous exception contract around API calls.
static class WebSocketTaskExtensions
{
    public static async Task<T> WithApiExceptions<T>(this Task<T> task)
    {
        await ((Task)task).WithApiExceptions();
        return task.Result;
    }

    public static async Task WithApiExceptions(this Task task)
    {
        try
        {
            await task;
        }
        catch (WebSocketException ex)
        {
            throw new SeqApiException($"The WebSocket API call failed ({ex.ErrorCode}/{ex.WebSocketErrorCode}).", ex);
        }
        catch (Exception ex)
        {
            throw new SeqApiException("The API call failed.", ex);
        }
    }
}