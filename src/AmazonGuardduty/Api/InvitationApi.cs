using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonGuardduty.Core;
using AmazonGuardduty.Core.Exceptions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Core.Request;
using AmazonGuardduty.Core.Response;
using AmazonGuardduty.Errors;
using AmazonGuardduty.Models;
using AmazonGuardduty.Requests.InvitationApi;

namespace AmazonGuardduty.Api;

public sealed class InvitationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal InvitationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Decline Invitations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeclineInvitationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeclineInvitationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Declines invitations sent to the current member account by Amazon Web Services accounts specified by their account IDs.
    /// </remarks>
    public Task<DeclineInvitationsResponse> DeclineInvitations(DeclineInvitationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invitation/decline"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeclineInvitationsResponse>(),
            DeclineInvitationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Decline Invitations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeclineInvitationsResponse"/> of <see cref="DeclineInvitationsError"/> instance.</returns>
    /// <remarks>
    /// Declines invitations sent to the current member account by Amazon Web Services accounts specified by their account IDs.
    /// </remarks>
    public Task<ApiResult<DeclineInvitationsResponse, DeclineInvitationsError>> DeclineInvitationsAsResult(DeclineInvitationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invitation/decline"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeclineInvitationsResponse>(),
            DeclineInvitationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Invitations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteInvitationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteInvitationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes invitations sent to the current member account by Amazon Web Services accounts specified by their account IDs.
    /// </remarks>
    public Task<DeleteInvitationsResponse> DeleteInvitations(DeleteInvitationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invitation/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteInvitationsResponse>(),
            DeleteInvitationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Invitations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteInvitationsResponse"/> of <see cref="DeleteInvitationsError"/> instance.</returns>
    /// <remarks>
    /// Deletes invitations sent to the current member account by Amazon Web Services accounts specified by their account IDs.
    /// </remarks>
    public Task<ApiResult<DeleteInvitationsResponse, DeleteInvitationsError>> DeleteInvitationsAsResult(DeleteInvitationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invitation/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteInvitationsResponse>(),
            DeleteInvitationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Invitations Count
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetInvitationsCountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInvitationsCountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the count of all GuardDuty membership invitations that were sent to the current member account except the currently accepted invitation.
    /// </remarks>
    public Task<GetInvitationsCountResponse> GetInvitationsCount(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invitation/count"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInvitationsCountResponse>(),
            GetInvitationsCountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Invitations Count
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetInvitationsCountResponse"/> of <see cref="GetInvitationsCountError"/> instance.</returns>
    /// <remarks>
    /// Returns the count of all GuardDuty membership invitations that were sent to the current member account except the currently accepted invitation.
    /// </remarks>
    public Task<ApiResult<GetInvitationsCountResponse, GetInvitationsCountError>> GetInvitationsCountAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invitation/count"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInvitationsCountResponse>(),
            GetInvitationsCountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Invitations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInvitationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInvitationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all GuardDuty membership invitations that were sent to the current Amazon Web Services account.
    /// </remarks>
    public Task<ListInvitationsResponse> ListInvitations(ListInvitationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invitation"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInvitationsResponse>(),
            ListInvitationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Invitations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListInvitationsResponse"/> of <see cref="ListInvitationsError"/> instance.</returns>
    /// <remarks>
    /// Lists all GuardDuty membership invitations that were sent to the current Amazon Web Services account.
    /// </remarks>
    public Task<ApiResult<ListInvitationsResponse, ListInvitationsError>> ListInvitationsAsResult(ListInvitationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invitation"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInvitationsResponse>(),
            ListInvitationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
