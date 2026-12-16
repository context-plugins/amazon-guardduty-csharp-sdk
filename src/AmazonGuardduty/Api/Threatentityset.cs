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
using AmazonGuardduty.Requests.Threatentityset;

namespace AmazonGuardduty.Api;

public sealed class Threatentityset
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Threatentityset(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Threat Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateThreatEntitySetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateThreatEntitySetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new threat entity set. In a threat entity set, you can provide known malicious threat entities for your Amazon Web Services environment. GuardDuty generates findings based on the entries in the threat entity sets. Only users of the administrator account can manage entity sets, which automatically apply to member accounts.
    /// </remarks>
    public Task<CreateThreatEntitySetResponse> CreateThreatEntitySet(CreateThreatEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatentityset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateThreatEntitySetResponse>(),
            CreateThreatEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Threat Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateThreatEntitySetResponse"/> of <see cref="CreateThreatEntitySetError"/> instance.</returns>
    /// <remarks>
    /// Creates a new threat entity set. In a threat entity set, you can provide known malicious threat entities for your Amazon Web Services environment. GuardDuty generates findings based on the entries in the threat entity sets. Only users of the administrator account can manage entity sets, which automatically apply to member accounts.
    /// </remarks>
    public Task<ApiResult<CreateThreatEntitySetResponse, CreateThreatEntitySetError>> CreateThreatEntitySetAsResult(CreateThreatEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatentityset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateThreatEntitySetResponse>(),
            CreateThreatEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Threat Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteThreatEntitySetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the threat entity set that is associated with the specified threatEntitySetId.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteThreatEntitySet(DeleteThreatEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatentityset/{ThreatEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatEntitySetId", request.ThreatEntitySetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteThreatEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Threat Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteThreatEntitySetError"/> instance.</returns>
    /// <remarks>
    /// Deletes the threat entity set that is associated with the specified threatEntitySetId.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteThreatEntitySetError>> DeleteThreatEntitySetAsResult(DeleteThreatEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatentityset/{ThreatEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatEntitySetId", request.ThreatEntitySetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteThreatEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Threat Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetThreatEntitySetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetThreatEntitySetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the threat entity set associated with the specified threatEntitySetId.
    /// </remarks>
    public Task<GetThreatEntitySetResponse> GetThreatEntitySet(GetThreatEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatentityset/{ThreatEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatEntitySetId", request.ThreatEntitySetId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetThreatEntitySetResponse>(),
            GetThreatEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Threat Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetThreatEntitySetResponse"/> of <see cref="GetThreatEntitySetError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the threat entity set associated with the specified threatEntitySetId.
    /// </remarks>
    public Task<ApiResult<GetThreatEntitySetResponse, GetThreatEntitySetError>> GetThreatEntitySetAsResult(GetThreatEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatentityset/{ThreatEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatEntitySetId", request.ThreatEntitySetId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetThreatEntitySetResponse>(),
            GetThreatEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Threat Entity Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThreatEntitySetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThreatEntitySetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the threat entity sets associated with the specified GuardDuty detector ID. If you use this operation from a member account, the threat entity sets that are returned as a response, belong to the administrator account.
    /// </remarks>
    public Task<ListThreatEntitySetsResponse> ListThreatEntitySets(ListThreatEntitySetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatentityset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThreatEntitySetsResponse>(),
            ListThreatEntitySetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Threat Entity Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThreatEntitySetsResponse"/> of <see cref="ListThreatEntitySetsError"/> instance.</returns>
    /// <remarks>
    /// Lists the threat entity sets associated with the specified GuardDuty detector ID. If you use this operation from a member account, the threat entity sets that are returned as a response, belong to the administrator account.
    /// </remarks>
    public Task<ApiResult<ListThreatEntitySetsResponse, ListThreatEntitySetsError>> ListThreatEntitySetsAsResult(ListThreatEntitySetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatentityset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThreatEntitySetsResponse>(),
            ListThreatEntitySetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Threat Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThreatEntitySetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the threat entity set associated with the specified threatEntitySetId.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateThreatEntitySet(UpdateThreatEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/threatentityset/{ThreatEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatEntitySetId", request.ThreatEntitySetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThreatEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Threat Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateThreatEntitySetError"/> instance.</returns>
    /// <remarks>
    /// Updates the threat entity set associated with the specified threatEntitySetId.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThreatEntitySetError>> UpdateThreatEntitySetAsResult(UpdateThreatEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/threatentityset/{ThreatEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("ThreatEntitySetId", request.ThreatEntitySetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThreatEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
