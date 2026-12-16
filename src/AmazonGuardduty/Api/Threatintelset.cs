using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonGuardduty.Core;
using AmazonGuardduty.Core.Exceptions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Core.Request;
using AmazonGuardduty.Core.Response;
using AmazonGuardduty.Errors;
using AmazonGuardduty.Models;
using AmazonGuardduty.Requests.Threatintelset;

namespace AmazonGuardduty.Api;

public sealed class Threatintelset
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Threatintelset(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Threat Intel Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateThreatIntelSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateThreatIntelSet2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new ThreatIntelSet. ThreatIntelSets consist of known malicious IP addresses. GuardDuty generates findings based on ThreatIntelSets. Only users of the administrator account can use this operation.
    /// </remarks>
    public Task<CreateThreatIntelSetResponse> CreateThreatIntelSet2(CreateThreatIntelSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatintelset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateThreatIntelSetResponse>(),
            CreateThreatIntelSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Threat Intel Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateThreatIntelSetResponse"/> of <see cref="CreateThreatIntelSet2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a new ThreatIntelSet. ThreatIntelSets consist of known malicious IP addresses. GuardDuty generates findings based on ThreatIntelSets. Only users of the administrator account can use this operation.
    /// </remarks>
    public Task<ApiResult<CreateThreatIntelSetResponse, CreateThreatIntelSet2Error>> CreateThreatIntelSet2AsResult(CreateThreatIntelSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatintelset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateThreatIntelSetResponse>(),
            CreateThreatIntelSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Threat Intel Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteThreatIntelSet2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the ThreatIntelSet specified by the ThreatIntelSet ID.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteThreatIntelSet2(DeleteThreatIntelSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatintelset/{ThreatIntelSetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatIntelSetId", request.ThreatIntelSetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteThreatIntelSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Threat Intel Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteThreatIntelSet2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes the ThreatIntelSet specified by the ThreatIntelSet ID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteThreatIntelSet2Error>> DeleteThreatIntelSet2AsResult(DeleteThreatIntelSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatintelset/{ThreatIntelSetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatIntelSetId", request.ThreatIntelSetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteThreatIntelSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Threat Intel Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetThreatIntelSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetThreatIntelSet2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the ThreatIntelSet that is specified by the ThreatIntelSet ID.
    /// </remarks>
    public Task<GetThreatIntelSetResponse> GetThreatIntelSet2(GetThreatIntelSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatintelset/{ThreatIntelSetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatIntelSetId", request.ThreatIntelSetId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetThreatIntelSetResponse>(),
            GetThreatIntelSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Threat Intel Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetThreatIntelSetResponse"/> of <see cref="GetThreatIntelSet2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves the ThreatIntelSet that is specified by the ThreatIntelSet ID.
    /// </remarks>
    public Task<ApiResult<GetThreatIntelSetResponse, GetThreatIntelSet2Error>> GetThreatIntelSet2AsResult(GetThreatIntelSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatintelset/{ThreatIntelSetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatIntelSetId", request.ThreatIntelSetId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetThreatIntelSetResponse>(),
            GetThreatIntelSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Threat Intel Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThreatIntelSetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThreatIntelSets2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the ThreatIntelSets of the GuardDuty service specified by the detector ID. If you use this operation from a member account, the ThreatIntelSets associated with the administrator account are returned.
    /// </remarks>
    public Task<ListThreatIntelSetsResponse> ListThreatIntelSets2(ListThreatIntelSets2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatintelset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThreatIntelSetsResponse>(),
            ListThreatIntelSets2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Threat Intel Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThreatIntelSetsResponse"/> of <see cref="ListThreatIntelSets2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the ThreatIntelSets of the GuardDuty service specified by the detector ID. If you use this operation from a member account, the ThreatIntelSets associated with the administrator account are returned.
    /// </remarks>
    public Task<ApiResult<ListThreatIntelSetsResponse, ListThreatIntelSets2Error>> ListThreatIntelSets2AsResult(ListThreatIntelSets2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatintelset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThreatIntelSetsResponse>(),
            ListThreatIntelSets2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Threat Intel Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThreatIntelSet2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the ThreatIntelSet specified by the ThreatIntelSet ID.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateThreatIntelSet2(UpdateThreatIntelSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatintelset/{ThreatIntelSetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatIntelSetId", request.ThreatIntelSetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThreatIntelSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Threat Intel Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateThreatIntelSet2Error"/> instance.</returns>
    /// <remarks>
    /// Updates the ThreatIntelSet specified by the ThreatIntelSet ID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThreatIntelSet2Error>> UpdateThreatIntelSet2AsResult(UpdateThreatIntelSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatintelset/{ThreatIntelSetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatIntelSetId", request.ThreatIntelSetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThreatIntelSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
