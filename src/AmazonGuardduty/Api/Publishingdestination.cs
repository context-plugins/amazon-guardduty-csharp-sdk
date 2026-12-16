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
using AmazonGuardduty.Requests.Publishingdestination;

namespace AmazonGuardduty.Api;

public sealed class Publishingdestination
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Publishingdestination(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Publishing Destination
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePublishingDestinationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePublishingDestination2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a publishing destination where you can export your GuardDuty findings. Before you start exporting the findings, the destination resource must exist.
    /// </remarks>
    public Task<CreatePublishingDestinationResponse> CreatePublishingDestination2(CreatePublishingDestination2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/publishingDestination"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePublishingDestinationResponse>(),
            CreatePublishingDestination2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Publishing Destination
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePublishingDestinationResponse"/> of <see cref="CreatePublishingDestination2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a publishing destination where you can export your GuardDuty findings. Before you start exporting the findings, the destination resource must exist.
    /// </remarks>
    public Task<ApiResult<CreatePublishingDestinationResponse, CreatePublishingDestination2Error>> CreatePublishingDestination2AsResult(CreatePublishingDestination2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/publishingDestination"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePublishingDestinationResponse>(),
            CreatePublishingDestination2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Publishing Destination
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePublishingDestination2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the publishing definition with the specified destinationId.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeletePublishingDestination2(DeletePublishingDestination2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/publishingDestination/{DestinationId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("DestinationId", request.DestinationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeletePublishingDestination2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Publishing Destination
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeletePublishingDestination2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes the publishing definition with the specified destinationId.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeletePublishingDestination2Error>> DeletePublishingDestination2AsResult(DeletePublishingDestination2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/publishingDestination/{DestinationId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("DestinationId", request.DestinationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeletePublishingDestination2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Publishing Destination
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribePublishingDestinationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribePublishingDestination2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the publishing destination specified by the provided destinationId.
    /// </remarks>
    public Task<DescribePublishingDestinationResponse> DescribePublishingDestination2(DescribePublishingDestination2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/publishingDestination/{DestinationId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("DestinationId", request.DestinationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribePublishingDestinationResponse>(),
            DescribePublishingDestination2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Publishing Destination
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribePublishingDestinationResponse"/> of <see cref="DescribePublishingDestination2Error"/> instance.</returns>
    /// <remarks>
    /// Returns information about the publishing destination specified by the provided destinationId.
    /// </remarks>
    public Task<ApiResult<DescribePublishingDestinationResponse, DescribePublishingDestination2Error>> DescribePublishingDestination2AsResult(DescribePublishingDestination2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/publishingDestination/{DestinationId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("DestinationId", request.DestinationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribePublishingDestinationResponse>(),
            DescribePublishingDestination2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Publishing Destinations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPublishingDestinationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPublishingDestinations2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of publishing destinations associated with the specified detectorId.
    /// </remarks>
    public Task<ListPublishingDestinationsResponse> ListPublishingDestinations2(ListPublishingDestinations2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/publishingDestination"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPublishingDestinationsResponse>(),
            ListPublishingDestinations2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Publishing Destinations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPublishingDestinationsResponse"/> of <see cref="ListPublishingDestinations2Error"/> instance.</returns>
    /// <remarks>
    /// Returns a list of publishing destinations associated with the specified detectorId.
    /// </remarks>
    public Task<ApiResult<ListPublishingDestinationsResponse, ListPublishingDestinations2Error>> ListPublishingDestinations2AsResult(ListPublishingDestinations2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/publishingDestination"),
            [new TemplateParam("DetectorId", request.DetectorId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPublishingDestinationsResponse>(),
            ListPublishingDestinations2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Publishing Destination
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePublishingDestination2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates information about the publishing destination specified by the destinationId.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdatePublishingDestination2(UpdatePublishingDestination2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detector/{DetectorId}/publishingDestination/{DestinationId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("DestinationId", request.DestinationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePublishingDestination2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Publishing Destination
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdatePublishingDestination2Error"/> instance.</returns>
    /// <remarks>
    /// Updates information about the publishing destination specified by the destinationId.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePublishingDestination2Error>> UpdatePublishingDestination2AsResult(UpdatePublishingDestination2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/detector/{DetectorId}/publishingDestination/{DestinationId}"),
            [
                new TemplateParam("DetectorId", request.DetectorId),
                new TemplateParam("DestinationId", request.DestinationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePublishingDestination2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
