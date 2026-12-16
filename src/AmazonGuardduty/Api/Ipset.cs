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
using AmazonGuardduty.Requests.Ipset;

namespace AmazonGuardduty.Api;

public sealed class Ipset
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ipset(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create IPSet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateIpSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateIpSet2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new IPSet, which is called a trusted IP list in the console user interface. An IPSet is a list of IP addresses that are trusted for secure communication with Amazon Web Services infrastructure and applications. GuardDuty doesn't generate findings for IP addresses that are included in IPSets. Only users from the administrator account can use this operation.
    /// </remarks>
    public Task<CreateIpSetResponse> CreateIpSet2(CreateIpSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/ipset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIpSetResponse>(),
            CreateIpSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create IPSet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateIpSetResponse"/> of <see cref="CreateIpSet2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a new IPSet, which is called a trusted IP list in the console user interface. An IPSet is a list of IP addresses that are trusted for secure communication with Amazon Web Services infrastructure and applications. GuardDuty doesn't generate findings for IP addresses that are included in IPSets. Only users from the administrator account can use this operation.
    /// </remarks>
    public Task<ApiResult<CreateIpSetResponse, CreateIpSet2Error>> CreateIpSet2AsResult(CreateIpSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/ipset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIpSetResponse>(),
            CreateIpSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete IPSet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIpSet2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the IPSet specified by the ipSetId. IPSets are called trusted IP lists in the console user interface.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteIpSet2(DeleteIpSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/ipset/{IpSetId}"),
            [new TemplateParam("DetectorId", request.DetectorId), new TemplateParam("IpSetId", request.IpSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteIpSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete IPSet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteIpSet2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes the IPSet specified by the ipSetId. IPSets are called trusted IP lists in the console user interface.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteIpSet2Error>> DeleteIpSet2AsResult(DeleteIpSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/ipset/{IpSetId}"),
            [new TemplateParam("DetectorId", request.DetectorId), new TemplateParam("IpSetId", request.IpSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteIpSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get IPSet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIpSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIpSet2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the IPSet specified by the ipSetId.
    /// </remarks>
    public Task<GetIpSetResponse> GetIpSet2(GetIpSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/ipset/{IpSetId}"),
            [new TemplateParam("DetectorId", request.DetectorId), new TemplateParam("IpSetId", request.IpSetId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIpSetResponse>(),
            GetIpSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get IPSet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetIpSetResponse"/> of <see cref="GetIpSet2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves the IPSet specified by the ipSetId.
    /// </remarks>
    public Task<ApiResult<GetIpSetResponse, GetIpSet2Error>> GetIpSet2AsResult(GetIpSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/ipset/{IpSetId}"),
            [new TemplateParam("DetectorId", request.DetectorId), new TemplateParam("IpSetId", request.IpSetId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIpSetResponse>(),
            GetIpSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List IPSets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIpSetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIpSets2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the IPSets of the GuardDuty service specified by the detector ID. If you use this operation from a member account, the IPSets returned are the IPSets from the associated administrator account.
    /// </remarks>
    public Task<ListIpSetsResponse> ListIpSets2(ListIpSets2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/ipset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIpSetsResponse>(),
            ListIpSets2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List IPSets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListIpSetsResponse"/> of <see cref="ListIpSets2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the IPSets of the GuardDuty service specified by the detector ID. If you use this operation from a member account, the IPSets returned are the IPSets from the associated administrator account.
    /// </remarks>
    public Task<ApiResult<ListIpSetsResponse, ListIpSets2Error>> ListIpSets2AsResult(ListIpSets2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/ipset"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIpSetsResponse>(),
            ListIpSets2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update IPSet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateIpSet2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the IPSet specified by the IPSet ID.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateIpSet2(UpdateIpSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/ipset/{IpSetId}"),
            [new TemplateParam("DetectorId", request.DetectorId), new TemplateParam("IpSetId", request.IpSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateIpSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update IPSet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateIpSet2Error"/> instance.</returns>
    /// <remarks>
    /// Updates the IPSet specified by the IPSet ID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateIpSet2Error>> UpdateIpSet2AsResult(UpdateIpSet2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/ipset/{IpSetId}"),
            [new TemplateParam("DetectorId", request.DetectorId), new TemplateParam("IpSetId", request.IpSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateIpSet2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
