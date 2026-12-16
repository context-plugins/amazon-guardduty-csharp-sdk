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
using AmazonGuardduty.Requests.Association;

namespace AmazonGuardduty.Api;

public sealed class Association
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Association(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Custom Detection Rule Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCustomDetectionRuleAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disables a custom detection rule by deleting its association. This operation is idempotent.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteCustomDetectionRuleAssociation(DeleteCustomDetectionRuleAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/rule/{RuleId}/association/{AssociationId}"),
            [new TemplateParam("RuleId", request.RuleId), new TemplateParam("AssociationId", request.AssociationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCustomDetectionRuleAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Custom Detection Rule Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteCustomDetectionRuleAssociationError"/> instance.</returns>
    /// <remarks>
    /// Disables a custom detection rule by deleting its association. This operation is idempotent.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCustomDetectionRuleAssociationError>> DeleteCustomDetectionRuleAssociationAsResult(DeleteCustomDetectionRuleAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/rule/{RuleId}/association/{AssociationId}"),
            [new TemplateParam("RuleId", request.RuleId), new TemplateParam("AssociationId", request.AssociationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCustomDetectionRuleAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Custom Detection Rule Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCustomDetectionRuleAssociationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCustomDetectionRuleAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details for a custom detection rule association.
    /// </remarks>
    public Task<GetCustomDetectionRuleAssociationResponse> GetCustomDetectionRuleAssociation(GetCustomDetectionRuleAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/rule/{RuleId}/association/{AssociationId}"),
            [new TemplateParam("RuleId", request.RuleId), new TemplateParam("AssociationId", request.AssociationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCustomDetectionRuleAssociationResponse>(),
            GetCustomDetectionRuleAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Custom Detection Rule Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCustomDetectionRuleAssociationResponse"/> of <see cref="GetCustomDetectionRuleAssociationError"/> instance.</returns>
    /// <remarks>
    /// Returns details for a custom detection rule association.
    /// </remarks>
    public Task<ApiResult<GetCustomDetectionRuleAssociationResponse, GetCustomDetectionRuleAssociationError>> GetCustomDetectionRuleAssociationAsResult(GetCustomDetectionRuleAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/rule/{RuleId}/association/{AssociationId}"),
            [new TemplateParam("RuleId", request.RuleId), new TemplateParam("AssociationId", request.AssociationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCustomDetectionRuleAssociationResponse>(),
            GetCustomDetectionRuleAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Custom Detection Rule Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCustomDetectionRuleAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the mode of an existing custom detection rule association.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateCustomDetectionRuleAssociation(UpdateCustomDetectionRuleAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/rule/{RuleId}/association/{AssociationId}"),
            [new TemplateParam("RuleId", request.RuleId), new TemplateParam("AssociationId", request.AssociationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateCustomDetectionRuleAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Custom Detection Rule Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateCustomDetectionRuleAssociationError"/> instance.</returns>
    /// <remarks>
    /// Updates the mode of an existing custom detection rule association.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateCustomDetectionRuleAssociationError>> UpdateCustomDetectionRuleAssociationAsResult(UpdateCustomDetectionRuleAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/rule/{RuleId}/association/{AssociationId}"),
            [new TemplateParam("RuleId", request.RuleId), new TemplateParam("AssociationId", request.AssociationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateCustomDetectionRuleAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
