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
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Seq.Api.Model;
using Seq.Api.Model.Root;
using Seq.Api.Serialization;
using System.Threading;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using Seq.Api.Model.Shared;
using Seq.Api.Streams;

namespace Seq.Api.Client;

/// <summary>
/// A low-level client that provides navigation over the linked resource structure of the Seq HTTP API.
/// </summary>
public sealed class SeqApiClient : IDisposable
{
    // Future versions of Seq may not completely support vN-1 features, however
    // providing this as an Accept header will ensure what compatibility is available
    // can be utilized.
    const string SeqApiVersionedMediaType = "application/vnd.datalust.seq.v15+json";
    const string ApiKeyHeaderName = "X-Seq-ApiKey";
    const string CsrfTokenHeaderName = "X-Seq-CsrfToken";
    
    readonly CookieContainer _cookies = new();

    /// <summary>
    /// Construct a <see cref="SeqApiClient"/>.
    /// </summary>
    /// <param name="serverUrl">The base URL of the Seq server.</param>
    /// <param name="apiKey">An API key to use when making requests to the server, if required.</param>
    /// <param name="createHttpMessageHandler">An optional callback to construct the HTTP message handler used when making requests
    /// to the Seq API. The callback receives a <see cref="CookieContainer"/> that is shared with WebSocket requests made by the client.</param>
    public SeqApiClient(string serverUrl, string? apiKey = null, Func<CookieContainer, HttpMessageHandler>? createHttpMessageHandler = null)
    {
        var httpMessageHandler = createHttpMessageHandler?.Invoke(_cookies) ??
#if SOCKETS_HTTP_HANDLER
                                 new SocketsHttpHandler { CookieContainer = _cookies };
#else
                                 new HttpClientHandler { CookieContainer = _cookies };
#endif
            
        ServerUrl = serverUrl ?? throw new ArgumentNullException(nameof(serverUrl));

        var baseAddress = serverUrl;
        if (!baseAddress.EndsWith("/", StringComparison.Ordinal))
            baseAddress += "/";

        HttpClient = new HttpClient(httpMessageHandler);
        HttpClient.BaseAddress = new Uri(baseAddress);
        HttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(SeqApiVersionedMediaType));

        if (!string.IsNullOrEmpty(apiKey))
            HttpClient.DefaultRequestHeaders.Add(ApiKeyHeaderName, apiKey);
    }

    /// <summary>
    /// The base URL of the Seq server.
    /// </summary>
    public string ServerUrl { get; }

    /// <summary>
    /// The HTTP client used when making requests to the Seq server. The HTTP client is configured with the server's base address, collects any cookies
    /// sent with responses from the API, and will send the appropriate <c>Accept</c> and <c>X-Seq-ApiKey</c> headers by default.
    /// </summary>
    public HttpClient HttpClient { get; }

    /// <summary>
    /// Get the root entity describing the server and providing links to other resources available from the API.
    /// </summary>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>The root entity.</returns>
    public Task<RootEntity> GetRootAsync(CancellationToken cancellationToken = default)
    {
        return HttpGetAsync<RootEntity>("api", cancellationToken);
    }

    /// <summary>
    /// Issue a <c>GET</c> request returning a <typeparamref name="TEntity"/> by following the <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type into which the response should be deserialized.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>The response entity.</returns>
    public Task<TEntity> GetAsync<TEntity>(ILinked entity, string link, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        return HttpGetAsync<TEntity>(linkUri, cancellationToken);
    }

    // Like `GetAsync()`, but permits the server to respond with a JSON `null`.
    internal async Task<TEntity?> GetOrNullAsync<TEntity>(ILinked entity, string link, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        var linkUri = ResolveLink(entity, link, parameters);
        var request = new HttpRequestMessage(HttpMethod.Get, linkUri);
        var stream = await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
        return Deserialize<TEntity>(stream);
    }

    /// <summary>
    /// Issue a <c>GET</c> request returning a string by following the <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>The response as a string.</returns>
    public Task<string> GetStringAsync(ILinked entity, string link, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        return HttpGetStringAsync(linkUri, cancellationToken);
    }

    /// <summary>
    /// Issue a <c>GET</c> request returning a list of <typeparamref name="TEntity"/> by following the <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type into which the response items should be deserialized.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>The response entities.</returns>
    public Task<List<TEntity>> ListAsync<TEntity>(ILinked entity, string link, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        return HttpGetAsync<List<TEntity>>(linkUri, cancellationToken);
    }

    /// <summary>
    /// Issue a <c>POST</c> request accepting a serialized <typeparamref name="TEntity"/> to a <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type that will be serialized into the request payload.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="content">The request content.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>A task that signals request completion.</returns>
    public async Task PostAsync<TEntity>(ILinked entity, string link, TEntity content, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        var request = new HttpRequestMessage(HttpMethod.Post, linkUri) { Content = MakeJsonContent(content) };
        var stream = await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
        using var reader = new StreamReader(stream);
        await reader.ReadToEndAsync(
#if CANCELABLE_ASYNC_READ
            cancellationToken
#endif
            ).ConfigureAwait(false);
    }

    /// <summary>
    /// Issue a <c>POST</c> request accepting a serialized <typeparamref name="TEntity"/> and returning a <typeparamref name="TResponse"/> by following <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type that will be serialized into the request payload.</typeparam>
    /// <typeparam name="TResponse">The entity type into which the response should be deserialized.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="content">The request content.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>The response entity.</returns>
    public async Task<TResponse> PostAsync<TEntity, TResponse>(ILinked entity, string link, TEntity content, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        var request = new HttpRequestMessage(HttpMethod.Post, linkUri) { Content = MakeJsonContent(content) };
        var stream = await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
        return DeserializeRequired<TResponse>(stream);
    }
    
    // Callers are expected to derive 400 error information from the response stream. All other result status codes throw.
    internal async Task<TResponse> TryPostAsync<TEntity, TResponse>(ILinked entity, string link, TEntity content, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        var request = new HttpRequestMessage(HttpMethod.Post, linkUri) { Content = MakeJsonContent(content) };
        var stream = await HttpTrySendAsync(request, cancellationToken).ConfigureAwait(false);
        return DeserializeRequired<TResponse>(stream);
    }
    /// <summary>
    /// Issue a <c>POST</c> request accepting a serialized <typeparamref name="TEntity"/> and returning a string by following <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type that will be serialized into the request payload.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="content">The request content.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>The response string.</returns>
    public async Task<string> PostReadStringAsync<TEntity>(ILinked entity, string link, TEntity content, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        var request = new HttpRequestMessage(HttpMethod.Post, linkUri) { Content = MakeJsonContent(content) };
        var stream = await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync(
#if CANCELABLE_ASYNC_READ
            cancellationToken
#endif
            ).ConfigureAwait(false);
    }

    /// <summary>
    /// Issue a <c>POST</c> request accepting a serialized <typeparamref name="TEntity"/> and returning a stream by following <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type that will be serialized into the request payload.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="content">The request content.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>The response stream.</returns>
    public async Task<Stream> PostReadStreamAsync<TEntity>(ILinked entity, string link, TEntity content, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        var request = new HttpRequestMessage(HttpMethod.Post, linkUri) { Content = MakeJsonContent(content) };
        return await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Issue a <c>PUT</c> request accepting a serialized <typeparamref name="TEntity"/> to a <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type that will be serialized into the request payload.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="content">The request content.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>A task that signals request completion.</returns>
    public async Task PutAsync<TEntity>(ILinked entity, string link, TEntity content, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        var request = new HttpRequestMessage(HttpMethod.Put, linkUri) { Content = MakeJsonContent(content) };
        var stream = await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
        using var reader = new StreamReader(stream);
        await reader.ReadToEndAsync(
#if CANCELABLE_ASYNC_READ
                cancellationToken
#endif
            ).ConfigureAwait(false);
    }

    /// <summary>
    /// Issue a <c>DELETE</c> request accepting a serialized <typeparamref name="TEntity"/> to a <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type that will be serialized into the request payload.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="content">The request content.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>A task that signals request completion.</returns>
    public async Task DeleteAsync<TEntity>(ILinked entity, string link, TEntity content, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        var request = new HttpRequestMessage(HttpMethod.Delete, linkUri) { Content = MakeJsonContent(content) };
        var stream = await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
        using var reader = new StreamReader(stream);
        await reader.ReadToEndAsync(
#if CANCELABLE_ASYNC_READ
            cancellationToken
#endif
            ).ConfigureAwait(false);
    }

    /// <summary>
    /// Issue a <c>DELETE</c> request accepting a serialized <typeparamref name="TEntity"/> to a <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity type that will be serialized into the request payload.</typeparam>
    /// <typeparam name="TResponse">The entity type into which the response should be deserialized.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="content">The request content.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>The response entity.</returns>
    public async Task<TResponse> DeleteAsync<TEntity, TResponse>(ILinked entity, string link, TEntity content, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        var linkUri = ResolveLink(entity, link, parameters);
        var request = new HttpRequestMessage(HttpMethod.Delete, linkUri) { Content = MakeJsonContent(content) };
        var stream = await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
        return DeserializeRequired<TResponse>(stream);
    }

    /// <summary>
    /// Connect to a WebSocket at the address specified by following <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The type of the values received over the websocket.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>A stream of values from the websocket.</returns>
    public IAsyncEnumerable<TEntity> StreamAsync<TEntity>(ILinked entity, string link, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        return WebSocketStreamAsync<NoMessage, TEntity>(entity, link, default, parameters, delegate { }, DeserializeRequired<TEntity>, cancellationToken);
    }

    /// <summary>
    /// Connect to a WebSocket at the address specified by following <paramref name="link"/> from <paramref name="entity"/>.
    /// When the WebSocket opens, a single message <paramref name="message"/> is sent, and then messages received on
    /// socket are returned.
    /// </summary>
    /// <typeparam name="TEntity">The type of the values received over the websocket.</typeparam>
    /// <typeparam name="TMessage">The type of message to send.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="message">The message to send at establishment of the WebSocket connection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>A stream of values from the websocket.</returns>
    public IAsyncEnumerable<TEntity> StreamSendAsync<TMessage, TEntity>(ILinked entity, string link, TMessage message, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        return WebSocketStreamAsync(entity, link, message, parameters, (stream, m) => JsonSerializer.Serialize(stream, m, m?.GetType() ?? typeof(TMessage), SeqApiJson.Options), DeserializeRequired<TEntity>, cancellationToken);
    }

    /// <summary>
    /// Connect to a WebSocket at the address specified by following <paramref name="link"/> from <paramref name="entity"/>.
    /// </summary>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>A stream of raw messages from the websocket.</returns>
    public IAsyncEnumerable<string> StreamTextAsync(ILinked entity, string link, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        return WebSocketStreamAsync<NoMessage, string>(entity, link, default, parameters, delegate { }, ReadText, cancellationToken);
    }
        
    /// <summary>
    /// Connect to a WebSocket at the address specified by following <paramref name="link"/> from <paramref name="entity"/>.
    /// When the WebSocket opens, a single message <paramref name="message"/> is sent, and then messages received on
    /// socket are returned.
    /// </summary>
    /// <typeparam name="TMessage">The type of message to send.</typeparam>
    /// <param name="entity">An entity previously retrieved from the API.</param>
    /// <param name="link">The name of the outbound link template present in <paramref name="entity"/>'s <see cref="ILinked.Links"/> collection.</param>
    /// <param name="message">The message to send at establishment of the WebSocket connection.</param>
    /// <param name="parameters">Named parameters to substitute into the link template, if required.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> supporting cancellation.</param>
    /// <returns>A stream of raw messages from the websocket.</returns>
    public IAsyncEnumerable<string> StreamTextSendAsync<TMessage>(ILinked entity, string link, TMessage message, IDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        return WebSocketStreamAsync(entity, link, message, parameters, delegate { }, ReadText, cancellationToken);
    }

    readonly struct NoMessage
    {
        // Type marker only.
    }

    async IAsyncEnumerable<T> WebSocketStreamAsync<TMessage, T>(ILinked entity, string link, TMessage message, IDictionary<string, object?>? parameters, Action<Stream, TMessage> serialize, Func<MemoryStream, T> deserialize, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var linkUri = EnsureAbsoluteWebSocketUri(ResolveLink(entity, link, parameters), HttpClient.BaseAddress!);

        using var socket = new ClientWebSocket();
            
#if WEBSOCKET_USE_HTTPCLIENT
        await socket.ConnectAsync(new Uri(linkUri), HttpClient, cancellationToken).WithApiExceptions().ConfigureAwait(false);
#else
        socket.Options.Cookies = _cookies;

        foreach (var header in HttpClient.DefaultRequestHeaders)
        {
            // ReSharper disable once InvokeAsExtensionMethod
            socket.Options.SetRequestHeader(header.Key, System.Linq.Enumerable.FirstOrDefault(header.Value));
        }

        await socket.ConnectAsync(new Uri(linkUri), cancellationToken).WithApiExceptions()
            .ConfigureAwait(false);
#endif
        
        var buffer = new byte[16 * 1024];
        using var current = new MemoryStream();

        if (message is not NoMessage)
        {
            serialize(current, message);
            await socket.SendAsync(new ArraySegment<byte>(current.GetBuffer(), 0, (int)current.Length),
                WebSocketMessageType.Text, true, cancellationToken).WithApiExceptions().ConfigureAwait(false);
            current.Position = 0;
            current.SetLength(0);
        }

        while (socket.State == WebSocketState.Open)
        {
            cancellationToken.ThrowIfCancellationRequested();
                
            var received = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken).WithApiExceptions().ConfigureAwait(false);
            if (received.MessageType == WebSocketMessageType.Close)
            {
                if (socket.State != WebSocketState.Closed)
                    await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", cancellationToken).WithApiExceptions().ConfigureAwait(false);

                if (received.CloseStatus != WebSocketCloseStatus.NormalClosure)
                {
                    throw new SeqApiException(received.CloseStatusDescription ?? received.CloseStatus.ToString()!);
                }
            }
            else
            {
                current.Write(buffer, 0, received.Count);

                if (received.EndOfMessage)
                {
                    current.Position = 0;
                    var value = deserialize(current);

                    current.SetLength(0);

                    yield return value;
                }
            }
        }
    }

    async Task<T> HttpGetAsync<T>(string url, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        var stream = await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
        return DeserializeRequired<T>(stream);
    }

    internal static T DeserializeRequired<T>(string json) =>
        RequireResult(json.Length == 0 ? default : JsonSerializer.Deserialize<T>(json, SeqApiJson.Options));

    static T DeserializeRequired<T>(Stream stream) => RequireResult(Deserialize<T>(stream));

    static T RequireResult<T>(T? result)
    {
        if (result == null)
            throw new SeqApiException($"The Seq API returned a null {typeof(T).Name} response.");
        return result;
    }

    static T? Deserialize<T>(Stream stream)
    {
        // An empty body is read as `null`, as it was by Newtonsoft.Json, rather than being malformed JSON.
        if (stream.CanSeek && stream.Position == stream.Length)
            return default;

        return JsonSerializer.Deserialize<T>(stream, SeqApiJson.Options);
    }

    static string ReadText(MemoryStream message) =>
        Encoding.UTF8.GetString(message.GetBuffer(), (int)message.Position, (int)(message.Length - message.Position));

    async Task<string> HttpGetStringAsync(string url, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        var stream = await HttpSendAsync(request, cancellationToken).ConfigureAwait(false);
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync(
#if CANCELABLE_ASYNC_READ
            cancellationToken
#endif
            ).ConfigureAwait(false);
    }

    // Throws on 5xx errors; callers are expected to derive 400 error information from the response stream.
    async Task<Stream> HttpTrySendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        return await HttpSendAsyncCore(request, throwOn400: false, cancellationToken);
    }

    async Task<Stream> HttpSendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        return await HttpSendAsyncCore(request, throwOn400: true, cancellationToken);
    }

    async Task<Stream> HttpSendAsyncCore(HttpRequestMessage request, bool throwOn400, CancellationToken cancellationToken)
    {
        var response = await HttpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var stream = await response.Content.ReadAsStreamAsync(
#if CANCELABLE_ASYNC_READ
            cancellationToken
#endif
            ).ConfigureAwait(false);

        if (response.IsSuccessStatusCode || (!throwOn400 && response.StatusCode == HttpStatusCode.BadRequest))
        {
            return stream;
        }

        ErrorPart? error = null;
        try
        {
            error = Deserialize<ErrorPart>(stream);
        }
        // ReSharper disable once EmptyGeneralCatchClause
        catch { }

        var exceptionMessage = $"The Seq request failed ({(int)response.StatusCode}/{response.StatusCode}).";
        if (error?.Error != null)
            exceptionMessage += $" {error.Error}";

        throw new SeqApiException(exceptionMessage, response.StatusCode);
    }

    static StringContent MakeJsonContent(object? content)
    {
        // Written as the value's runtime type, so that a subtype's members are included.
        var json = JsonSerializer.Serialize(content, content?.GetType() ?? typeof(object), SeqApiJson.Options);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    static string ResolveLink(ILinked entity, string link, IDictionary<string, object?>? parameters = null)
    {
        if (!entity.Links.TryGetValue(link, out var linkItem))
            throw new NotSupportedException($"The requested link `{link}` isn't available on entity `{entity}`.");

        return linkItem.GetUri(parameters);
    }

    /// <inheritdoc/>>
    public void Dispose()
    {
        HttpClient.Dispose();
    }
        
    static string EnsureAbsoluteWebSocketUri(string target, Uri apiBaseAddress)
    {
        UriBuilder absoluteUnknownScheme;
        
        if (new Uri(target, UriKind.RelativeOrAbsolute).IsAbsoluteUri)
        {
            absoluteUnknownScheme = new UriBuilder(target);
        }
        else
        {
            var combined = apiBaseAddress.ToString();
            combined = combined.TrimEnd('/');
            if (!target.StartsWith(
#if STRING_STARTSWITH_CHAR
                    '/'
#else
                    "/"
#endif
                    ))
                combined += '/';
            combined += target;
            
            absoluteUnknownScheme = new UriBuilder(combined);
        }

        absoluteUnknownScheme.Scheme = absoluteUnknownScheme.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) ||
                                       absoluteUnknownScheme.Scheme.Equals("ws", StringComparison.OrdinalIgnoreCase) ? 
            "ws" : "wss";

        return absoluteUnknownScheme.ToString();
    }

    internal void UpdateCsrfToken(string? csrfToken)
    {
        HttpClient.DefaultRequestHeaders.Remove(CsrfTokenHeaderName);
            
        if (!string.IsNullOrEmpty(csrfToken))
        {
            HttpClient.DefaultRequestHeaders.Add(CsrfTokenHeaderName, csrfToken);
        }
    }
}
