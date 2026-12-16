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
using AmazonGuardduty.Requests.Trustedentityset;

namespace AmazonGuardduty.Api;

public sealed class Trustedentityset
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Trustedentityset(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Trusted Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateTrustedEntitySetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTrustedEntitySetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new trusted entity set. In the trusted entity set, you can provide IP addresses and domains that you believe are secure for communication in your Amazon Web Services environment. GuardDuty will not generate findings for the entries that are specified in a trusted entity set. At any given time, you can have only one trusted entity set. Only users of the administrator account can manage the entity sets, which automatically apply to member accounts.
    /// </remarks>
    public Task<CreateTrustedEntitySetResponse> CreateTrustedEntitySet(CreateTrustedEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/trustedentityset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTrustedEntitySetResponse>(),
            CreateTrustedEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Trusted Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateTrustedEntitySetResponse"/> of <see cref="CreateTrustedEntitySetError"/> instance.</returns>
    /// <remarks>
    /// Creates a new trusted entity set. In the trusted entity set, you can provide IP addresses and domains that you believe are secure for communication in your Amazon Web Services environment. GuardDuty will not generate findings for the entries that are specified in a trusted entity set. At any given time, you can have only one trusted entity set. Only users of the administrator account can manage the entity sets, which automatically apply to member accounts.
    /// </remarks>
    public Task<ApiResult<CreateTrustedEntitySetResponse, CreateTrustedEntitySetError>> CreateTrustedEntitySetAsResult(CreateTrustedEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/trustedentityset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTrustedEntitySetResponse>(),
            CreateTrustedEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Trusted Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTrustedEntitySetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the trusted entity set that is associated with the specified trustedEntitySetId.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteTrustedEntitySet(DeleteTrustedEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/trustedentityset/{TrustedEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("TrustedEntitySetId", request.TrustedEntitySetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteTrustedEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Trusted Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteTrustedEntitySetError"/> instance.</returns>
    /// <remarks>
    /// Deletes the trusted entity set that is associated with the specified trustedEntitySetId.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteTrustedEntitySetError>> DeleteTrustedEntitySetAsResult(DeleteTrustedEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/trustedentityset/{TrustedEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("TrustedEntitySetId", request.TrustedEntitySetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteTrustedEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Trusted Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTrustedEntitySetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTrustedEntitySetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the trusted entity set associated with the specified trustedEntitySetId.
    /// </remarks>
    public Task<GetTrustedEntitySetResponse> GetTrustedEntitySet(GetTrustedEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/trustedentityset/{TrustedEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("TrustedEntitySetId", request.TrustedEntitySetId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTrustedEntitySetResponse>(),
            GetTrustedEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Trusted Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetTrustedEntitySetResponse"/> of <see cref="GetTrustedEntitySetError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the trusted entity set associated with the specified trustedEntitySetId.
    /// </remarks>
    public Task<ApiResult<GetTrustedEntitySetResponse, GetTrustedEntitySetError>> GetTrustedEntitySetAsResult(GetTrustedEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/trustedentityset/{TrustedEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("TrustedEntitySetId", request.TrustedEntitySetId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTrustedEntitySetResponse>(),
            GetTrustedEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Trusted Entity Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTrustedEntitySetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTrustedEntitySetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the trusted entity sets associated with the specified GuardDuty detector ID. If you use this operation from a member account, the trusted entity sets that are returned as a response, belong to the administrator account.
    /// </remarks>
    public Task<ListTrustedEntitySetsResponse> ListTrustedEntitySets(ListTrustedEntitySetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/trustedentityset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTrustedEntitySetsResponse>(),
            ListTrustedEntitySetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Trusted Entity Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListTrustedEntitySetsResponse"/> of <see cref="ListTrustedEntitySetsError"/> instance.</returns>
    /// <remarks>
    /// Lists the trusted entity sets associated with the specified GuardDuty detector ID. If you use this operation from a member account, the trusted entity sets that are returned as a response, belong to the administrator account.
    /// </remarks>
    public Task<ApiResult<ListTrustedEntitySetsResponse, ListTrustedEntitySetsError>> ListTrustedEntitySetsAsResult(ListTrustedEntitySetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/trustedentityset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTrustedEntitySetsResponse>(),
            ListTrustedEntitySetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Trusted Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTrustedEntitySetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the trusted entity set associated with the specified trustedEntitySetId.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateTrustedEntitySet(UpdateTrustedEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/trustedentityset/{TrustedEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("TrustedEntitySetId", request.TrustedEntitySetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateTrustedEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Trusted Entity Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateTrustedEntitySetError"/> instance.</returns>
    /// <remarks>
    /// Updates the trusted entity set associated with the specified trustedEntitySetId.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateTrustedEntitySetError>> UpdateTrustedEntitySetAsResult(UpdateTrustedEntitySetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/trustedentityset/{TrustedEntitySetId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("TrustedEntitySetId", request.TrustedEntitySetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateTrustedEntitySetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
