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
using AmazonGuardduty.Requests.CustomDetectionRule;

namespace AmazonGuardduty.Api;

public sealed class CustomDetectionRule
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomDetectionRule(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Custom Detection Rule Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCustomDetectionRuleAssociationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCustomDetectionRuleAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables a custom detection rule for your account by creating an association. You specify the rule and the mode in which it operates.
    /// </remarks>
    public Task<CreateCustomDetectionRuleAssociationResponse> CreateCustomDetectionRuleAssociation(CreateCustomDetectionRuleAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/association"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCustomDetectionRuleAssociationResponse>(),
            CreateCustomDetectionRuleAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Custom Detection Rule Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCustomDetectionRuleAssociationResponse"/> of <see cref="CreateCustomDetectionRuleAssociationError"/> instance.</returns>
    /// <remarks>
    /// Enables a custom detection rule for your account by creating an association. You specify the rule and the mode in which it operates.
    /// </remarks>
    public Task<ApiResult<CreateCustomDetectionRuleAssociationResponse, CreateCustomDetectionRuleAssociationError>> CreateCustomDetectionRuleAssociationAsResult(CreateCustomDetectionRuleAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/association"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCustomDetectionRuleAssociationResponse>(),
            CreateCustomDetectionRuleAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Custom Detection Rule Org Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCustomDetectionRuleOrgConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an organization-level configuration that enables a custom detection rule across your organization. This operation is available only to the delegated administrator account.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CreateCustomDetectionRuleOrgConfiguration(CreateCustomDetectionRuleOrgConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/org-configuration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CreateCustomDetectionRuleOrgConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Custom Detection Rule Org Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="CreateCustomDetectionRuleOrgConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Creates an organization-level configuration that enables a custom detection rule across your organization. This operation is available only to the delegated administrator account.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateCustomDetectionRuleOrgConfigurationError>> CreateCustomDetectionRuleOrgConfigurationAsResult(CreateCustomDetectionRuleOrgConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/org-configuration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CreateCustomDetectionRuleOrgConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Custom Detection Rule Org Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCustomDetectionRuleOrgConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the organization-level configuration for a custom detection rule. This operation is available only to the delegated administrator account.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteCustomDetectionRuleOrgConfiguration(DeleteCustomDetectionRuleOrgConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/org-configuration/{RuleId}"),
            [new TemplateParam("RuleId", request.RuleId)],
            [new Param("mode", request.Mode)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCustomDetectionRuleOrgConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Custom Detection Rule Org Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteCustomDetectionRuleOrgConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Deletes the organization-level configuration for a custom detection rule. This operation is available only to the delegated administrator account.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCustomDetectionRuleOrgConfigurationError>> DeleteCustomDetectionRuleOrgConfigurationAsResult(DeleteCustomDetectionRuleOrgConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/org-configuration/{RuleId}"),
            [new TemplateParam("RuleId", request.RuleId)],
            [new Param("mode", request.Mode)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCustomDetectionRuleOrgConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Custom Detection Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCustomDetectionRuleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCustomDetectionRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details for a custom detection rule in GuardDuty, including its detection logic.
    /// </remarks>
    public Task<GetCustomDetectionRuleResponse> GetCustomDetectionRule(GetCustomDetectionRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/rule/{RuleId}"),
            [new TemplateParam("RuleId", request.RuleId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCustomDetectionRuleResponse>(),
            GetCustomDetectionRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Custom Detection Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCustomDetectionRuleResponse"/> of <see cref="GetCustomDetectionRuleError"/> instance.</returns>
    /// <remarks>
    /// Returns details for a custom detection rule in GuardDuty, including its detection logic.
    /// </remarks>
    public Task<ApiResult<GetCustomDetectionRuleResponse, GetCustomDetectionRuleError>> GetCustomDetectionRuleAsResult(GetCustomDetectionRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/rule/{RuleId}"),
            [new TemplateParam("RuleId", request.RuleId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCustomDetectionRuleResponse>(),
            GetCustomDetectionRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Custom Detection Rule Org Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCustomDetectionRuleOrgConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCustomDetectionRuleOrgConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the organization-level configuration for a custom detection rule.
    /// </remarks>
    public Task<GetCustomDetectionRuleOrgConfigurationResponse> GetCustomDetectionRuleOrgConfiguration(GetCustomDetectionRuleOrgConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/org-configuration/{RuleId}"),
            [new TemplateParam("RuleId", request.RuleId)],
            [new Param("mode", request.Mode)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCustomDetectionRuleOrgConfigurationResponse>(),
            GetCustomDetectionRuleOrgConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Custom Detection Rule Org Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCustomDetectionRuleOrgConfigurationResponse"/> of <see cref="GetCustomDetectionRuleOrgConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Returns the organization-level configuration for a custom detection rule.
    /// </remarks>
    public Task<ApiResult<GetCustomDetectionRuleOrgConfigurationResponse, GetCustomDetectionRuleOrgConfigurationError>> GetCustomDetectionRuleOrgConfigurationAsResult(GetCustomDetectionRuleOrgConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/org-configuration/{RuleId}"),
            [new TemplateParam("RuleId", request.RuleId)],
            [new Param("mode", request.Mode)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCustomDetectionRuleOrgConfigurationResponse>(),
            GetCustomDetectionRuleOrgConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Detection Rule Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCustomDetectionRuleAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCustomDetectionRuleAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all custom detection rule associations for your account. You can filter by rule ID and mode.
    /// </remarks>
    public Task<ListCustomDetectionRuleAssociationsResponse> ListCustomDetectionRuleAssociations(ListCustomDetectionRuleAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/association"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("ruleId", request.RuleId),
                new Param("mode", request.Mode),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCustomDetectionRuleAssociationsResponse>(),
            ListCustomDetectionRuleAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Detection Rule Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCustomDetectionRuleAssociationsResponse"/> of <see cref="ListCustomDetectionRuleAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Returns all custom detection rule associations for your account. You can filter by rule ID and mode.
    /// </remarks>
    public Task<ApiResult<ListCustomDetectionRuleAssociationsResponse, ListCustomDetectionRuleAssociationsError>> ListCustomDetectionRuleAssociationsAsResult(ListCustomDetectionRuleAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/association"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("ruleId", request.RuleId),
                new Param("mode", request.Mode),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCustomDetectionRuleAssociationsResponse>(),
            ListCustomDetectionRuleAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Detection Rule Org Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCustomDetectionRuleOrgConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCustomDetectionRuleOrgConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all organization-level configurations for custom detection rules. You can filter the results by status.
    /// </remarks>
    public Task<ListCustomDetectionRuleOrgConfigurationsResponse> ListCustomDetectionRuleOrgConfigurations(ListCustomDetectionRuleOrgConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/org-configuration"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCustomDetectionRuleOrgConfigurationsResponse>(),
            ListCustomDetectionRuleOrgConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Detection Rule Org Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCustomDetectionRuleOrgConfigurationsResponse"/> of <see cref="ListCustomDetectionRuleOrgConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Returns all organization-level configurations for custom detection rules. You can filter the results by status.
    /// </remarks>
    public Task<ApiResult<ListCustomDetectionRuleOrgConfigurationsResponse, ListCustomDetectionRuleOrgConfigurationsError>> ListCustomDetectionRuleOrgConfigurationsAsResult(ListCustomDetectionRuleOrgConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/org-configuration"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCustomDetectionRuleOrgConfigurationsResponse>(),
            ListCustomDetectionRuleOrgConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Detection Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCustomDetectionRulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCustomDetectionRulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all available custom detection rules in GuardDuty. You can filter the results by data source, severity, tactic, technique, and service.
    /// </remarks>
    public Task<ListCustomDetectionRulesResponse> ListCustomDetectionRules(ListCustomDetectionRulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/rule"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCustomDetectionRulesResponse>(),
            ListCustomDetectionRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Detection Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCustomDetectionRulesResponse"/> of <see cref="ListCustomDetectionRulesError"/> instance.</returns>
    /// <remarks>
    /// Returns all available custom detection rules in GuardDuty. You can filter the results by data source, severity, tactic, technique, and service.
    /// </remarks>
    public Task<ApiResult<ListCustomDetectionRulesResponse, ListCustomDetectionRulesError>> ListCustomDetectionRulesAsResult(ListCustomDetectionRulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/rule"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCustomDetectionRulesResponse>(),
            ListCustomDetectionRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Custom Detection Rule Org Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCustomDetectionRuleOrgConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the organization-level configuration for a custom detection rule, including the mode and include/exclude account lists.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateCustomDetectionRuleOrgConfiguration(UpdateCustomDetectionRuleOrgConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-detection-rule/org-configuration/{RuleId}"),
            [new TemplateParam("RuleId", request.RuleId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateCustomDetectionRuleOrgConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Custom Detection Rule Org Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateCustomDetectionRuleOrgConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates the organization-level configuration for a custom detection rule, including the mode and include/exclude account lists.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateCustomDetectionRuleOrgConfigurationError>> UpdateCustomDetectionRuleOrgConfigurationAsResult(UpdateCustomDetectionRuleOrgConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/custom-detection-rule/org-configuration/{RuleId}"),
            [new TemplateParam("RuleId", request.RuleId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateCustomDetectionRuleOrgConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
