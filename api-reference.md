# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonGuarddutyClient](src/AmazonGuardduty/AmazonGuarddutyClient.cs)

## Admin

> Source: [Admin](src/AmazonGuardduty/Api/Admin.cs)

<details>
<summary><code>Task&lt;DescribeOrganizationConfigurationResponse&gt; DescribeOrganizationConfiguration(DescribeOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the account selected as the delegated administrator for GuardDuty. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Admin.DescribeOrganizationConfiguration(new DescribeOrganizationConfigurationRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeOrganizationConfigurationResponse
}
catch (ApiException<DescribeOrganizationConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Admin.DescribeOrganizationConfigurationAsResult(new DescribeOrganizationConfigurationRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeOrganizationConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeOrganizationConfigurationRequest](src/AmazonGuardduty/Requests/Admin/DescribeOrganizationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeOrganizationConfigurationResponse](src/AmazonGuardduty/Models/DescribeOrganizationConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DescribeOrganizationConfigurationError](src/AmazonGuardduty/Errors/DescribeOrganizationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeOrganizationConfigurationResponse, DescribeOrganizationConfigurationError&gt;&gt; DescribeOrganizationConfigurationAsResult(DescribeOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisableOrganizationAdminAccount(DisableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the existing GuardDuty delegated administrator of the organization. Only the organization's management account can run this API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Admin.DisableOrganizationAdminAccount(new DisableOrganizationAdminAccountRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisableOrganizationAdminAccountError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Admin.DisableOrganizationAdminAccountAsResult(new DisableOrganizationAdminAccountRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableOrganizationAdminAccountRequest](src/AmazonGuardduty/Requests/Admin/DisableOrganizationAdminAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DisableOrganizationAdminAccountError](src/AmazonGuardduty/Errors/DisableOrganizationAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisableOrganizationAdminAccountError&gt;&gt; DisableOrganizationAdminAccountAsResult(DisableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; EnableOrganizationAdminAccount(EnableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Designates an Amazon Web Services account within the organization as your GuardDuty delegated administrator. Only the organization's management account can run this API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Admin.EnableOrganizationAdminAccount(new EnableOrganizationAdminAccountRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<EnableOrganizationAdminAccountError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Admin.EnableOrganizationAdminAccountAsResult(new EnableOrganizationAdminAccountRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableOrganizationAdminAccountRequest](src/AmazonGuardduty/Requests/Admin/EnableOrganizationAdminAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[EnableOrganizationAdminAccountError](src/AmazonGuardduty/Errors/EnableOrganizationAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, EnableOrganizationAdminAccountError&gt;&gt; EnableOrganizationAdminAccountAsResult(EnableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOrganizationAdminAccountsResponse&gt; ListOrganizationAdminAccounts(ListOrganizationAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the accounts designated as GuardDuty delegated administrators. Only the organization's management account can run this API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Admin.ListOrganizationAdminAccounts(new ListOrganizationAdminAccountsRequest());
    // TODO: Handle 'response' of type ListOrganizationAdminAccountsResponse
}
catch (ApiException<ListOrganizationAdminAccountsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Admin.ListOrganizationAdminAccountsAsResult(new ListOrganizationAdminAccountsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListOrganizationAdminAccountsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOrganizationAdminAccountsRequest](src/AmazonGuardduty/Requests/Admin/ListOrganizationAdminAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOrganizationAdminAccountsResponse](src/AmazonGuardduty/Models/ListOrganizationAdminAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListOrganizationAdminAccountsError](src/AmazonGuardduty/Errors/ListOrganizationAdminAccountsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListOrganizationAdminAccountsResponse, ListOrganizationAdminAccountsError&gt;&gt; ListOrganizationAdminAccountsAsResult(ListOrganizationAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateOrganizationConfiguration(UpdateOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures the delegated administrator account with the provided values. You must provide a value for either autoEnableOrganizationMembers or autoEnable, but not both. Specifying both EKS Runtime Monitoring (EKS_RUNTIME_MONITORING) and Runtime Monitoring (RUNTIME_MONITORING) will cause an error. You can add only one of these two features because Runtime Monitoring already includes the threat detection for Amazon EKS resources. For more information, see Runtime Monitoring. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Admin.UpdateOrganizationConfiguration(new UpdateOrganizationConfigurationRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateOrganizationConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Admin.UpdateOrganizationConfigurationAsResult(new UpdateOrganizationConfigurationRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOrganizationConfigurationRequest](src/AmazonGuardduty/Requests/Admin/UpdateOrganizationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateOrganizationConfigurationError](src/AmazonGuardduty/Errors/UpdateOrganizationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateOrganizationConfigurationError&gt;&gt; UpdateOrganizationConfigurationAsResult(UpdateOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AdministratorApi

> Source: [AdministratorApi](src/AmazonGuardduty/Api/AdministratorApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AcceptAdministratorInvitation(AcceptAdministratorInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts the invitation to be a member account and get monitored by a GuardDuty administrator account that sent the invitation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AdministratorApi.AcceptAdministratorInvitation(new AcceptAdministratorInvitationRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AcceptAdministratorInvitationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AdministratorApi.AcceptAdministratorInvitationAsResult(
    new AcceptAdministratorInvitationRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptAdministratorInvitationRequest](src/AmazonGuardduty/Requests/AdministratorApi/AcceptAdministratorInvitationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[AcceptAdministratorInvitationError](src/AmazonGuardduty/Errors/AcceptAdministratorInvitationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AcceptAdministratorInvitationError&gt;&gt; AcceptAdministratorInvitationAsResult(AcceptAdministratorInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateFromAdministratorAccount(DisassociateFromAdministratorAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates the current GuardDuty member account from its administrator account. When you disassociate an invited member from a GuardDuty delegated administrator, the member account details obtained from the CreateMembers API, including the associated email addresses, are retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associated with a member account, the delegated administrator must invoke the DeleteMembers API. With autoEnableOrganizationMembers configuration for your organization set to ALL, you'll receive an error if you attempt to disable GuardDuty in a member account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AdministratorApi.DisassociateFromAdministratorAccount(
        new DisassociateFromAdministratorAccountRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateFromAdministratorAccountError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AdministratorApi.DisassociateFromAdministratorAccountAsResult(
    new DisassociateFromAdministratorAccountRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateFromAdministratorAccountRequest](src/AmazonGuardduty/Requests/AdministratorApi/DisassociateFromAdministratorAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DisassociateFromAdministratorAccountError](src/AmazonGuardduty/Errors/DisassociateFromAdministratorAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateFromAdministratorAccountError&gt;&gt; DisassociateFromAdministratorAccountAsResult(DisassociateFromAdministratorAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAdministratorAccountResponse&gt; GetAdministratorAccount(GetAdministratorAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the details of the GuardDuty administrator account associated with the current GuardDuty member account. Based on the type of account that runs this API, the following list shows how the API behavior varies: When the GuardDuty administrator account runs this API, it will return success (HTTP 200) but no content. When a member account runs this API, it will return the details of the GuardDuty administrator account that is associated with this calling member account. When an individual account (not associated with an organization) runs this API, it will return success (HTTP 200) but no content.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AdministratorApi.GetAdministratorAccount(new GetAdministratorAccountRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetAdministratorAccountResponse
}
catch (ApiException<GetAdministratorAccountError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AdministratorApi.GetAdministratorAccountAsResult(new GetAdministratorAccountRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAdministratorAccountResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAdministratorAccountRequest](src/AmazonGuardduty/Requests/AdministratorApi/GetAdministratorAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAdministratorAccountResponse](src/AmazonGuardduty/Models/GetAdministratorAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetAdministratorAccountError](src/AmazonGuardduty/Errors/GetAdministratorAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAdministratorAccountResponse, GetAdministratorAccountError&gt;&gt; GetAdministratorAccountAsResult(GetAdministratorAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Association

> Source: [Association](src/AmazonGuardduty/Api/Association.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCustomDetectionRuleAssociation(DeleteCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables a custom detection rule by deleting its association. This operation is idempotent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Association.DeleteCustomDetectionRuleAssociation(
        new DeleteCustomDetectionRuleAssociationRequest
        {
            RuleId = "some example string",
            AssociationId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCustomDetectionRuleAssociationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Association.DeleteCustomDetectionRuleAssociationAsResult(
    new DeleteCustomDetectionRuleAssociationRequest
    {
        RuleId = "some example string",
        AssociationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomDetectionRuleAssociationRequest](src/AmazonGuardduty/Requests/Association/DeleteCustomDetectionRuleAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomDetectionRuleAssociationError](src/AmazonGuardduty/Errors/DeleteCustomDetectionRuleAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteCustomDetectionRuleAssociationError&gt;&gt; DeleteCustomDetectionRuleAssociationAsResult(DeleteCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCustomDetectionRuleAssociationResponse&gt; GetCustomDetectionRuleAssociation(GetCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details for a custom detection rule association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Association.GetCustomDetectionRuleAssociation(
        new GetCustomDetectionRuleAssociationRequest
        {
            RuleId = "some example string",
            AssociationId = "some example string",
        });
    // TODO: Handle 'response' of type GetCustomDetectionRuleAssociationResponse
}
catch (ApiException<GetCustomDetectionRuleAssociationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Association.GetCustomDetectionRuleAssociationAsResult(
    new GetCustomDetectionRuleAssociationRequest
    {
        RuleId = "some example string",
        AssociationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCustomDetectionRuleAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomDetectionRuleAssociationRequest](src/AmazonGuardduty/Requests/Association/GetCustomDetectionRuleAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCustomDetectionRuleAssociationResponse](src/AmazonGuardduty/Models/GetCustomDetectionRuleAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetCustomDetectionRuleAssociationError](src/AmazonGuardduty/Errors/GetCustomDetectionRuleAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCustomDetectionRuleAssociationResponse, GetCustomDetectionRuleAssociationError&gt;&gt; GetCustomDetectionRuleAssociationAsResult(GetCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateCustomDetectionRuleAssociation(UpdateCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the mode of an existing custom detection rule association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Association.UpdateCustomDetectionRuleAssociation(
        new UpdateCustomDetectionRuleAssociationRequest
        {
            RuleId = "some example string",
            AssociationId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateCustomDetectionRuleAssociationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Association.UpdateCustomDetectionRuleAssociationAsResult(
    new UpdateCustomDetectionRuleAssociationRequest
    {
        RuleId = "some example string",
        AssociationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomDetectionRuleAssociationRequest](src/AmazonGuardduty/Requests/Association/UpdateCustomDetectionRuleAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomDetectionRuleAssociationError](src/AmazonGuardduty/Errors/UpdateCustomDetectionRuleAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateCustomDetectionRuleAssociationError&gt;&gt; UpdateCustomDetectionRuleAssociationAsResult(UpdateCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomDetectionRule

> Source: [CustomDetectionRule](src/AmazonGuardduty/Api/CustomDetectionRule.cs)

<details>
<summary><code>Task&lt;CreateCustomDetectionRuleAssociationResponse&gt; CreateCustomDetectionRuleAssociation(CreateCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables a custom detection rule for your account by creating an association. You specify the rule and the mode in which it operates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDetectionRule.CreateCustomDetectionRuleAssociation(
        new CreateCustomDetectionRuleAssociationRequest());
    // TODO: Handle 'response' of type CreateCustomDetectionRuleAssociationResponse
}
catch (ApiException<CreateCustomDetectionRuleAssociationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomDetectionRule.CreateCustomDetectionRuleAssociationAsResult(
    new CreateCustomDetectionRuleAssociationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateCustomDetectionRuleAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomDetectionRuleAssociationRequest](src/AmazonGuardduty/Requests/CustomDetectionRule/CreateCustomDetectionRuleAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCustomDetectionRuleAssociationResponse](src/AmazonGuardduty/Models/CreateCustomDetectionRuleAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateCustomDetectionRuleAssociationError](src/AmazonGuardduty/Errors/CreateCustomDetectionRuleAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateCustomDetectionRuleAssociationResponse, CreateCustomDetectionRuleAssociationError&gt;&gt; CreateCustomDetectionRuleAssociationAsResult(CreateCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateCustomDetectionRuleOrgConfiguration(CreateCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an organization-level configuration that enables a custom detection rule across your organization. This operation is available only to the delegated administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDetectionRule.CreateCustomDetectionRuleOrgConfiguration(
        new CreateCustomDetectionRuleOrgConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateCustomDetectionRuleOrgConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomDetectionRule.CreateCustomDetectionRuleOrgConfigurationAsResult(
    new CreateCustomDetectionRuleOrgConfigurationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomDetectionRuleOrgConfigurationRequest](src/AmazonGuardduty/Requests/CustomDetectionRule/CreateCustomDetectionRuleOrgConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateCustomDetectionRuleOrgConfigurationError](src/AmazonGuardduty/Errors/CreateCustomDetectionRuleOrgConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateCustomDetectionRuleOrgConfigurationError&gt;&gt; CreateCustomDetectionRuleOrgConfigurationAsResult(CreateCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCustomDetectionRuleOrgConfiguration(DeleteCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the organization-level configuration for a custom detection rule. This operation is available only to the delegated administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDetectionRule.DeleteCustomDetectionRuleOrgConfiguration(
        new DeleteCustomDetectionRuleOrgConfigurationRequest
        {
            RuleId = "some example string",
            Mode = ModeVariantAqzxpl.Live,
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCustomDetectionRuleOrgConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomDetectionRule.DeleteCustomDetectionRuleOrgConfigurationAsResult(
    new DeleteCustomDetectionRuleOrgConfigurationRequest
    {
        RuleId = "some example string",
        Mode = ModeVariantAqzxpl.Live,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomDetectionRuleOrgConfigurationRequest](src/AmazonGuardduty/Requests/CustomDetectionRule/DeleteCustomDetectionRuleOrgConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomDetectionRuleOrgConfigurationError](src/AmazonGuardduty/Errors/DeleteCustomDetectionRuleOrgConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteCustomDetectionRuleOrgConfigurationError&gt;&gt; DeleteCustomDetectionRuleOrgConfigurationAsResult(DeleteCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCustomDetectionRuleResponse&gt; GetCustomDetectionRule(GetCustomDetectionRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details for a custom detection rule in GuardDuty, including its detection logic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDetectionRule.GetCustomDetectionRule(new GetCustomDetectionRuleRequest
    {
        RuleId = "some example string",
    });
    // TODO: Handle 'response' of type GetCustomDetectionRuleResponse
}
catch (ApiException<GetCustomDetectionRuleError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomDetectionRule.GetCustomDetectionRuleAsResult(new GetCustomDetectionRuleRequest
{
    RuleId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCustomDetectionRuleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomDetectionRuleRequest](src/AmazonGuardduty/Requests/CustomDetectionRule/GetCustomDetectionRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCustomDetectionRuleResponse](src/AmazonGuardduty/Models/GetCustomDetectionRuleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetCustomDetectionRuleError](src/AmazonGuardduty/Errors/GetCustomDetectionRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCustomDetectionRuleResponse, GetCustomDetectionRuleError&gt;&gt; GetCustomDetectionRuleAsResult(GetCustomDetectionRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCustomDetectionRuleOrgConfigurationResponse&gt; GetCustomDetectionRuleOrgConfiguration(GetCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the organization-level configuration for a custom detection rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDetectionRule.GetCustomDetectionRuleOrgConfiguration(
        new GetCustomDetectionRuleOrgConfigurationRequest
        {
            RuleId = "some example string",
            Mode = ModeVariantAqzxpl.Live,
        });
    // TODO: Handle 'response' of type GetCustomDetectionRuleOrgConfigurationResponse
}
catch (ApiException<GetCustomDetectionRuleOrgConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomDetectionRule.GetCustomDetectionRuleOrgConfigurationAsResult(
    new GetCustomDetectionRuleOrgConfigurationRequest
    {
        RuleId = "some example string",
        Mode = ModeVariantAqzxpl.Live,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCustomDetectionRuleOrgConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomDetectionRuleOrgConfigurationRequest](src/AmazonGuardduty/Requests/CustomDetectionRule/GetCustomDetectionRuleOrgConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCustomDetectionRuleOrgConfigurationResponse](src/AmazonGuardduty/Models/GetCustomDetectionRuleOrgConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetCustomDetectionRuleOrgConfigurationError](src/AmazonGuardduty/Errors/GetCustomDetectionRuleOrgConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCustomDetectionRuleOrgConfigurationResponse, GetCustomDetectionRuleOrgConfigurationError&gt;&gt; GetCustomDetectionRuleOrgConfigurationAsResult(GetCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCustomDetectionRuleAssociationsResponse&gt; ListCustomDetectionRuleAssociations(ListCustomDetectionRuleAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all custom detection rule associations for your account. You can filter by rule ID and mode.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDetectionRule.ListCustomDetectionRuleAssociations(
        new ListCustomDetectionRuleAssociationsRequest());
    // TODO: Handle 'response' of type ListCustomDetectionRuleAssociationsResponse
}
catch (ApiException<ListCustomDetectionRuleAssociationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomDetectionRule.ListCustomDetectionRuleAssociationsAsResult(
    new ListCustomDetectionRuleAssociationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCustomDetectionRuleAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomDetectionRuleAssociationsRequest](src/AmazonGuardduty/Requests/CustomDetectionRule/ListCustomDetectionRuleAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCustomDetectionRuleAssociationsResponse](src/AmazonGuardduty/Models/ListCustomDetectionRuleAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListCustomDetectionRuleAssociationsError](src/AmazonGuardduty/Errors/ListCustomDetectionRuleAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCustomDetectionRuleAssociationsResponse, ListCustomDetectionRuleAssociationsError&gt;&gt; ListCustomDetectionRuleAssociationsAsResult(ListCustomDetectionRuleAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCustomDetectionRuleOrgConfigurationsResponse&gt; ListCustomDetectionRuleOrgConfigurations(ListCustomDetectionRuleOrgConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all organization-level configurations for custom detection rules. You can filter the results by status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDetectionRule.ListCustomDetectionRuleOrgConfigurations(
        new ListCustomDetectionRuleOrgConfigurationsRequest());
    // TODO: Handle 'response' of type ListCustomDetectionRuleOrgConfigurationsResponse
}
catch (ApiException<ListCustomDetectionRuleOrgConfigurationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomDetectionRule.ListCustomDetectionRuleOrgConfigurationsAsResult(
    new ListCustomDetectionRuleOrgConfigurationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCustomDetectionRuleOrgConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomDetectionRuleOrgConfigurationsRequest](src/AmazonGuardduty/Requests/CustomDetectionRule/ListCustomDetectionRuleOrgConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCustomDetectionRuleOrgConfigurationsResponse](src/AmazonGuardduty/Models/ListCustomDetectionRuleOrgConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListCustomDetectionRuleOrgConfigurationsError](src/AmazonGuardduty/Errors/ListCustomDetectionRuleOrgConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCustomDetectionRuleOrgConfigurationsResponse, ListCustomDetectionRuleOrgConfigurationsError&gt;&gt; ListCustomDetectionRuleOrgConfigurationsAsResult(ListCustomDetectionRuleOrgConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCustomDetectionRulesResponse&gt; ListCustomDetectionRules(ListCustomDetectionRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all available custom detection rules in GuardDuty. You can filter the results by data source, severity, tactic, technique, and service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDetectionRule.ListCustomDetectionRules(new ListCustomDetectionRulesRequest());
    // TODO: Handle 'response' of type ListCustomDetectionRulesResponse
}
catch (ApiException<ListCustomDetectionRulesError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomDetectionRule.ListCustomDetectionRulesAsResult(new ListCustomDetectionRulesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCustomDetectionRulesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomDetectionRulesRequest](src/AmazonGuardduty/Requests/CustomDetectionRule/ListCustomDetectionRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCustomDetectionRulesResponse](src/AmazonGuardduty/Models/ListCustomDetectionRulesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListCustomDetectionRulesError](src/AmazonGuardduty/Errors/ListCustomDetectionRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCustomDetectionRulesResponse, ListCustomDetectionRulesError&gt;&gt; ListCustomDetectionRulesAsResult(ListCustomDetectionRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateCustomDetectionRuleOrgConfiguration(UpdateCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the organization-level configuration for a custom detection rule, including the mode and include/exclude account lists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDetectionRule.UpdateCustomDetectionRuleOrgConfiguration(
        new UpdateCustomDetectionRuleOrgConfigurationRequest { RuleId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateCustomDetectionRuleOrgConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomDetectionRule.UpdateCustomDetectionRuleOrgConfigurationAsResult(
    new UpdateCustomDetectionRuleOrgConfigurationRequest { RuleId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomDetectionRuleOrgConfigurationRequest](src/AmazonGuardduty/Requests/CustomDetectionRule/UpdateCustomDetectionRuleOrgConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomDetectionRuleOrgConfigurationError](src/AmazonGuardduty/Errors/UpdateCustomDetectionRuleOrgConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateCustomDetectionRuleOrgConfigurationError&gt;&gt; UpdateCustomDetectionRuleOrgConfigurationAsResult(UpdateCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Detector

> Source: [Detector](src/AmazonGuardduty/Api/Detector.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AcceptAdministratorInvitation2(AcceptAdministratorInvitation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts the invitation to be a member account and get monitored by a GuardDuty administrator account that sent the invitation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.AcceptAdministratorInvitation2(new AcceptAdministratorInvitation2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AcceptAdministratorInvitation2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.AcceptAdministratorInvitation2AsResult(new AcceptAdministratorInvitation2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptAdministratorInvitation2Request](src/AmazonGuardduty/Requests/Detector/AcceptAdministratorInvitation2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[AcceptAdministratorInvitation2Error](src/AmazonGuardduty/Errors/AcceptAdministratorInvitation2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AcceptAdministratorInvitation2Error&gt;&gt; AcceptAdministratorInvitation2AsResult(AcceptAdministratorInvitation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AcceptInvitation(AcceptInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts the invitation to be monitored by a GuardDuty administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.AcceptInvitation(new AcceptInvitationRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AcceptInvitationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.AcceptInvitationAsResult(new AcceptInvitationRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptInvitationRequest](src/AmazonGuardduty/Requests/Detector/AcceptInvitationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[AcceptInvitationError](src/AmazonGuardduty/Errors/AcceptInvitationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AcceptInvitationError&gt;&gt; AcceptInvitationAsResult(AcceptInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArchiveFindings(ArchiveFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Archives GuardDuty findings that are specified by the list of finding IDs. Only the administrator account can archive findings. Member accounts don't have permission to archive findings from their accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.ArchiveFindings(new ArchiveFindingsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArchiveFindingsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.ArchiveFindingsAsResult(new ArchiveFindingsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArchiveFindingsRequest](src/AmazonGuardduty/Requests/Detector/ArchiveFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ArchiveFindingsError](src/AmazonGuardduty/Errors/ArchiveFindingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, ArchiveFindingsError&gt;&gt; ArchiveFindingsAsResult(ArchiveFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDetectorResponse&gt; CreateDetector(CreateDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a single GuardDuty detector. A detector is a resource that represents the GuardDuty service. To start using GuardDuty, you must create a detector in each Region where you enable the service. You can have only one detector per account per Region. All data sources are enabled in a new detector by default. When you don't specify any features, with an exception to RUNTIME_MONITORING, all the optional features are enabled by default. When you specify some of the features, any feature that is not specified in the API call gets enabled by default, with an exception to RUNTIME_MONITORING. Specifying both EKS Runtime Monitoring (EKS_RUNTIME_MONITORING) and Runtime Monitoring (RUNTIME_MONITORING) will cause an error. You can add only one of these two features because Runtime Monitoring already includes the threat detection for Amazon EKS resources. For more information, see Runtime Monitoring. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.CreateDetector(new CreateDetectorRequest());
    // TODO: Handle 'response' of type CreateDetectorResponse
}
catch (ApiException<CreateDetectorError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.CreateDetectorAsResult(new CreateDetectorRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDetectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDetectorRequest](src/AmazonGuardduty/Requests/Detector/CreateDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDetectorResponse](src/AmazonGuardduty/Models/CreateDetectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateDetectorError](src/AmazonGuardduty/Errors/CreateDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDetectorResponse, CreateDetectorError&gt;&gt; CreateDetectorAsResult(CreateDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateFilterResponse&gt; CreateFilter(CreateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a filter using the specified finding criteria. The maximum number of saved filters per Amazon Web Services account per Region is 100. For more information, see Quotas for GuardDuty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.CreateFilter(new CreateFilterRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type CreateFilterResponse
}
catch (ApiException<CreateFilterError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.CreateFilterAsResult(new CreateFilterRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFilterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFilterRequest](src/AmazonGuardduty/Requests/Detector/CreateFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFilterResponse](src/AmazonGuardduty/Models/CreateFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateFilterError](src/AmazonGuardduty/Errors/CreateFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFilterResponse, CreateFilterError&gt;&gt; CreateFilterAsResult(CreateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateIpSetResponse&gt; CreateIpSet(CreateIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new IPSet, which is called a trusted IP list in the console user interface. An IPSet is a list of IP addresses that are trusted for secure communication with Amazon Web Services infrastructure and applications. GuardDuty doesn't generate findings for IP addresses that are included in IPSets. Only users from the administrator account can use this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.CreateIpSet(new CreateIpSetRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type CreateIpSetResponse
}
catch (ApiException<CreateIpSetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.CreateIpSetAsResult(new CreateIpSetRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateIpSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIpSetRequest](src/AmazonGuardduty/Requests/Detector/CreateIpSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIpSetResponse](src/AmazonGuardduty/Models/CreateIpSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateIpSetError](src/AmazonGuardduty/Errors/CreateIpSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateIpSetResponse, CreateIpSetError&gt;&gt; CreateIpSetAsResult(CreateIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateMembersResponse&gt; CreateMembers(CreateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates member accounts of the current Amazon Web Services account by specifying a list of Amazon Web Services account IDs. This step is a prerequisite for managing the associated member accounts either by invitation or through an organization. As a delegated administrator, using CreateMembers will enable GuardDuty in the added member accounts, with the exception of the organization delegated administrator account. A delegated administrator must enable GuardDuty prior to being added as a member. When you use CreateMembers as an Organizations delegated administrator, GuardDuty applies your organization's auto-enable settings to the member accounts in this request, irrespective of the accounts being new or existing members. For more information about the existing auto-enable settings for your organization, see DescribeOrganizationConfiguration. If you disassociate a member account that was added by invitation, the member account details obtained from this API, including the associated email addresses, will be retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associa

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.CreateMembers(new CreateMembersRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type CreateMembersResponse
}
catch (ApiException<CreateMembersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.CreateMembersAsResult(new CreateMembersRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMembersRequest](src/AmazonGuardduty/Requests/Detector/CreateMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMembersResponse](src/AmazonGuardduty/Models/CreateMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateMembersError](src/AmazonGuardduty/Errors/CreateMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMembersResponse, CreateMembersError&gt;&gt; CreateMembersAsResult(CreateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePublishingDestinationResponse&gt; CreatePublishingDestination(CreatePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a publishing destination where you can export your GuardDuty findings. Before you start exporting the findings, the destination resource must exist.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.CreatePublishingDestination(new CreatePublishingDestinationRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type CreatePublishingDestinationResponse
}
catch (ApiException<CreatePublishingDestinationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.CreatePublishingDestinationAsResult(new CreatePublishingDestinationRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreatePublishingDestinationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePublishingDestinationRequest](src/AmazonGuardduty/Requests/Detector/CreatePublishingDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePublishingDestinationResponse](src/AmazonGuardduty/Models/CreatePublishingDestinationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreatePublishingDestinationError](src/AmazonGuardduty/Errors/CreatePublishingDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreatePublishingDestinationResponse, CreatePublishingDestinationError&gt;&gt; CreatePublishingDestinationAsResult(CreatePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateSampleFindings(CreateSampleFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates sample findings of types specified by the list of finding types. If 'NULL' is specified for findingTypes, the API generates sample findings of all supported finding types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.CreateSampleFindings(new CreateSampleFindingsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateSampleFindingsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.CreateSampleFindingsAsResult(new CreateSampleFindingsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSampleFindingsRequest](src/AmazonGuardduty/Requests/Detector/CreateSampleFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateSampleFindingsError](src/AmazonGuardduty/Errors/CreateSampleFindingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateSampleFindingsError&gt;&gt; CreateSampleFindingsAsResult(CreateSampleFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateThreatIntelSetResponse&gt; CreateThreatIntelSet(CreateThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new ThreatIntelSet. ThreatIntelSets consist of known malicious IP addresses. GuardDuty generates findings based on ThreatIntelSets. Only users of the administrator account can use this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.CreateThreatIntelSet(new CreateThreatIntelSetRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type CreateThreatIntelSetResponse
}
catch (ApiException<CreateThreatIntelSetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.CreateThreatIntelSetAsResult(new CreateThreatIntelSetRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateThreatIntelSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThreatIntelSetRequest](src/AmazonGuardduty/Requests/Detector/CreateThreatIntelSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateThreatIntelSetResponse](src/AmazonGuardduty/Models/CreateThreatIntelSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateThreatIntelSetError](src/AmazonGuardduty/Errors/CreateThreatIntelSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateThreatIntelSetResponse, CreateThreatIntelSetError&gt;&gt; CreateThreatIntelSetAsResult(CreateThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDetector(DeleteDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon GuardDuty detector that is specified by the detector ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DeleteDetector(new DeleteDetectorRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDetectorError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DeleteDetectorAsResult(new DeleteDetectorRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDetectorRequest](src/AmazonGuardduty/Requests/Detector/DeleteDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteDetectorError](src/AmazonGuardduty/Errors/DeleteDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteDetectorError&gt;&gt; DeleteDetectorAsResult(DeleteDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFilter(DeleteFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the filter specified by the filter name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DeleteFilter(new DeleteFilterRequest
    {
        DetectorId = "some example string",
        FilterName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFilterError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DeleteFilterAsResult(new DeleteFilterRequest
{
    DetectorId = "some example string",
    FilterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFilterRequest](src/AmazonGuardduty/Requests/Detector/DeleteFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteFilterError](src/AmazonGuardduty/Errors/DeleteFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteFilterError&gt;&gt; DeleteFilterAsResult(DeleteFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteIpSet(DeleteIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the IPSet specified by the ipSetId. IPSets are called trusted IP lists in the console user interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DeleteIpSet(new DeleteIpSetRequest
    {
        DetectorId = "some example string",
        IpSetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteIpSetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DeleteIpSetAsResult(new DeleteIpSetRequest
{
    DetectorId = "some example string",
    IpSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIpSetRequest](src/AmazonGuardduty/Requests/Detector/DeleteIpSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteIpSetError](src/AmazonGuardduty/Errors/DeleteIpSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteIpSetError&gt;&gt; DeleteIpSetAsResult(DeleteIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteMembersResponse&gt; DeleteMembers(DeleteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes GuardDuty member accounts (to the current GuardDuty administrator account) specified by the account IDs. With autoEnableOrganizationMembers configuration for your organization set to ALL, you'll receive an error if you attempt to disable GuardDuty for a member account in your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DeleteMembers(new DeleteMembersRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type DeleteMembersResponse
}
catch (ApiException<DeleteMembersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DeleteMembersAsResult(new DeleteMembersRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMembersRequest](src/AmazonGuardduty/Requests/Detector/DeleteMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteMembersResponse](src/AmazonGuardduty/Models/DeleteMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteMembersError](src/AmazonGuardduty/Errors/DeleteMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteMembersResponse, DeleteMembersError&gt;&gt; DeleteMembersAsResult(DeleteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePublishingDestination(DeletePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the publishing definition with the specified destinationId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DeletePublishingDestination(new DeletePublishingDestinationRequest
    {
        DetectorId = "some example string",
        DestinationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePublishingDestinationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DeletePublishingDestinationAsResult(new DeletePublishingDestinationRequest
{
    DetectorId = "some example string",
    DestinationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePublishingDestinationRequest](src/AmazonGuardduty/Requests/Detector/DeletePublishingDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeletePublishingDestinationError](src/AmazonGuardduty/Errors/DeletePublishingDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeletePublishingDestinationError&gt;&gt; DeletePublishingDestinationAsResult(DeletePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteThreatIntelSet(DeleteThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the ThreatIntelSet specified by the ThreatIntelSet ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DeleteThreatIntelSet(new DeleteThreatIntelSetRequest
    {
        DetectorId = "some example string",
        ThreatIntelSetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteThreatIntelSetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DeleteThreatIntelSetAsResult(new DeleteThreatIntelSetRequest
{
    DetectorId = "some example string",
    ThreatIntelSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThreatIntelSetRequest](src/AmazonGuardduty/Requests/Detector/DeleteThreatIntelSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteThreatIntelSetError](src/AmazonGuardduty/Errors/DeleteThreatIntelSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteThreatIntelSetError&gt;&gt; DeleteThreatIntelSetAsResult(DeleteThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeMalwareScansResponse&gt; DescribeMalwareScans(DescribeMalwareScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of malware scans. Each member account can view the malware scans for their own accounts. An administrator can view the malware scans for all the member accounts. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DescribeMalwareScans(new DescribeMalwareScansRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeMalwareScansResponse
}
catch (ApiException<DescribeMalwareScansError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DescribeMalwareScansAsResult(new DescribeMalwareScansRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeMalwareScansResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMalwareScansRequest](src/AmazonGuardduty/Requests/Detector/DescribeMalwareScansRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeMalwareScansResponse](src/AmazonGuardduty/Models/DescribeMalwareScansResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DescribeMalwareScansError](src/AmazonGuardduty/Errors/DescribeMalwareScansError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeMalwareScansResponse, DescribeMalwareScansError&gt;&gt; DescribeMalwareScansAsResult(DescribeMalwareScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeOrganizationConfigurationResponse&gt; DescribeOrganizationConfiguration2(DescribeOrganizationConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the account selected as the delegated administrator for GuardDuty. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DescribeOrganizationConfiguration2(
        new DescribeOrganizationConfiguration2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type DescribeOrganizationConfigurationResponse
}
catch (ApiException<DescribeOrganizationConfiguration2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DescribeOrganizationConfiguration2AsResult(
    new DescribeOrganizationConfiguration2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeOrganizationConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeOrganizationConfiguration2Request](src/AmazonGuardduty/Requests/Detector/DescribeOrganizationConfiguration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeOrganizationConfigurationResponse](src/AmazonGuardduty/Models/DescribeOrganizationConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DescribeOrganizationConfiguration2Error](src/AmazonGuardduty/Errors/DescribeOrganizationConfiguration2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeOrganizationConfigurationResponse, DescribeOrganizationConfiguration2Error&gt;&gt; DescribeOrganizationConfiguration2AsResult(DescribeOrganizationConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribePublishingDestinationResponse&gt; DescribePublishingDestination(DescribePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the publishing destination specified by the provided destinationId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DescribePublishingDestination(new DescribePublishingDestinationRequest
    {
        DetectorId = "some example string",
        DestinationId = "some example string",
    });
    // TODO: Handle 'response' of type DescribePublishingDestinationResponse
}
catch (ApiException<DescribePublishingDestinationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DescribePublishingDestinationAsResult(new DescribePublishingDestinationRequest
{
    DetectorId = "some example string",
    DestinationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribePublishingDestinationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePublishingDestinationRequest](src/AmazonGuardduty/Requests/Detector/DescribePublishingDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribePublishingDestinationResponse](src/AmazonGuardduty/Models/DescribePublishingDestinationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DescribePublishingDestinationError](src/AmazonGuardduty/Errors/DescribePublishingDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribePublishingDestinationResponse, DescribePublishingDestinationError&gt;&gt; DescribePublishingDestinationAsResult(DescribePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateFromAdministratorAccount2(DisassociateFromAdministratorAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates the current GuardDuty member account from its administrator account. When you disassociate an invited member from a GuardDuty delegated administrator, the member account details obtained from the CreateMembers API, including the associated email addresses, are retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associated with a member account, the delegated administrator must invoke the DeleteMembers API. With autoEnableOrganizationMembers configuration for your organization set to ALL, you'll receive an error if you attempt to disable GuardDuty in a member account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DisassociateFromAdministratorAccount2(
        new DisassociateFromAdministratorAccount2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateFromAdministratorAccount2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DisassociateFromAdministratorAccount2AsResult(
    new DisassociateFromAdministratorAccount2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateFromAdministratorAccount2Request](src/AmazonGuardduty/Requests/Detector/DisassociateFromAdministratorAccount2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DisassociateFromAdministratorAccount2Error](src/AmazonGuardduty/Errors/DisassociateFromAdministratorAccount2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateFromAdministratorAccount2Error&gt;&gt; DisassociateFromAdministratorAccount2AsResult(DisassociateFromAdministratorAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateFromMasterAccount(DisassociateFromMasterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates the current GuardDuty member account from its administrator account. When you disassociate an invited member from a GuardDuty delegated administrator, the member account details obtained from the CreateMembers API, including the associated email addresses, are retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associated with a member account, the delegated administrator must invoke the DeleteMembers API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DisassociateFromMasterAccount(new DisassociateFromMasterAccountRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateFromMasterAccountError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DisassociateFromMasterAccountAsResult(new DisassociateFromMasterAccountRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateFromMasterAccountRequest](src/AmazonGuardduty/Requests/Detector/DisassociateFromMasterAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DisassociateFromMasterAccountError](src/AmazonGuardduty/Errors/DisassociateFromMasterAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateFromMasterAccountError&gt;&gt; DisassociateFromMasterAccountAsResult(DisassociateFromMasterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateMembersResponse&gt; DisassociateMembers(DisassociateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates GuardDuty member accounts (from the current administrator account) specified by the account IDs. When you disassociate an invited member from a GuardDuty delegated administrator, the member account details obtained from the CreateMembers API, including the associated email addresses, are retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associated with a member account, the delegated administrator must invoke the DeleteMembers API. With autoEnableOrganizationMembers configuration for your organization set to ALL, you'll receive an error if you attempt to disassociate a member account before removing them from your organization. If you disassociate a member account that was added by invitation, the member account details obtained from this API, including the associated email addresses, will be retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associated with a member account, the delegated administrator must invoke the DeleteMembers

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.DisassociateMembers(new DisassociateMembersRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type DisassociateMembersResponse
}
catch (ApiException<DisassociateMembersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.DisassociateMembersAsResult(new DisassociateMembersRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisassociateMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateMembersRequest](src/AmazonGuardduty/Requests/Detector/DisassociateMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateMembersResponse](src/AmazonGuardduty/Models/DisassociateMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DisassociateMembersError](src/AmazonGuardduty/Errors/DisassociateMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisassociateMembersResponse, DisassociateMembersError&gt;&gt; DisassociateMembersAsResult(DisassociateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAdministratorAccountResponse&gt; GetAdministratorAccount2(GetAdministratorAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the details of the GuardDuty administrator account associated with the current GuardDuty member account. Based on the type of account that runs this API, the following list shows how the API behavior varies: When the GuardDuty administrator account runs this API, it will return success (HTTP 200) but no content. When a member account runs this API, it will return the details of the GuardDuty administrator account that is associated with this calling member account. When an individual account (not associated with an organization) runs this API, it will return success (HTTP 200) but no content.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetAdministratorAccount2(new GetAdministratorAccount2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetAdministratorAccountResponse
}
catch (ApiException<GetAdministratorAccount2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetAdministratorAccount2AsResult(new GetAdministratorAccount2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAdministratorAccountResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAdministratorAccount2Request](src/AmazonGuardduty/Requests/Detector/GetAdministratorAccount2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAdministratorAccountResponse](src/AmazonGuardduty/Models/GetAdministratorAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetAdministratorAccount2Error](src/AmazonGuardduty/Errors/GetAdministratorAccount2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAdministratorAccountResponse, GetAdministratorAccount2Error&gt;&gt; GetAdministratorAccount2AsResult(GetAdministratorAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCoverageStatisticsResponse&gt; GetCoverageStatistics(GetCoverageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves aggregated statistics for your account. If you are a GuardDuty administrator, you can retrieve the statistics for all the resources associated with the active member accounts in your organization who have enabled Runtime Monitoring and have the GuardDuty security agent running on their resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetCoverageStatistics(new GetCoverageStatisticsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetCoverageStatisticsResponse
}
catch (ApiException<GetCoverageStatisticsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetCoverageStatisticsAsResult(new GetCoverageStatisticsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCoverageStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoverageStatisticsRequest](src/AmazonGuardduty/Requests/Detector/GetCoverageStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoverageStatisticsResponse](src/AmazonGuardduty/Models/GetCoverageStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetCoverageStatisticsError](src/AmazonGuardduty/Errors/GetCoverageStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCoverageStatisticsResponse, GetCoverageStatisticsError&gt;&gt; GetCoverageStatisticsAsResult(GetCoverageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDetectorResponse&gt; GetDetector(GetDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a GuardDuty detector specified by the detectorId. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetDetector(new GetDetectorRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type GetDetectorResponse
}
catch (ApiException<GetDetectorError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetDetectorAsResult(new GetDetectorRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDetectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDetectorRequest](src/AmazonGuardduty/Requests/Detector/GetDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDetectorResponse](src/AmazonGuardduty/Models/GetDetectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetDetectorError](src/AmazonGuardduty/Errors/GetDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDetectorResponse, GetDetectorError&gt;&gt; GetDetectorAsResult(GetDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFilterResponse&gt; GetFilter(GetFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of the filter specified by the filter name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetFilter(new GetFilterRequest
    {
        DetectorId = "some example string",
        FilterName = "some example string",
    });
    // TODO: Handle 'response' of type GetFilterResponse
}
catch (ApiException<GetFilterError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetFilterAsResult(new GetFilterRequest
{
    DetectorId = "some example string",
    FilterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFilterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFilterRequest](src/AmazonGuardduty/Requests/Detector/GetFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFilterResponse](src/AmazonGuardduty/Models/GetFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetFilterError](src/AmazonGuardduty/Errors/GetFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFilterResponse, GetFilterError&gt;&gt; GetFilterAsResult(GetFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFindingsResponse&gt; GetFindings(GetFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes Amazon GuardDuty findings specified by finding IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetFindings(new GetFindingsRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type GetFindingsResponse
}
catch (ApiException<GetFindingsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetFindingsAsResult(new GetFindingsRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFindingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFindingsRequest](src/AmazonGuardduty/Requests/Detector/GetFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingsResponse](src/AmazonGuardduty/Models/GetFindingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetFindingsError](src/AmazonGuardduty/Errors/GetFindingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFindingsResponse, GetFindingsError&gt;&gt; GetFindingsAsResult(GetFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFindingsStatisticsResponse&gt; GetFindingsStatistics(GetFindingsStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists GuardDuty findings statistics for the specified detector ID. You must provide either findingStatisticTypes or groupBy parameter, and not both. You can use the maxResults and orderBy parameters only when using groupBy. There might be regional differences because some flags might not be available in all the Regions where GuardDuty is currently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetFindingsStatistics(new GetFindingsStatisticsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetFindingsStatisticsResponse
}
catch (ApiException<GetFindingsStatisticsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetFindingsStatisticsAsResult(new GetFindingsStatisticsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFindingsStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFindingsStatisticsRequest](src/AmazonGuardduty/Requests/Detector/GetFindingsStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingsStatisticsResponse](src/AmazonGuardduty/Models/GetFindingsStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetFindingsStatisticsError](src/AmazonGuardduty/Errors/GetFindingsStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFindingsStatisticsResponse, GetFindingsStatisticsError&gt;&gt; GetFindingsStatisticsAsResult(GetFindingsStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIpSetResponse&gt; GetIpSet(GetIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the IPSet specified by the ipSetId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetIpSet(new GetIpSetRequest
    {
        DetectorId = "some example string",
        IpSetId = "some example string",
    });
    // TODO: Handle 'response' of type GetIpSetResponse
}
catch (ApiException<GetIpSetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetIpSetAsResult(new GetIpSetRequest
{
    DetectorId = "some example string",
    IpSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetIpSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIpSetRequest](src/AmazonGuardduty/Requests/Detector/GetIpSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIpSetResponse](src/AmazonGuardduty/Models/GetIpSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetIpSetError](src/AmazonGuardduty/Errors/GetIpSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetIpSetResponse, GetIpSetError&gt;&gt; GetIpSetAsResult(GetIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMalwareScanSettingsResponse&gt; GetMalwareScanSettings(GetMalwareScanSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of the malware scan settings. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetMalwareScanSettings(new GetMalwareScanSettingsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetMalwareScanSettingsResponse
}
catch (ApiException<GetMalwareScanSettingsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetMalwareScanSettingsAsResult(new GetMalwareScanSettingsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMalwareScanSettingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMalwareScanSettingsRequest](src/AmazonGuardduty/Requests/Detector/GetMalwareScanSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMalwareScanSettingsResponse](src/AmazonGuardduty/Models/GetMalwareScanSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMalwareScanSettingsError](src/AmazonGuardduty/Errors/GetMalwareScanSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMalwareScanSettingsResponse, GetMalwareScanSettingsError&gt;&gt; GetMalwareScanSettingsAsResult(GetMalwareScanSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMasterAccountResponse&gt; GetMasterAccount(GetMasterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the details for the GuardDuty administrator account associated with the current GuardDuty member account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetMasterAccount(new GetMasterAccountRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetMasterAccountResponse
}
catch (ApiException<GetMasterAccountError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetMasterAccountAsResult(new GetMasterAccountRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMasterAccountResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMasterAccountRequest](src/AmazonGuardduty/Requests/Detector/GetMasterAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMasterAccountResponse](src/AmazonGuardduty/Models/GetMasterAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMasterAccountError](src/AmazonGuardduty/Errors/GetMasterAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMasterAccountResponse, GetMasterAccountError&gt;&gt; GetMasterAccountAsResult(GetMasterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMemberDetectorsResponse&gt; GetMemberDetectors(GetMemberDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes which data sources are enabled for the member account's detector. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetMemberDetectors(new GetMemberDetectorsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetMemberDetectorsResponse
}
catch (ApiException<GetMemberDetectorsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetMemberDetectorsAsResult(new GetMemberDetectorsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMemberDetectorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMemberDetectorsRequest](src/AmazonGuardduty/Requests/Detector/GetMemberDetectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMemberDetectorsResponse](src/AmazonGuardduty/Models/GetMemberDetectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMemberDetectorsError](src/AmazonGuardduty/Errors/GetMemberDetectorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMemberDetectorsResponse, GetMemberDetectorsError&gt;&gt; GetMemberDetectorsAsResult(GetMemberDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMembersResponse&gt; GetMembers(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves GuardDuty member accounts (of the current GuardDuty administrator account) specified by the account IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetMembers(new GetMembersRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type GetMembersResponse
}
catch (ApiException<GetMembersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetMembersAsResult(new GetMembersRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMembersRequest](src/AmazonGuardduty/Requests/Detector/GetMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMembersResponse](src/AmazonGuardduty/Models/GetMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMembersError](src/AmazonGuardduty/Errors/GetMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMembersResponse, GetMembersError&gt;&gt; GetMembersAsResult(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRemainingFreeTrialDaysResponse&gt; GetRemainingFreeTrialDays(GetRemainingFreeTrialDaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the number of days left for each data source used in the free trial period.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetRemainingFreeTrialDays(new GetRemainingFreeTrialDaysRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetRemainingFreeTrialDaysResponse
}
catch (ApiException<GetRemainingFreeTrialDaysError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetRemainingFreeTrialDaysAsResult(new GetRemainingFreeTrialDaysRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRemainingFreeTrialDaysResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRemainingFreeTrialDaysRequest](src/AmazonGuardduty/Requests/Detector/GetRemainingFreeTrialDaysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRemainingFreeTrialDaysResponse](src/AmazonGuardduty/Models/GetRemainingFreeTrialDaysResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetRemainingFreeTrialDaysError](src/AmazonGuardduty/Errors/GetRemainingFreeTrialDaysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRemainingFreeTrialDaysResponse, GetRemainingFreeTrialDaysError&gt;&gt; GetRemainingFreeTrialDaysAsResult(GetRemainingFreeTrialDaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetThreatIntelSetResponse&gt; GetThreatIntelSet(GetThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the ThreatIntelSet that is specified by the ThreatIntelSet ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetThreatIntelSet(new GetThreatIntelSetRequest
    {
        DetectorId = "some example string",
        ThreatIntelSetId = "some example string",
    });
    // TODO: Handle 'response' of type GetThreatIntelSetResponse
}
catch (ApiException<GetThreatIntelSetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetThreatIntelSetAsResult(new GetThreatIntelSetRequest
{
    DetectorId = "some example string",
    ThreatIntelSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetThreatIntelSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetThreatIntelSetRequest](src/AmazonGuardduty/Requests/Detector/GetThreatIntelSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetThreatIntelSetResponse](src/AmazonGuardduty/Models/GetThreatIntelSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetThreatIntelSetError](src/AmazonGuardduty/Errors/GetThreatIntelSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetThreatIntelSetResponse, GetThreatIntelSetError&gt;&gt; GetThreatIntelSetAsResult(GetThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetUsageStatisticsResponse&gt; GetUsageStatistics(GetUsageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon GuardDuty usage statistics over the last 30 days for the specified detector ID. For newly enabled detectors or data sources, the cost returned will include only the usage so far under 30 days. This may differ from the cost metrics in the console, which project usage over 30 days to provide a monthly cost estimate. For more information, see Understanding How Usage Costs are Calculated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.GetUsageStatistics(new GetUsageStatisticsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetUsageStatisticsResponse
}
catch (ApiException<GetUsageStatisticsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.GetUsageStatisticsAsResult(new GetUsageStatisticsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetUsageStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUsageStatisticsRequest](src/AmazonGuardduty/Requests/Detector/GetUsageStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetUsageStatisticsResponse](src/AmazonGuardduty/Models/GetUsageStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetUsageStatisticsError](src/AmazonGuardduty/Errors/GetUsageStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetUsageStatisticsResponse, GetUsageStatisticsError&gt;&gt; GetUsageStatisticsAsResult(GetUsageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InviteMembersResponse&gt; InviteMembers(InviteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invites Amazon Web Services accounts to become members of an organization administered by the Amazon Web Services account that invokes this API. If you are using Amazon Web Services Organizations to manage your GuardDuty environment, this step is not needed. For more information, see Managing accounts with organizations. To invite Amazon Web Services accounts, the first step is to ensure that GuardDuty has been enabled in the potential member accounts. You can now invoke this API to add accounts by invitation. The invited accounts can either accept or decline the invitation from their GuardDuty accounts. Each invited Amazon Web Services account can choose to accept the invitation from only one Amazon Web Services account. For more information, see Managing GuardDuty accounts by invitation. After the invite has been accepted and you choose to disassociate a member account (by using DisassociateMembers) from your account, the details of the member account obtained by invoking CreateMembers, including the associated email addresses, will be retained. This is done so that you can invoke InviteMembers without the need to invoke CreateMembers again. To remove the details associated with

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.InviteMembers(new InviteMembersRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type InviteMembersResponse
}
catch (ApiException<InviteMembersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.InviteMembersAsResult(new InviteMembersRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InviteMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InviteMembersRequest](src/AmazonGuardduty/Requests/Detector/InviteMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InviteMembersResponse](src/AmazonGuardduty/Models/InviteMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[InviteMembersError](src/AmazonGuardduty/Errors/InviteMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InviteMembersResponse, InviteMembersError&gt;&gt; InviteMembersAsResult(InviteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoverageResponse&gt; ListCoverage(ListCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists coverage details for your GuardDuty account. If you're a GuardDuty administrator, you can retrieve all resources associated with the active member accounts in your organization. Make sure the accounts have Runtime Monitoring enabled and GuardDuty agent running on their resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.ListCoverage(new ListCoverageRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type ListCoverageResponse
}
catch (ApiException<ListCoverageError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.ListCoverageAsResult(new ListCoverageRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCoverageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCoverageRequest](src/AmazonGuardduty/Requests/Detector/ListCoverageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoverageResponse](src/AmazonGuardduty/Models/ListCoverageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListCoverageError](src/AmazonGuardduty/Errors/ListCoverageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCoverageResponse, ListCoverageError&gt;&gt; ListCoverageAsResult(ListCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDetectorsResponse&gt; ListDetectors(ListDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists detectorIds of all the existing Amazon GuardDuty detector resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.ListDetectors(new ListDetectorsRequest());
    // TODO: Handle 'response' of type ListDetectorsResponse
}
catch (ApiException<ListDetectorsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.ListDetectorsAsResult(new ListDetectorsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDetectorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDetectorsRequest](src/AmazonGuardduty/Requests/Detector/ListDetectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDetectorsResponse](src/AmazonGuardduty/Models/ListDetectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListDetectorsError](src/AmazonGuardduty/Errors/ListDetectorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDetectorsResponse, ListDetectorsError&gt;&gt; ListDetectorsAsResult(ListDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFiltersResponse&gt; ListFilters(ListFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the current filters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.ListFilters(new ListFiltersRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type ListFiltersResponse
}
catch (ApiException<ListFiltersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.ListFiltersAsResult(new ListFiltersRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFiltersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFiltersRequest](src/AmazonGuardduty/Requests/Detector/ListFiltersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFiltersResponse](src/AmazonGuardduty/Models/ListFiltersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListFiltersError](src/AmazonGuardduty/Errors/ListFiltersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFiltersResponse, ListFiltersError&gt;&gt; ListFiltersAsResult(ListFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFindingsResponse&gt; ListFindings(ListFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists GuardDuty findings for the specified detector ID. There might be regional differences because some flags might not be available in all the Regions where GuardDuty is currently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.ListFindings(new ListFindingsRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type ListFindingsResponse
}
catch (ApiException<ListFindingsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.ListFindingsAsResult(new ListFindingsRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFindingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFindingsRequest](src/AmazonGuardduty/Requests/Detector/ListFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFindingsResponse](src/AmazonGuardduty/Models/ListFindingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListFindingsError](src/AmazonGuardduty/Errors/ListFindingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFindingsResponse, ListFindingsError&gt;&gt; ListFindingsAsResult(ListFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIpSetsResponse&gt; ListIpSets(ListIpSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the IPSets of the GuardDuty service specified by the detector ID. If you use this operation from a member account, the IPSets returned are the IPSets from the associated administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.ListIpSets(new ListIpSetsRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type ListIpSetsResponse
}
catch (ApiException<ListIpSetsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.ListIpSetsAsResult(new ListIpSetsRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListIpSetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIpSetsRequest](src/AmazonGuardduty/Requests/Detector/ListIpSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIpSetsResponse](src/AmazonGuardduty/Models/ListIpSetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListIpSetsError](src/AmazonGuardduty/Errors/ListIpSetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListIpSetsResponse, ListIpSetsError&gt;&gt; ListIpSetsAsResult(ListIpSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMembersResponse&gt; ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists details about all member accounts for the current GuardDuty administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.ListMembers(new ListMembersRequest { DetectorId = "some example string" });
    // TODO: Handle 'response' of type ListMembersResponse
}
catch (ApiException<ListMembersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.ListMembersAsResult(new ListMembersRequest { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMembersRequest](src/AmazonGuardduty/Requests/Detector/ListMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMembersResponse](src/AmazonGuardduty/Models/ListMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListMembersError](src/AmazonGuardduty/Errors/ListMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMembersResponse, ListMembersError&gt;&gt; ListMembersAsResult(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPublishingDestinationsResponse&gt; ListPublishingDestinations(ListPublishingDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of publishing destinations associated with the specified detectorId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.ListPublishingDestinations(new ListPublishingDestinationsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type ListPublishingDestinationsResponse
}
catch (ApiException<ListPublishingDestinationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.ListPublishingDestinationsAsResult(new ListPublishingDestinationsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPublishingDestinationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPublishingDestinationsRequest](src/AmazonGuardduty/Requests/Detector/ListPublishingDestinationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPublishingDestinationsResponse](src/AmazonGuardduty/Models/ListPublishingDestinationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListPublishingDestinationsError](src/AmazonGuardduty/Errors/ListPublishingDestinationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPublishingDestinationsResponse, ListPublishingDestinationsError&gt;&gt; ListPublishingDestinationsAsResult(ListPublishingDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThreatIntelSetsResponse&gt; ListThreatIntelSets(ListThreatIntelSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the ThreatIntelSets of the GuardDuty service specified by the detector ID. If you use this operation from a member account, the ThreatIntelSets associated with the administrator account are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.ListThreatIntelSets(new ListThreatIntelSetsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type ListThreatIntelSetsResponse
}
catch (ApiException<ListThreatIntelSetsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.ListThreatIntelSetsAsResult(new ListThreatIntelSetsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListThreatIntelSetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThreatIntelSetsRequest](src/AmazonGuardduty/Requests/Detector/ListThreatIntelSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThreatIntelSetsResponse](src/AmazonGuardduty/Models/ListThreatIntelSetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListThreatIntelSetsError](src/AmazonGuardduty/Errors/ListThreatIntelSetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListThreatIntelSetsResponse, ListThreatIntelSetsError&gt;&gt; ListThreatIntelSetsAsResult(ListThreatIntelSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartMonitoringMembersResponse&gt; StartMonitoringMembers(StartMonitoringMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Turns on GuardDuty monitoring of the specified member accounts. Use this operation to restart monitoring of accounts that you stopped monitoring with the StopMonitoringMembers operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.StartMonitoringMembers(new StartMonitoringMembersRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type StartMonitoringMembersResponse
}
catch (ApiException<StartMonitoringMembersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.StartMonitoringMembersAsResult(new StartMonitoringMembersRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartMonitoringMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMonitoringMembersRequest](src/AmazonGuardduty/Requests/Detector/StartMonitoringMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartMonitoringMembersResponse](src/AmazonGuardduty/Models/StartMonitoringMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[StartMonitoringMembersError](src/AmazonGuardduty/Errors/StartMonitoringMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartMonitoringMembersResponse, StartMonitoringMembersError&gt;&gt; StartMonitoringMembersAsResult(StartMonitoringMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopMonitoringMembersResponse&gt; StopMonitoringMembers(StopMonitoringMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops GuardDuty monitoring for the specified member accounts. Use the StartMonitoringMembers operation to restart monitoring for those accounts. With autoEnableOrganizationMembers configuration for your organization set to ALL, you'll receive an error if you attempt to stop monitoring the member accounts in your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.StopMonitoringMembers(new StopMonitoringMembersRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type StopMonitoringMembersResponse
}
catch (ApiException<StopMonitoringMembersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.StopMonitoringMembersAsResult(new StopMonitoringMembersRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopMonitoringMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopMonitoringMembersRequest](src/AmazonGuardduty/Requests/Detector/StopMonitoringMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopMonitoringMembersResponse](src/AmazonGuardduty/Models/StopMonitoringMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[StopMonitoringMembersError](src/AmazonGuardduty/Errors/StopMonitoringMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopMonitoringMembersResponse, StopMonitoringMembersError&gt;&gt; StopMonitoringMembersAsResult(StopMonitoringMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UnarchiveFindings(UnarchiveFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unarchives GuardDuty findings specified by the findingIds.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UnarchiveFindings(new UnarchiveFindingsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UnarchiveFindingsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UnarchiveFindingsAsResult(new UnarchiveFindingsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnarchiveFindingsRequest](src/AmazonGuardduty/Requests/Detector/UnarchiveFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UnarchiveFindingsError](src/AmazonGuardduty/Errors/UnarchiveFindingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UnarchiveFindingsError&gt;&gt; UnarchiveFindingsAsResult(UnarchiveFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateDetector(UpdateDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the GuardDuty detector specified by the detector ID. Specifying both EKS Runtime Monitoring (EKS_RUNTIME_MONITORING) and Runtime Monitoring (RUNTIME_MONITORING) will cause an error. You can add only one of these two features because Runtime Monitoring already includes the threat detection for Amazon EKS resources. For more information, see Runtime Monitoring. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UpdateDetector(new UpdateDetectorRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateDetectorError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UpdateDetectorAsResult(new UpdateDetectorRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDetectorRequest](src/AmazonGuardduty/Requests/Detector/UpdateDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateDetectorError](src/AmazonGuardduty/Errors/UpdateDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateDetectorError&gt;&gt; UpdateDetectorAsResult(UpdateDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFilterResponse&gt; UpdateFilter(UpdateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the filter specified by the filter name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UpdateFilter(new UpdateFilterRequest
    {
        DetectorId = "some example string",
        FilterName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFilterResponse
}
catch (ApiException<UpdateFilterError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UpdateFilterAsResult(new UpdateFilterRequest
{
    DetectorId = "some example string",
    FilterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFilterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFilterRequest](src/AmazonGuardduty/Requests/Detector/UpdateFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFilterResponse](src/AmazonGuardduty/Models/UpdateFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateFilterError](src/AmazonGuardduty/Errors/UpdateFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFilterResponse, UpdateFilterError&gt;&gt; UpdateFilterAsResult(UpdateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateFindingsFeedback(UpdateFindingsFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Marks the specified GuardDuty findings as useful or not useful.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UpdateFindingsFeedback(new UpdateFindingsFeedbackRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateFindingsFeedbackError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UpdateFindingsFeedbackAsResult(new UpdateFindingsFeedbackRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFindingsFeedbackRequest](src/AmazonGuardduty/Requests/Detector/UpdateFindingsFeedbackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateFindingsFeedbackError](src/AmazonGuardduty/Errors/UpdateFindingsFeedbackError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateFindingsFeedbackError&gt;&gt; UpdateFindingsFeedbackAsResult(UpdateFindingsFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateIpSet(UpdateIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the IPSet specified by the IPSet ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UpdateIpSet(new UpdateIpSetRequest
    {
        DetectorId = "some example string",
        IpSetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateIpSetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UpdateIpSetAsResult(new UpdateIpSetRequest
{
    DetectorId = "some example string",
    IpSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIpSetRequest](src/AmazonGuardduty/Requests/Detector/UpdateIpSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateIpSetError](src/AmazonGuardduty/Errors/UpdateIpSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateIpSetError&gt;&gt; UpdateIpSetAsResult(UpdateIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateMalwareScanSettings(UpdateMalwareScanSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the malware scan settings. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UpdateMalwareScanSettings(new UpdateMalwareScanSettingsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateMalwareScanSettingsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UpdateMalwareScanSettingsAsResult(new UpdateMalwareScanSettingsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMalwareScanSettingsRequest](src/AmazonGuardduty/Requests/Detector/UpdateMalwareScanSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateMalwareScanSettingsError](src/AmazonGuardduty/Errors/UpdateMalwareScanSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateMalwareScanSettingsError&gt;&gt; UpdateMalwareScanSettingsAsResult(UpdateMalwareScanSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMemberDetectorsResponse&gt; UpdateMemberDetectors(UpdateMemberDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Contains information on member accounts to be updated. Specifying both EKS Runtime Monitoring (EKS_RUNTIME_MONITORING) and Runtime Monitoring (RUNTIME_MONITORING) will cause an error. You can add only one of these two features because Runtime Monitoring already includes the threat detection for Amazon EKS resources. For more information, see Runtime Monitoring. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UpdateMemberDetectors(new UpdateMemberDetectorsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateMemberDetectorsResponse
}
catch (ApiException<UpdateMemberDetectorsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UpdateMemberDetectorsAsResult(new UpdateMemberDetectorsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateMemberDetectorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMemberDetectorsRequest](src/AmazonGuardduty/Requests/Detector/UpdateMemberDetectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMemberDetectorsResponse](src/AmazonGuardduty/Models/UpdateMemberDetectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateMemberDetectorsError](src/AmazonGuardduty/Errors/UpdateMemberDetectorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateMemberDetectorsResponse, UpdateMemberDetectorsError&gt;&gt; UpdateMemberDetectorsAsResult(UpdateMemberDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateOrganizationConfiguration2(UpdateOrganizationConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures the delegated administrator account with the provided values. You must provide a value for either autoEnableOrganizationMembers or autoEnable, but not both. Specifying both EKS Runtime Monitoring (EKS_RUNTIME_MONITORING) and Runtime Monitoring (RUNTIME_MONITORING) will cause an error. You can add only one of these two features because Runtime Monitoring already includes the threat detection for Amazon EKS resources. For more information, see Runtime Monitoring. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UpdateOrganizationConfiguration2(new UpdateOrganizationConfiguration2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateOrganizationConfiguration2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UpdateOrganizationConfiguration2AsResult(new UpdateOrganizationConfiguration2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOrganizationConfiguration2Request](src/AmazonGuardduty/Requests/Detector/UpdateOrganizationConfiguration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateOrganizationConfiguration2Error](src/AmazonGuardduty/Errors/UpdateOrganizationConfiguration2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateOrganizationConfiguration2Error&gt;&gt; UpdateOrganizationConfiguration2AsResult(UpdateOrganizationConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdatePublishingDestination(UpdatePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates information about the publishing destination specified by the destinationId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UpdatePublishingDestination(new UpdatePublishingDestinationRequest
    {
        DetectorId = "some example string",
        DestinationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdatePublishingDestinationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UpdatePublishingDestinationAsResult(new UpdatePublishingDestinationRequest
{
    DetectorId = "some example string",
    DestinationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePublishingDestinationRequest](src/AmazonGuardduty/Requests/Detector/UpdatePublishingDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdatePublishingDestinationError](src/AmazonGuardduty/Errors/UpdatePublishingDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdatePublishingDestinationError&gt;&gt; UpdatePublishingDestinationAsResult(UpdatePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateThreatIntelSet(UpdateThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the ThreatIntelSet specified by the ThreatIntelSet ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detector.UpdateThreatIntelSet(new UpdateThreatIntelSetRequest
    {
        DetectorId = "some example string",
        ThreatIntelSetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateThreatIntelSetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Detector.UpdateThreatIntelSetAsResult(new UpdateThreatIntelSetRequest
{
    DetectorId = "some example string",
    ThreatIntelSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThreatIntelSetRequest](src/AmazonGuardduty/Requests/Detector/UpdateThreatIntelSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateThreatIntelSetError](src/AmazonGuardduty/Errors/UpdateThreatIntelSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateThreatIntelSetError&gt;&gt; UpdateThreatIntelSetAsResult(UpdateThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Filter

> Source: [Filter](src/AmazonGuardduty/Api/Filter.cs)

<details>
<summary><code>Task&lt;CreateFilterResponse&gt; CreateFilter2(CreateFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a filter using the specified finding criteria. The maximum number of saved filters per Amazon Web Services account per Region is 100. For more information, see Quotas for GuardDuty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filter.CreateFilter2(new CreateFilter2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type CreateFilterResponse
}
catch (ApiException<CreateFilter2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filter.CreateFilter2AsResult(new CreateFilter2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFilterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFilter2Request](src/AmazonGuardduty/Requests/Filter/CreateFilter2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFilterResponse](src/AmazonGuardduty/Models/CreateFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateFilter2Error](src/AmazonGuardduty/Errors/CreateFilter2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFilterResponse, CreateFilter2Error&gt;&gt; CreateFilter2AsResult(CreateFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFilter2(DeleteFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the filter specified by the filter name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filter.DeleteFilter2(new DeleteFilter2Request
    {
        DetectorId = "some example string",
        FilterName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFilter2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filter.DeleteFilter2AsResult(new DeleteFilter2Request
{
    DetectorId = "some example string",
    FilterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFilter2Request](src/AmazonGuardduty/Requests/Filter/DeleteFilter2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteFilter2Error](src/AmazonGuardduty/Errors/DeleteFilter2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteFilter2Error&gt;&gt; DeleteFilter2AsResult(DeleteFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFilterResponse&gt; GetFilter2(GetFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of the filter specified by the filter name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filter.GetFilter2(new GetFilter2Request
    {
        DetectorId = "some example string",
        FilterName = "some example string",
    });
    // TODO: Handle 'response' of type GetFilterResponse
}
catch (ApiException<GetFilter2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filter.GetFilter2AsResult(new GetFilter2Request
{
    DetectorId = "some example string",
    FilterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFilterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFilter2Request](src/AmazonGuardduty/Requests/Filter/GetFilter2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFilterResponse](src/AmazonGuardduty/Models/GetFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetFilter2Error](src/AmazonGuardduty/Errors/GetFilter2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFilterResponse, GetFilter2Error&gt;&gt; GetFilter2AsResult(GetFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFiltersResponse&gt; ListFilters2(ListFilters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the current filters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filter.ListFilters2(new ListFilters2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type ListFiltersResponse
}
catch (ApiException<ListFilters2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filter.ListFilters2AsResult(new ListFilters2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFiltersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFilters2Request](src/AmazonGuardduty/Requests/Filter/ListFilters2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFiltersResponse](src/AmazonGuardduty/Models/ListFiltersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListFilters2Error](src/AmazonGuardduty/Errors/ListFilters2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFiltersResponse, ListFilters2Error&gt;&gt; ListFilters2AsResult(ListFilters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFilterResponse&gt; UpdateFilter2(UpdateFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the filter specified by the filter name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filter.UpdateFilter2(new UpdateFilter2Request
    {
        DetectorId = "some example string",
        FilterName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFilterResponse
}
catch (ApiException<UpdateFilter2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filter.UpdateFilter2AsResult(new UpdateFilter2Request
{
    DetectorId = "some example string",
    FilterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFilterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFilter2Request](src/AmazonGuardduty/Requests/Filter/UpdateFilter2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFilterResponse](src/AmazonGuardduty/Models/UpdateFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateFilter2Error](src/AmazonGuardduty/Errors/UpdateFilter2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFilterResponse, UpdateFilter2Error&gt;&gt; UpdateFilter2AsResult(UpdateFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Findings

> Source: [Findings](src/AmazonGuardduty/Api/Findings.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArchiveFindings2(ArchiveFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Archives GuardDuty findings that are specified by the list of finding IDs. Only the administrator account can archive findings. Member accounts don't have permission to archive findings from their accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.ArchiveFindings2(new ArchiveFindings2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArchiveFindings2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Findings.ArchiveFindings2AsResult(new ArchiveFindings2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArchiveFindings2Request](src/AmazonGuardduty/Requests/Findings/ArchiveFindings2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ArchiveFindings2Error](src/AmazonGuardduty/Errors/ArchiveFindings2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, ArchiveFindings2Error&gt;&gt; ArchiveFindings2AsResult(ArchiveFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateSampleFindings2(CreateSampleFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates sample findings of types specified by the list of finding types. If 'NULL' is specified for findingTypes, the API generates sample findings of all supported finding types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.CreateSampleFindings2(new CreateSampleFindings2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateSampleFindings2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Findings.CreateSampleFindings2AsResult(new CreateSampleFindings2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSampleFindings2Request](src/AmazonGuardduty/Requests/Findings/CreateSampleFindings2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateSampleFindings2Error](src/AmazonGuardduty/Errors/CreateSampleFindings2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateSampleFindings2Error&gt;&gt; CreateSampleFindings2AsResult(CreateSampleFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFindingsResponse&gt; GetFindings2(GetFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes Amazon GuardDuty findings specified by finding IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.GetFindings2(new GetFindings2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type GetFindingsResponse
}
catch (ApiException<GetFindings2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Findings.GetFindings2AsResult(new GetFindings2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFindingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFindings2Request](src/AmazonGuardduty/Requests/Findings/GetFindings2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingsResponse](src/AmazonGuardduty/Models/GetFindingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetFindings2Error](src/AmazonGuardduty/Errors/GetFindings2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFindingsResponse, GetFindings2Error&gt;&gt; GetFindings2AsResult(GetFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFindingsStatisticsResponse&gt; GetFindingsStatistics2(GetFindingsStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists GuardDuty findings statistics for the specified detector ID. You must provide either findingStatisticTypes or groupBy parameter, and not both. You can use the maxResults and orderBy parameters only when using groupBy. There might be regional differences because some flags might not be available in all the Regions where GuardDuty is currently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.GetFindingsStatistics2(new GetFindingsStatistics2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetFindingsStatisticsResponse
}
catch (ApiException<GetFindingsStatistics2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Findings.GetFindingsStatistics2AsResult(new GetFindingsStatistics2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFindingsStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFindingsStatistics2Request](src/AmazonGuardduty/Requests/Findings/GetFindingsStatistics2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingsStatisticsResponse](src/AmazonGuardduty/Models/GetFindingsStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetFindingsStatistics2Error](src/AmazonGuardduty/Errors/GetFindingsStatistics2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFindingsStatisticsResponse, GetFindingsStatistics2Error&gt;&gt; GetFindingsStatistics2AsResult(GetFindingsStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFindingsResponse&gt; ListFindings2(ListFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists GuardDuty findings for the specified detector ID. There might be regional differences because some flags might not be available in all the Regions where GuardDuty is currently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.ListFindings2(new ListFindings2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type ListFindingsResponse
}
catch (ApiException<ListFindings2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Findings.ListFindings2AsResult(new ListFindings2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFindingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFindings2Request](src/AmazonGuardduty/Requests/Findings/ListFindings2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFindingsResponse](src/AmazonGuardduty/Models/ListFindingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListFindings2Error](src/AmazonGuardduty/Errors/ListFindings2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFindingsResponse, ListFindings2Error&gt;&gt; ListFindings2AsResult(ListFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UnarchiveFindings2(UnarchiveFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unarchives GuardDuty findings specified by the findingIds.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.UnarchiveFindings2(new UnarchiveFindings2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UnarchiveFindings2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Findings.UnarchiveFindings2AsResult(new UnarchiveFindings2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnarchiveFindings2Request](src/AmazonGuardduty/Requests/Findings/UnarchiveFindings2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UnarchiveFindings2Error](src/AmazonGuardduty/Errors/UnarchiveFindings2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UnarchiveFindings2Error&gt;&gt; UnarchiveFindings2AsResult(UnarchiveFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateFindingsFeedback2(UpdateFindingsFeedback2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Marks the specified GuardDuty findings as useful or not useful.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.UpdateFindingsFeedback2(new UpdateFindingsFeedback2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateFindingsFeedback2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Findings.UpdateFindingsFeedback2AsResult(new UpdateFindingsFeedback2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFindingsFeedback2Request](src/AmazonGuardduty/Requests/Findings/UpdateFindingsFeedback2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateFindingsFeedback2Error](src/AmazonGuardduty/Errors/UpdateFindingsFeedback2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateFindingsFeedback2Error&gt;&gt; UpdateFindingsFeedback2AsResult(UpdateFindingsFeedback2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InvestigationApi

> Source: [InvestigationApi](src/AmazonGuardduty/Api/InvestigationApi.cs)

<details>
<summary><code>Task&lt;CreateInvestigationResponse&gt; CreateInvestigation(CreateInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API is currently available as a preview. During the preview, you can initiate up to 10 investigations per account per day, with a total limit of 100 investigations per account. This feature is available in the following Amazon Web Services Regions: US East (N. Virginia), US East (Ohio), US West (Oregon), Canada (Central), Europe (Frankfurt), Europe (Ireland), Europe (London), Europe (Paris), Europe (Stockholm), and Asia Pacific (Tokyo). Initiates a GuardDuty investigation that automatically analyzes security findings, correlates related activity, performs account-level analysis, and produces a structured investigation summary with recommended next steps. Only the administrator account can create an investigation. Member accounts don't have permission to create investigations from their accounts. To use this operation, the AI_ANALYST feature must be enabled on your detector. This feature uses Amazon Bedrock models that leverage Cross-Region Inference (CRIS), which automatically selects the optimal Amazon Web Services Region within your geography to process the investigation analysis and generate the investigation report. This maximizes available compute resources, model availab

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InvestigationApi.CreateInvestigation(new CreateInvestigationRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type CreateInvestigationResponse
}
catch (ApiException<CreateInvestigationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InvestigationApi.CreateInvestigationAsResult(new CreateInvestigationRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateInvestigationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInvestigationRequest](src/AmazonGuardduty/Requests/InvestigationApi/CreateInvestigationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateInvestigationResponse](src/AmazonGuardduty/Models/CreateInvestigationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateInvestigationError](src/AmazonGuardduty/Errors/CreateInvestigationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateInvestigationResponse, CreateInvestigationError&gt;&gt; CreateInvestigationAsResult(CreateInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetInvestigationResponse&gt; GetInvestigation(GetInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API is currently available as a preview. This feature is available in the following Amazon Web Services Regions: US East (N. Virginia), US East (Ohio), US West (Oregon), Canada (Central), Europe (Frankfurt), Europe (Ireland), Europe (London), Europe (Paris), Europe (Stockholm), and Asia Pacific (Tokyo). Retrieves the results and status of a specific GuardDuty investigation. An administrator account can retrieve any investigation within the organization. Member accounts can only retrieve investigations that belong to them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InvestigationApi.GetInvestigation(new GetInvestigationRequest
    {
        DetectorId = "some example string",
        InvestigationId = "some example string",
    });
    // TODO: Handle 'response' of type GetInvestigationResponse
}
catch (ApiException<GetInvestigationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InvestigationApi.GetInvestigationAsResult(new GetInvestigationRequest
{
    DetectorId = "some example string",
    InvestigationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetInvestigationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInvestigationRequest](src/AmazonGuardduty/Requests/InvestigationApi/GetInvestigationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInvestigationResponse](src/AmazonGuardduty/Models/GetInvestigationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetInvestigationError](src/AmazonGuardduty/Errors/GetInvestigationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetInvestigationResponse, GetInvestigationError&gt;&gt; GetInvestigationAsResult(GetInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInvestigationsResponse&gt; ListInvestigations(ListInvestigationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API is currently available as a preview. This feature is available in the following Amazon Web Services Regions: US East (N. Virginia), US East (Ohio), US West (Oregon), Canada (Central), Europe (Frankfurt), Europe (Ireland), Europe (London), Europe (Paris), Europe (Stockholm), and Asia Pacific (Tokyo). Returns a list of investigations associated with the specified GuardDuty detector. An administrator account sees all investigations across the organization. Member accounts see only the investigations that belong to them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InvestigationApi.ListInvestigations(new ListInvestigationsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type ListInvestigationsResponse
}
catch (ApiException<ListInvestigationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InvestigationApi.ListInvestigationsAsResult(new ListInvestigationsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListInvestigationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInvestigationsRequest](src/AmazonGuardduty/Requests/InvestigationApi/ListInvestigationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInvestigationsResponse](src/AmazonGuardduty/Models/ListInvestigationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListInvestigationsError](src/AmazonGuardduty/Errors/ListInvestigationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListInvestigationsResponse, ListInvestigationsError&gt;&gt; ListInvestigationsAsResult(ListInvestigationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InvitationApi

> Source: [InvitationApi](src/AmazonGuardduty/Api/InvitationApi.cs)

<details>
<summary><code>Task&lt;DeclineInvitationsResponse&gt; DeclineInvitations(DeclineInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Declines invitations sent to the current member account by Amazon Web Services accounts specified by their account IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InvitationApi.DeclineInvitations(new DeclineInvitationsRequest());
    // TODO: Handle 'response' of type DeclineInvitationsResponse
}
catch (ApiException<DeclineInvitationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InvitationApi.DeclineInvitationsAsResult(new DeclineInvitationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeclineInvitationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeclineInvitationsRequest](src/AmazonGuardduty/Requests/InvitationApi/DeclineInvitationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeclineInvitationsResponse](src/AmazonGuardduty/Models/DeclineInvitationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeclineInvitationsError](src/AmazonGuardduty/Errors/DeclineInvitationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeclineInvitationsResponse, DeclineInvitationsError&gt;&gt; DeclineInvitationsAsResult(DeclineInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteInvitationsResponse&gt; DeleteInvitations(DeleteInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes invitations sent to the current member account by Amazon Web Services accounts specified by their account IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InvitationApi.DeleteInvitations(new DeleteInvitationsRequest());
    // TODO: Handle 'response' of type DeleteInvitationsResponse
}
catch (ApiException<DeleteInvitationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InvitationApi.DeleteInvitationsAsResult(new DeleteInvitationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteInvitationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInvitationsRequest](src/AmazonGuardduty/Requests/InvitationApi/DeleteInvitationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteInvitationsResponse](src/AmazonGuardduty/Models/DeleteInvitationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteInvitationsError](src/AmazonGuardduty/Errors/DeleteInvitationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteInvitationsResponse, DeleteInvitationsError&gt;&gt; DeleteInvitationsAsResult(DeleteInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetInvitationsCountResponse&gt; GetInvitationsCount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the count of all GuardDuty membership invitations that were sent to the current member account except the currently accepted invitation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InvitationApi.GetInvitationsCount();
    // TODO: Handle 'response' of type GetInvitationsCountResponse
}
catch (ApiException<GetInvitationsCountError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InvitationApi.GetInvitationsCountAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetInvitationsCountResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInvitationsCountResponse](src/AmazonGuardduty/Models/GetInvitationsCountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetInvitationsCountError](src/AmazonGuardduty/Errors/GetInvitationsCountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetInvitationsCountResponse, GetInvitationsCountError&gt;&gt; GetInvitationsCountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInvitationsResponse&gt; ListInvitations(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all GuardDuty membership invitations that were sent to the current Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InvitationApi.ListInvitations(new ListInvitationsRequest());
    // TODO: Handle 'response' of type ListInvitationsResponse
}
catch (ApiException<ListInvitationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InvitationApi.ListInvitationsAsResult(new ListInvitationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListInvitationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInvitationsRequest](src/AmazonGuardduty/Requests/InvitationApi/ListInvitationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInvitationsResponse](src/AmazonGuardduty/Models/ListInvitationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListInvitationsError](src/AmazonGuardduty/Errors/ListInvitationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListInvitationsResponse, ListInvitationsError&gt;&gt; ListInvitationsAsResult(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ipset

> Source: [Ipset](src/AmazonGuardduty/Api/Ipset.cs)

<details>
<summary><code>Task&lt;CreateIpSetResponse&gt; CreateIpSet2(CreateIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new IPSet, which is called a trusted IP list in the console user interface. An IPSet is a list of IP addresses that are trusted for secure communication with Amazon Web Services infrastructure and applications. GuardDuty doesn't generate findings for IP addresses that are included in IPSets. Only users from the administrator account can use this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ipset.CreateIpSet2(new CreateIpSet2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type CreateIpSetResponse
}
catch (ApiException<CreateIpSet2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Ipset.CreateIpSet2AsResult(new CreateIpSet2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateIpSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIpSet2Request](src/AmazonGuardduty/Requests/Ipset/CreateIpSet2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIpSetResponse](src/AmazonGuardduty/Models/CreateIpSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateIpSet2Error](src/AmazonGuardduty/Errors/CreateIpSet2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateIpSetResponse, CreateIpSet2Error&gt;&gt; CreateIpSet2AsResult(CreateIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteIpSet2(DeleteIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the IPSet specified by the ipSetId. IPSets are called trusted IP lists in the console user interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ipset.DeleteIpSet2(new DeleteIpSet2Request
    {
        DetectorId = "some example string",
        IpSetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteIpSet2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Ipset.DeleteIpSet2AsResult(new DeleteIpSet2Request
{
    DetectorId = "some example string",
    IpSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIpSet2Request](src/AmazonGuardduty/Requests/Ipset/DeleteIpSet2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteIpSet2Error](src/AmazonGuardduty/Errors/DeleteIpSet2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteIpSet2Error&gt;&gt; DeleteIpSet2AsResult(DeleteIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIpSetResponse&gt; GetIpSet2(GetIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the IPSet specified by the ipSetId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ipset.GetIpSet2(new GetIpSet2Request
    {
        DetectorId = "some example string",
        IpSetId = "some example string",
    });
    // TODO: Handle 'response' of type GetIpSetResponse
}
catch (ApiException<GetIpSet2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Ipset.GetIpSet2AsResult(new GetIpSet2Request
{
    DetectorId = "some example string",
    IpSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetIpSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIpSet2Request](src/AmazonGuardduty/Requests/Ipset/GetIpSet2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIpSetResponse](src/AmazonGuardduty/Models/GetIpSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetIpSet2Error](src/AmazonGuardduty/Errors/GetIpSet2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetIpSetResponse, GetIpSet2Error&gt;&gt; GetIpSet2AsResult(GetIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIpSetsResponse&gt; ListIpSets2(ListIpSets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the IPSets of the GuardDuty service specified by the detector ID. If you use this operation from a member account, the IPSets returned are the IPSets from the associated administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ipset.ListIpSets2(new ListIpSets2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type ListIpSetsResponse
}
catch (ApiException<ListIpSets2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Ipset.ListIpSets2AsResult(new ListIpSets2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListIpSetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIpSets2Request](src/AmazonGuardduty/Requests/Ipset/ListIpSets2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIpSetsResponse](src/AmazonGuardduty/Models/ListIpSetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListIpSets2Error](src/AmazonGuardduty/Errors/ListIpSets2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListIpSetsResponse, ListIpSets2Error&gt;&gt; ListIpSets2AsResult(ListIpSets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateIpSet2(UpdateIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the IPSet specified by the IPSet ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ipset.UpdateIpSet2(new UpdateIpSet2Request
    {
        DetectorId = "some example string",
        IpSetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateIpSet2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Ipset.UpdateIpSet2AsResult(new UpdateIpSet2Request
{
    DetectorId = "some example string",
    IpSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIpSet2Request](src/AmazonGuardduty/Requests/Ipset/UpdateIpSet2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateIpSet2Error](src/AmazonGuardduty/Errors/UpdateIpSet2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateIpSet2Error&gt;&gt; UpdateIpSet2AsResult(UpdateIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MalwareProtectionPlan

> Source: [MalwareProtectionPlan](src/AmazonGuardduty/Api/MalwareProtectionPlan.cs)

<details>
<summary><code>Task&lt;CreateMalwareProtectionPlanResponse&gt; CreateMalwareProtectionPlan(CreateMalwareProtectionPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Malware Protection plan for the protected resource. When you create a Malware Protection plan, the Amazon Web Services service terms for GuardDuty Malware Protection apply. For more information, see Amazon Web Services service terms for GuardDuty Malware Protection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MalwareProtectionPlan.CreateMalwareProtectionPlan(
        new CreateMalwareProtectionPlanRequest());
    // TODO: Handle 'response' of type CreateMalwareProtectionPlanResponse
}
catch (ApiException<CreateMalwareProtectionPlanError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MalwareProtectionPlan.CreateMalwareProtectionPlanAsResult(
    new CreateMalwareProtectionPlanRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMalwareProtectionPlanResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMalwareProtectionPlanRequest](src/AmazonGuardduty/Requests/MalwareProtectionPlan/CreateMalwareProtectionPlanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMalwareProtectionPlanResponse](src/AmazonGuardduty/Models/CreateMalwareProtectionPlanResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateMalwareProtectionPlanError](src/AmazonGuardduty/Errors/CreateMalwareProtectionPlanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMalwareProtectionPlanResponse, CreateMalwareProtectionPlanError&gt;&gt; CreateMalwareProtectionPlanAsResult(CreateMalwareProtectionPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteMalwareProtectionPlan(DeleteMalwareProtectionPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the Malware Protection plan ID associated with the Malware Protection plan resource. Use this API only when you no longer want to protect the resource associated with this Malware Protection plan ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MalwareProtectionPlan.DeleteMalwareProtectionPlan(new DeleteMalwareProtectionPlanRequest
    {
        MalwareProtectionPlanId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteMalwareProtectionPlanError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MalwareProtectionPlan.DeleteMalwareProtectionPlanAsResult(
    new DeleteMalwareProtectionPlanRequest { MalwareProtectionPlanId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMalwareProtectionPlanRequest](src/AmazonGuardduty/Requests/MalwareProtectionPlan/DeleteMalwareProtectionPlanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteMalwareProtectionPlanError](src/AmazonGuardduty/Errors/DeleteMalwareProtectionPlanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteMalwareProtectionPlanError&gt;&gt; DeleteMalwareProtectionPlanAsResult(DeleteMalwareProtectionPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMalwareProtectionPlanResponse&gt; GetMalwareProtectionPlan(GetMalwareProtectionPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the Malware Protection plan details associated with a Malware Protection plan ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MalwareProtectionPlan.GetMalwareProtectionPlan(new GetMalwareProtectionPlanRequest
    {
        MalwareProtectionPlanId = "some example string",
    });
    // TODO: Handle 'response' of type GetMalwareProtectionPlanResponse
}
catch (ApiException<GetMalwareProtectionPlanError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MalwareProtectionPlan.GetMalwareProtectionPlanAsResult(new GetMalwareProtectionPlanRequest
{
    MalwareProtectionPlanId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMalwareProtectionPlanResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMalwareProtectionPlanRequest](src/AmazonGuardduty/Requests/MalwareProtectionPlan/GetMalwareProtectionPlanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMalwareProtectionPlanResponse](src/AmazonGuardduty/Models/GetMalwareProtectionPlanResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMalwareProtectionPlanError](src/AmazonGuardduty/Errors/GetMalwareProtectionPlanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMalwareProtectionPlanResponse, GetMalwareProtectionPlanError&gt;&gt; GetMalwareProtectionPlanAsResult(GetMalwareProtectionPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMalwareProtectionPlansResponse&gt; ListMalwareProtectionPlans(ListMalwareProtectionPlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Malware Protection plan IDs associated with the protected resources in your Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MalwareProtectionPlan.ListMalwareProtectionPlans(
        new ListMalwareProtectionPlansRequest());
    // TODO: Handle 'response' of type ListMalwareProtectionPlansResponse
}
catch (ApiException<ListMalwareProtectionPlansError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MalwareProtectionPlan.ListMalwareProtectionPlansAsResult(
    new ListMalwareProtectionPlansRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMalwareProtectionPlansResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMalwareProtectionPlansRequest](src/AmazonGuardduty/Requests/MalwareProtectionPlan/ListMalwareProtectionPlansRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMalwareProtectionPlansResponse](src/AmazonGuardduty/Models/ListMalwareProtectionPlansResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListMalwareProtectionPlansError](src/AmazonGuardduty/Errors/ListMalwareProtectionPlansError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMalwareProtectionPlansResponse, ListMalwareProtectionPlansError&gt;&gt; ListMalwareProtectionPlansAsResult(ListMalwareProtectionPlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateMalwareProtectionPlan(UpdateMalwareProtectionPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Malware Protection plan resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MalwareProtectionPlan.UpdateMalwareProtectionPlan(new UpdateMalwareProtectionPlanRequest
    {
        MalwareProtectionPlanId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateMalwareProtectionPlanError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MalwareProtectionPlan.UpdateMalwareProtectionPlanAsResult(
    new UpdateMalwareProtectionPlanRequest { MalwareProtectionPlanId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMalwareProtectionPlanRequest](src/AmazonGuardduty/Requests/MalwareProtectionPlan/UpdateMalwareProtectionPlanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateMalwareProtectionPlanError](src/AmazonGuardduty/Errors/UpdateMalwareProtectionPlanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateMalwareProtectionPlanError&gt;&gt; UpdateMalwareProtectionPlanAsResult(UpdateMalwareProtectionPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MalwareScanApi

> Source: [MalwareScanApi](src/AmazonGuardduty/Api/MalwareScanApi.cs)

<details>
<summary><code>Task&lt;DescribeMalwareScansResponse&gt; DescribeMalwareScans2(DescribeMalwareScans2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of malware scans. Each member account can view the malware scans for their own accounts. An administrator can view the malware scans for all the member accounts. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MalwareScanApi.DescribeMalwareScans2(new DescribeMalwareScans2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeMalwareScansResponse
}
catch (ApiException<DescribeMalwareScans2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MalwareScanApi.DescribeMalwareScans2AsResult(new DescribeMalwareScans2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeMalwareScansResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMalwareScans2Request](src/AmazonGuardduty/Requests/MalwareScanApi/DescribeMalwareScans2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeMalwareScansResponse](src/AmazonGuardduty/Models/DescribeMalwareScansResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DescribeMalwareScans2Error](src/AmazonGuardduty/Errors/DescribeMalwareScans2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeMalwareScansResponse, DescribeMalwareScans2Error&gt;&gt; DescribeMalwareScans2AsResult(DescribeMalwareScans2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMalwareScanResponse&gt; GetMalwareScan(GetMalwareScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the detailed information for a specific malware scan. Each member account can view the malware scan details for their own account. An administrator can view malware scan details for all accounts in the organization. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MalwareScanApi.GetMalwareScan(new GetMalwareScanRequest
    {
        ScanId = "some example string",
    });
    // TODO: Handle 'response' of type GetMalwareScanResponse
}
catch (ApiException<GetMalwareScanError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MalwareScanApi.GetMalwareScanAsResult(new GetMalwareScanRequest
{
    ScanId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMalwareScanResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMalwareScanRequest](src/AmazonGuardduty/Requests/MalwareScanApi/GetMalwareScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMalwareScanResponse](src/AmazonGuardduty/Models/GetMalwareScanResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMalwareScanError](src/AmazonGuardduty/Errors/GetMalwareScanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMalwareScanResponse, GetMalwareScanError&gt;&gt; GetMalwareScanAsResult(GetMalwareScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMalwareScansResponse&gt; ListMalwareScans(ListMalwareScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of malware scans. Each member account can view the malware scans for their own accounts. An administrator can view the malware scans for all of its members' accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MalwareScanApi.ListMalwareScans(new ListMalwareScansRequest());
    // TODO: Handle 'response' of type ListMalwareScansResponse
}
catch (ApiException<ListMalwareScansError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MalwareScanApi.ListMalwareScansAsResult(new ListMalwareScansRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMalwareScansResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMalwareScansRequest](src/AmazonGuardduty/Requests/MalwareScanApi/ListMalwareScansRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMalwareScansResponse](src/AmazonGuardduty/Models/ListMalwareScansResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListMalwareScansError](src/AmazonGuardduty/Errors/ListMalwareScansError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMalwareScansResponse, ListMalwareScansError&gt;&gt; ListMalwareScansAsResult(ListMalwareScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartMalwareScanResponse&gt; StartMalwareScan(StartMalwareScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates the malware scan. Invoking this API will automatically create the Service-linked role in the corresponding account if the resourceArn belongs to an EC2 instance. When the malware scan starts, you can use the associated scan ID to track the status of the scan. For more information, see ListMalwareScans and GetMalwareScan. When you use this API, the Amazon Web Services service terms for GuardDuty Malware Protection apply. For more information, see Amazon Web Services service terms for GuardDuty Malware Protection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MalwareScanApi.StartMalwareScan(new StartMalwareScanRequest());
    // TODO: Handle 'response' of type StartMalwareScanResponse
}
catch (ApiException<StartMalwareScanError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MalwareScanApi.StartMalwareScanAsResult(new StartMalwareScanRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartMalwareScanResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMalwareScanRequest](src/AmazonGuardduty/Requests/MalwareScanApi/StartMalwareScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartMalwareScanResponse](src/AmazonGuardduty/Models/StartMalwareScanResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[StartMalwareScanError](src/AmazonGuardduty/Errors/StartMalwareScanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartMalwareScanResponse, StartMalwareScanError&gt;&gt; StartMalwareScanAsResult(StartMalwareScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MasterApi

> Source: [MasterApi](src/AmazonGuardduty/Api/MasterApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AcceptInvitation2(AcceptInvitation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts the invitation to be monitored by a GuardDuty administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MasterApi.AcceptInvitation2(new AcceptInvitation2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AcceptInvitation2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MasterApi.AcceptInvitation2AsResult(new AcceptInvitation2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptInvitation2Request](src/AmazonGuardduty/Requests/MasterApi/AcceptInvitation2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[AcceptInvitation2Error](src/AmazonGuardduty/Errors/AcceptInvitation2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AcceptInvitation2Error&gt;&gt; AcceptInvitation2AsResult(AcceptInvitation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateFromMasterAccount2(DisassociateFromMasterAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates the current GuardDuty member account from its administrator account. When you disassociate an invited member from a GuardDuty delegated administrator, the member account details obtained from the CreateMembers API, including the associated email addresses, are retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associated with a member account, the delegated administrator must invoke the DeleteMembers API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MasterApi.DisassociateFromMasterAccount2(new DisassociateFromMasterAccount2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateFromMasterAccount2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MasterApi.DisassociateFromMasterAccount2AsResult(new DisassociateFromMasterAccount2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateFromMasterAccount2Request](src/AmazonGuardduty/Requests/MasterApi/DisassociateFromMasterAccount2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DisassociateFromMasterAccount2Error](src/AmazonGuardduty/Errors/DisassociateFromMasterAccount2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateFromMasterAccount2Error&gt;&gt; DisassociateFromMasterAccount2AsResult(DisassociateFromMasterAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMasterAccountResponse&gt; GetMasterAccount2(GetMasterAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the details for the GuardDuty administrator account associated with the current GuardDuty member account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MasterApi.GetMasterAccount2(new GetMasterAccount2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetMasterAccountResponse
}
catch (ApiException<GetMasterAccount2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MasterApi.GetMasterAccount2AsResult(new GetMasterAccount2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMasterAccountResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMasterAccount2Request](src/AmazonGuardduty/Requests/MasterApi/GetMasterAccount2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMasterAccountResponse](src/AmazonGuardduty/Models/GetMasterAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMasterAccount2Error](src/AmazonGuardduty/Errors/GetMasterAccount2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMasterAccountResponse, GetMasterAccount2Error&gt;&gt; GetMasterAccount2AsResult(GetMasterAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MemberApi

> Source: [MemberApi](src/AmazonGuardduty/Api/MemberApi.cs)

<details>
<summary><code>Task&lt;CreateMembersResponse&gt; CreateMembers2(CreateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates member accounts of the current Amazon Web Services account by specifying a list of Amazon Web Services account IDs. This step is a prerequisite for managing the associated member accounts either by invitation or through an organization. As a delegated administrator, using CreateMembers will enable GuardDuty in the added member accounts, with the exception of the organization delegated administrator account. A delegated administrator must enable GuardDuty prior to being added as a member. When you use CreateMembers as an Organizations delegated administrator, GuardDuty applies your organization's auto-enable settings to the member accounts in this request, irrespective of the accounts being new or existing members. For more information about the existing auto-enable settings for your organization, see DescribeOrganizationConfiguration. If you disassociate a member account that was added by invitation, the member account details obtained from this API, including the associated email addresses, will be retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associa

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.CreateMembers2(new CreateMembers2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type CreateMembersResponse
}
catch (ApiException<CreateMembers2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.CreateMembers2AsResult(new CreateMembers2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMembers2Request](src/AmazonGuardduty/Requests/MemberApi/CreateMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMembersResponse](src/AmazonGuardduty/Models/CreateMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateMembers2Error](src/AmazonGuardduty/Errors/CreateMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMembersResponse, CreateMembers2Error&gt;&gt; CreateMembers2AsResult(CreateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteMembersResponse&gt; DeleteMembers2(DeleteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes GuardDuty member accounts (to the current GuardDuty administrator account) specified by the account IDs. With autoEnableOrganizationMembers configuration for your organization set to ALL, you'll receive an error if you attempt to disable GuardDuty for a member account in your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.DeleteMembers2(new DeleteMembers2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteMembersResponse
}
catch (ApiException<DeleteMembers2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.DeleteMembers2AsResult(new DeleteMembers2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMembers2Request](src/AmazonGuardduty/Requests/MemberApi/DeleteMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteMembersResponse](src/AmazonGuardduty/Models/DeleteMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteMembers2Error](src/AmazonGuardduty/Errors/DeleteMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteMembersResponse, DeleteMembers2Error&gt;&gt; DeleteMembers2AsResult(DeleteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateMembersResponse&gt; DisassociateMembers2(DisassociateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates GuardDuty member accounts (from the current administrator account) specified by the account IDs. When you disassociate an invited member from a GuardDuty delegated administrator, the member account details obtained from the CreateMembers API, including the associated email addresses, are retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associated with a member account, the delegated administrator must invoke the DeleteMembers API. With autoEnableOrganizationMembers configuration for your organization set to ALL, you'll receive an error if you attempt to disassociate a member account before removing them from your organization. If you disassociate a member account that was added by invitation, the member account details obtained from this API, including the associated email addresses, will be retained. This is done so that the delegated administrator can invoke the InviteMembers API without the need to invoke the CreateMembers API again. To remove the details associated with a member account, the delegated administrator must invoke the DeleteMembers

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.DisassociateMembers2(new DisassociateMembers2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type DisassociateMembersResponse
}
catch (ApiException<DisassociateMembers2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.DisassociateMembers2AsResult(new DisassociateMembers2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisassociateMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateMembers2Request](src/AmazonGuardduty/Requests/MemberApi/DisassociateMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateMembersResponse](src/AmazonGuardduty/Models/DisassociateMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DisassociateMembers2Error](src/AmazonGuardduty/Errors/DisassociateMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisassociateMembersResponse, DisassociateMembers2Error&gt;&gt; DisassociateMembers2AsResult(DisassociateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMemberDetectorsResponse&gt; GetMemberDetectors2(GetMemberDetectors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes which data sources are enabled for the member account's detector. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.GetMemberDetectors2(new GetMemberDetectors2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetMemberDetectorsResponse
}
catch (ApiException<GetMemberDetectors2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.GetMemberDetectors2AsResult(new GetMemberDetectors2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMemberDetectorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMemberDetectors2Request](src/AmazonGuardduty/Requests/MemberApi/GetMemberDetectors2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMemberDetectorsResponse](src/AmazonGuardduty/Models/GetMemberDetectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMemberDetectors2Error](src/AmazonGuardduty/Errors/GetMemberDetectors2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMemberDetectorsResponse, GetMemberDetectors2Error&gt;&gt; GetMemberDetectors2AsResult(GetMemberDetectors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMembersResponse&gt; GetMembers2(GetMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves GuardDuty member accounts (of the current GuardDuty administrator account) specified by the account IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.GetMembers2(new GetMembers2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type GetMembersResponse
}
catch (ApiException<GetMembers2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.GetMembers2AsResult(new GetMembers2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMembers2Request](src/AmazonGuardduty/Requests/MemberApi/GetMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMembersResponse](src/AmazonGuardduty/Models/GetMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMembers2Error](src/AmazonGuardduty/Errors/GetMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMembersResponse, GetMembers2Error&gt;&gt; GetMembers2AsResult(GetMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InviteMembersResponse&gt; InviteMembers2(InviteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invites Amazon Web Services accounts to become members of an organization administered by the Amazon Web Services account that invokes this API. If you are using Amazon Web Services Organizations to manage your GuardDuty environment, this step is not needed. For more information, see Managing accounts with organizations. To invite Amazon Web Services accounts, the first step is to ensure that GuardDuty has been enabled in the potential member accounts. You can now invoke this API to add accounts by invitation. The invited accounts can either accept or decline the invitation from their GuardDuty accounts. Each invited Amazon Web Services account can choose to accept the invitation from only one Amazon Web Services account. For more information, see Managing GuardDuty accounts by invitation. After the invite has been accepted and you choose to disassociate a member account (by using DisassociateMembers) from your account, the details of the member account obtained by invoking CreateMembers, including the associated email addresses, will be retained. This is done so that you can invoke InviteMembers without the need to invoke CreateMembers again. To remove the details associated with

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.InviteMembers2(new InviteMembers2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type InviteMembersResponse
}
catch (ApiException<InviteMembers2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.InviteMembers2AsResult(new InviteMembers2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InviteMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InviteMembers2Request](src/AmazonGuardduty/Requests/MemberApi/InviteMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InviteMembersResponse](src/AmazonGuardduty/Models/InviteMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[InviteMembers2Error](src/AmazonGuardduty/Errors/InviteMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InviteMembersResponse, InviteMembers2Error&gt;&gt; InviteMembers2AsResult(InviteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMembersResponse&gt; ListMembers2(ListMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists details about all member accounts for the current GuardDuty administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.ListMembers2(new ListMembers2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type ListMembersResponse
}
catch (ApiException<ListMembers2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.ListMembers2AsResult(new ListMembers2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMembers2Request](src/AmazonGuardduty/Requests/MemberApi/ListMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMembersResponse](src/AmazonGuardduty/Models/ListMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListMembers2Error](src/AmazonGuardduty/Errors/ListMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMembersResponse, ListMembers2Error&gt;&gt; ListMembers2AsResult(ListMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartMonitoringMembersResponse&gt; StartMonitoringMembers2(StartMonitoringMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Turns on GuardDuty monitoring of the specified member accounts. Use this operation to restart monitoring of accounts that you stopped monitoring with the StopMonitoringMembers operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.StartMonitoringMembers2(new StartMonitoringMembers2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type StartMonitoringMembersResponse
}
catch (ApiException<StartMonitoringMembers2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.StartMonitoringMembers2AsResult(new StartMonitoringMembers2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartMonitoringMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMonitoringMembers2Request](src/AmazonGuardduty/Requests/MemberApi/StartMonitoringMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartMonitoringMembersResponse](src/AmazonGuardduty/Models/StartMonitoringMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[StartMonitoringMembers2Error](src/AmazonGuardduty/Errors/StartMonitoringMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartMonitoringMembersResponse, StartMonitoringMembers2Error&gt;&gt; StartMonitoringMembers2AsResult(StartMonitoringMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopMonitoringMembersResponse&gt; StopMonitoringMembers2(StopMonitoringMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops GuardDuty monitoring for the specified member accounts. Use the StartMonitoringMembers operation to restart monitoring for those accounts. With autoEnableOrganizationMembers configuration for your organization set to ALL, you'll receive an error if you attempt to stop monitoring the member accounts in your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.StopMonitoringMembers2(new StopMonitoringMembers2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type StopMonitoringMembersResponse
}
catch (ApiException<StopMonitoringMembers2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.StopMonitoringMembers2AsResult(new StopMonitoringMembers2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopMonitoringMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopMonitoringMembers2Request](src/AmazonGuardduty/Requests/MemberApi/StopMonitoringMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopMonitoringMembersResponse](src/AmazonGuardduty/Models/StopMonitoringMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[StopMonitoringMembers2Error](src/AmazonGuardduty/Errors/StopMonitoringMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopMonitoringMembersResponse, StopMonitoringMembers2Error&gt;&gt; StopMonitoringMembers2AsResult(StopMonitoringMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMemberDetectorsResponse&gt; UpdateMemberDetectors2(UpdateMemberDetectors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Contains information on member accounts to be updated. Specifying both EKS Runtime Monitoring (EKS_RUNTIME_MONITORING) and Runtime Monitoring (RUNTIME_MONITORING) will cause an error. You can add only one of these two features because Runtime Monitoring already includes the threat detection for Amazon EKS resources. For more information, see Runtime Monitoring. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.UpdateMemberDetectors2(new UpdateMemberDetectors2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateMemberDetectorsResponse
}
catch (ApiException<UpdateMemberDetectors2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberApi.UpdateMemberDetectors2AsResult(new UpdateMemberDetectors2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateMemberDetectorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMemberDetectors2Request](src/AmazonGuardduty/Requests/MemberApi/UpdateMemberDetectors2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMemberDetectorsResponse](src/AmazonGuardduty/Models/UpdateMemberDetectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateMemberDetectors2Error](src/AmazonGuardduty/Errors/UpdateMemberDetectors2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateMemberDetectorsResponse, UpdateMemberDetectors2Error&gt;&gt; UpdateMemberDetectors2AsResult(UpdateMemberDetectors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonGuardduty/Api/Operations.cs)

<details>
<summary><code>Task&lt;GetCoverageStatisticsResponse&gt; GetCoverageStatistics2(GetCoverageStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves aggregated statistics for your account. If you are a GuardDuty administrator, you can retrieve the statistics for all the resources associated with the active member accounts in your organization who have enabled Runtime Monitoring and have the GuardDuty security agent running on their resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetCoverageStatistics2(new GetCoverageStatistics2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetCoverageStatisticsResponse
}
catch (ApiException<GetCoverageStatistics2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCoverageStatistics2AsResult(new GetCoverageStatistics2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCoverageStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoverageStatistics2Request](src/AmazonGuardduty/Requests/Operations/GetCoverageStatistics2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoverageStatisticsResponse](src/AmazonGuardduty/Models/GetCoverageStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetCoverageStatistics2Error](src/AmazonGuardduty/Errors/GetCoverageStatistics2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCoverageStatisticsResponse, GetCoverageStatistics2Error&gt;&gt; GetCoverageStatistics2AsResult(GetCoverageStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMalwareScanSettingsResponse&gt; GetMalwareScanSettings2(GetMalwareScanSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of the malware scan settings. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetMalwareScanSettings2(new GetMalwareScanSettings2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetMalwareScanSettingsResponse
}
catch (ApiException<GetMalwareScanSettings2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetMalwareScanSettings2AsResult(new GetMalwareScanSettings2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMalwareScanSettingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMalwareScanSettings2Request](src/AmazonGuardduty/Requests/Operations/GetMalwareScanSettings2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMalwareScanSettingsResponse](src/AmazonGuardduty/Models/GetMalwareScanSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetMalwareScanSettings2Error](src/AmazonGuardduty/Errors/GetMalwareScanSettings2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMalwareScanSettingsResponse, GetMalwareScanSettings2Error&gt;&gt; GetMalwareScanSettings2AsResult(GetMalwareScanSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOrganizationStatisticsResponse&gt; GetOrganizationStatistics(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves how many active member accounts have each feature enabled within GuardDuty. Only a delegated GuardDuty administrator of an organization can run this API. When you create a new organization, it might take up to 24 hours to generate the statistics for the entire organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetOrganizationStatistics();
    // TODO: Handle 'response' of type GetOrganizationStatisticsResponse
}
catch (ApiException<GetOrganizationStatisticsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetOrganizationStatisticsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetOrganizationStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOrganizationStatisticsResponse](src/AmazonGuardduty/Models/GetOrganizationStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetOrganizationStatisticsError](src/AmazonGuardduty/Errors/GetOrganizationStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetOrganizationStatisticsResponse, GetOrganizationStatisticsError&gt;&gt; GetOrganizationStatisticsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRemainingFreeTrialDaysResponse&gt; GetRemainingFreeTrialDays2(GetRemainingFreeTrialDays2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the number of days left for each data source used in the free trial period.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRemainingFreeTrialDays2(new GetRemainingFreeTrialDays2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetRemainingFreeTrialDaysResponse
}
catch (ApiException<GetRemainingFreeTrialDays2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetRemainingFreeTrialDays2AsResult(new GetRemainingFreeTrialDays2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRemainingFreeTrialDaysResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRemainingFreeTrialDays2Request](src/AmazonGuardduty/Requests/Operations/GetRemainingFreeTrialDays2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRemainingFreeTrialDaysResponse](src/AmazonGuardduty/Models/GetRemainingFreeTrialDaysResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetRemainingFreeTrialDays2Error](src/AmazonGuardduty/Errors/GetRemainingFreeTrialDays2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRemainingFreeTrialDaysResponse, GetRemainingFreeTrialDays2Error&gt;&gt; GetRemainingFreeTrialDays2AsResult(GetRemainingFreeTrialDays2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetUsageStatisticsResponse&gt; GetUsageStatistics2(GetUsageStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon GuardDuty usage statistics over the last 30 days for the specified detector ID. For newly enabled detectors or data sources, the cost returned will include only the usage so far under 30 days. This may differ from the cost metrics in the console, which project usage over 30 days to provide a monthly cost estimate. For more information, see Understanding How Usage Costs are Calculated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetUsageStatistics2(new GetUsageStatistics2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetUsageStatisticsResponse
}
catch (ApiException<GetUsageStatistics2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetUsageStatistics2AsResult(new GetUsageStatistics2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetUsageStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUsageStatistics2Request](src/AmazonGuardduty/Requests/Operations/GetUsageStatistics2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetUsageStatisticsResponse](src/AmazonGuardduty/Models/GetUsageStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetUsageStatistics2Error](src/AmazonGuardduty/Errors/GetUsageStatistics2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetUsageStatisticsResponse, GetUsageStatistics2Error&gt;&gt; GetUsageStatistics2AsResult(GetUsageStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoverageResponse&gt; ListCoverage2(ListCoverage2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists coverage details for your GuardDuty account. If you're a GuardDuty administrator, you can retrieve all resources associated with the active member accounts in your organization. Make sure the accounts have Runtime Monitoring enabled and GuardDuty agent running on their resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListCoverage2(new ListCoverage2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type ListCoverageResponse
}
catch (ApiException<ListCoverage2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListCoverage2AsResult(new ListCoverage2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCoverageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCoverage2Request](src/AmazonGuardduty/Requests/Operations/ListCoverage2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoverageResponse](src/AmazonGuardduty/Models/ListCoverageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListCoverage2Error](src/AmazonGuardduty/Errors/ListCoverage2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCoverageResponse, ListCoverage2Error&gt;&gt; ListCoverage2AsResult(ListCoverage2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SendObjectMalwareScan(SendObjectMalwareScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates a malware scan for a specific S3 object. This API allows you to perform on-demand malware scanning of individual objects in S3 buckets that have Malware Protection for S3 enabled. When you use this API, the Amazon Web Services service terms for GuardDuty Malware Protection apply. For more information, see Amazon Web Services service terms for GuardDuty Malware Protection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SendObjectMalwareScan(new SendObjectMalwareScanRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SendObjectMalwareScanError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SendObjectMalwareScanAsResult(new SendObjectMalwareScanRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendObjectMalwareScanRequest](src/AmazonGuardduty/Requests/Operations/SendObjectMalwareScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[SendObjectMalwareScanError](src/AmazonGuardduty/Errors/SendObjectMalwareScanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, SendObjectMalwareScanError&gt;&gt; SendObjectMalwareScanAsResult(SendObjectMalwareScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateMalwareScanSettings2(UpdateMalwareScanSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the malware scan settings. There might be regional differences because some data sources might not be available in all the Amazon Web Services Regions where GuardDuty is presently supported. For more information, see Regions and endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateMalwareScanSettings2(new UpdateMalwareScanSettings2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateMalwareScanSettings2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateMalwareScanSettings2AsResult(new UpdateMalwareScanSettings2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMalwareScanSettings2Request](src/AmazonGuardduty/Requests/Operations/UpdateMalwareScanSettings2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateMalwareScanSettings2Error](src/AmazonGuardduty/Errors/UpdateMalwareScanSettings2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateMalwareScanSettings2Error&gt;&gt; UpdateMalwareScanSettings2AsResult(UpdateMalwareScanSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Publishingdestination

> Source: [Publishingdestination](src/AmazonGuardduty/Api/Publishingdestination.cs)

<details>
<summary><code>Task&lt;CreatePublishingDestinationResponse&gt; CreatePublishingDestination2(CreatePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a publishing destination where you can export your GuardDuty findings. Before you start exporting the findings, the destination resource must exist.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Publishingdestination.CreatePublishingDestination2(
        new CreatePublishingDestination2Request { DetectorId = "some example string" });
    // TODO: Handle 'response' of type CreatePublishingDestinationResponse
}
catch (ApiException<CreatePublishingDestination2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Publishingdestination.CreatePublishingDestination2AsResult(
    new CreatePublishingDestination2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreatePublishingDestinationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePublishingDestination2Request](src/AmazonGuardduty/Requests/Publishingdestination/CreatePublishingDestination2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePublishingDestinationResponse](src/AmazonGuardduty/Models/CreatePublishingDestinationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreatePublishingDestination2Error](src/AmazonGuardduty/Errors/CreatePublishingDestination2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreatePublishingDestinationResponse, CreatePublishingDestination2Error&gt;&gt; CreatePublishingDestination2AsResult(CreatePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePublishingDestination2(DeletePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the publishing definition with the specified destinationId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Publishingdestination.DeletePublishingDestination2(
        new DeletePublishingDestination2Request
        {
            DetectorId = "some example string",
            DestinationId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePublishingDestination2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Publishingdestination.DeletePublishingDestination2AsResult(
    new DeletePublishingDestination2Request
    {
        DetectorId = "some example string",
        DestinationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePublishingDestination2Request](src/AmazonGuardduty/Requests/Publishingdestination/DeletePublishingDestination2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeletePublishingDestination2Error](src/AmazonGuardduty/Errors/DeletePublishingDestination2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeletePublishingDestination2Error&gt;&gt; DeletePublishingDestination2AsResult(DeletePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribePublishingDestinationResponse&gt; DescribePublishingDestination2(DescribePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the publishing destination specified by the provided destinationId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Publishingdestination.DescribePublishingDestination2(
        new DescribePublishingDestination2Request
        {
            DetectorId = "some example string",
            DestinationId = "some example string",
        });
    // TODO: Handle 'response' of type DescribePublishingDestinationResponse
}
catch (ApiException<DescribePublishingDestination2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Publishingdestination.DescribePublishingDestination2AsResult(
    new DescribePublishingDestination2Request
    {
        DetectorId = "some example string",
        DestinationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribePublishingDestinationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePublishingDestination2Request](src/AmazonGuardduty/Requests/Publishingdestination/DescribePublishingDestination2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribePublishingDestinationResponse](src/AmazonGuardduty/Models/DescribePublishingDestinationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DescribePublishingDestination2Error](src/AmazonGuardduty/Errors/DescribePublishingDestination2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribePublishingDestinationResponse, DescribePublishingDestination2Error&gt;&gt; DescribePublishingDestination2AsResult(DescribePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPublishingDestinationsResponse&gt; ListPublishingDestinations2(ListPublishingDestinations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of publishing destinations associated with the specified detectorId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Publishingdestination.ListPublishingDestinations2(new ListPublishingDestinations2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type ListPublishingDestinationsResponse
}
catch (ApiException<ListPublishingDestinations2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Publishingdestination.ListPublishingDestinations2AsResult(
    new ListPublishingDestinations2Request { DetectorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPublishingDestinationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPublishingDestinations2Request](src/AmazonGuardduty/Requests/Publishingdestination/ListPublishingDestinations2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPublishingDestinationsResponse](src/AmazonGuardduty/Models/ListPublishingDestinationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListPublishingDestinations2Error](src/AmazonGuardduty/Errors/ListPublishingDestinations2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPublishingDestinationsResponse, ListPublishingDestinations2Error&gt;&gt; ListPublishingDestinations2AsResult(ListPublishingDestinations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdatePublishingDestination2(UpdatePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates information about the publishing destination specified by the destinationId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Publishingdestination.UpdatePublishingDestination2(
        new UpdatePublishingDestination2Request
        {
            DetectorId = "some example string",
            DestinationId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdatePublishingDestination2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Publishingdestination.UpdatePublishingDestination2AsResult(
    new UpdatePublishingDestination2Request
    {
        DetectorId = "some example string",
        DestinationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePublishingDestination2Request](src/AmazonGuardduty/Requests/Publishingdestination/UpdatePublishingDestination2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdatePublishingDestination2Error](src/AmazonGuardduty/Errors/UpdatePublishingDestination2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdatePublishingDestination2Error&gt;&gt; UpdatePublishingDestination2AsResult(UpdatePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonGuardduty/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists tags for a resource. Tagging is currently supported for detectors, finding filters, IP sets, threat intel sets, and publishing destination, with a limit of 50 tags per resource. When invoked, this operation returns all assigned tags for a given resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonGuardduty/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonGuardduty/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonGuardduty/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonGuardduty/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonGuardduty/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonGuardduty/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonGuardduty/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Threatentityset

> Source: [Threatentityset](src/AmazonGuardduty/Api/Threatentityset.cs)

<details>
<summary><code>Task&lt;CreateThreatEntitySetResponse&gt; CreateThreatEntitySet(CreateThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new threat entity set. In a threat entity set, you can provide known malicious threat entities for your Amazon Web Services environment. GuardDuty generates findings based on the entries in the threat entity sets. Only users of the administrator account can manage entity sets, which automatically apply to member accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatentityset.CreateThreatEntitySet(new CreateThreatEntitySetRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type CreateThreatEntitySetResponse
}
catch (ApiException<CreateThreatEntitySetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatentityset.CreateThreatEntitySetAsResult(new CreateThreatEntitySetRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateThreatEntitySetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThreatEntitySetRequest](src/AmazonGuardduty/Requests/Threatentityset/CreateThreatEntitySetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateThreatEntitySetResponse](src/AmazonGuardduty/Models/CreateThreatEntitySetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateThreatEntitySetError](src/AmazonGuardduty/Errors/CreateThreatEntitySetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateThreatEntitySetResponse, CreateThreatEntitySetError&gt;&gt; CreateThreatEntitySetAsResult(CreateThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteThreatEntitySet(DeleteThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the threat entity set that is associated with the specified threatEntitySetId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatentityset.DeleteThreatEntitySet(new DeleteThreatEntitySetRequest
    {
        DetectorId = "some example string",
        ThreatEntitySetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteThreatEntitySetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatentityset.DeleteThreatEntitySetAsResult(new DeleteThreatEntitySetRequest
{
    DetectorId = "some example string",
    ThreatEntitySetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThreatEntitySetRequest](src/AmazonGuardduty/Requests/Threatentityset/DeleteThreatEntitySetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteThreatEntitySetError](src/AmazonGuardduty/Errors/DeleteThreatEntitySetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteThreatEntitySetError&gt;&gt; DeleteThreatEntitySetAsResult(DeleteThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetThreatEntitySetResponse&gt; GetThreatEntitySet(GetThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the threat entity set associated with the specified threatEntitySetId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatentityset.GetThreatEntitySet(new GetThreatEntitySetRequest
    {
        DetectorId = "some example string",
        ThreatEntitySetId = "some example string",
    });
    // TODO: Handle 'response' of type GetThreatEntitySetResponse
}
catch (ApiException<GetThreatEntitySetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatentityset.GetThreatEntitySetAsResult(new GetThreatEntitySetRequest
{
    DetectorId = "some example string",
    ThreatEntitySetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetThreatEntitySetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetThreatEntitySetRequest](src/AmazonGuardduty/Requests/Threatentityset/GetThreatEntitySetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetThreatEntitySetResponse](src/AmazonGuardduty/Models/GetThreatEntitySetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetThreatEntitySetError](src/AmazonGuardduty/Errors/GetThreatEntitySetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetThreatEntitySetResponse, GetThreatEntitySetError&gt;&gt; GetThreatEntitySetAsResult(GetThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThreatEntitySetsResponse&gt; ListThreatEntitySets(ListThreatEntitySetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the threat entity sets associated with the specified GuardDuty detector ID. If you use this operation from a member account, the threat entity sets that are returned as a response, belong to the administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatentityset.ListThreatEntitySets(new ListThreatEntitySetsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type ListThreatEntitySetsResponse
}
catch (ApiException<ListThreatEntitySetsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatentityset.ListThreatEntitySetsAsResult(new ListThreatEntitySetsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListThreatEntitySetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThreatEntitySetsRequest](src/AmazonGuardduty/Requests/Threatentityset/ListThreatEntitySetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThreatEntitySetsResponse](src/AmazonGuardduty/Models/ListThreatEntitySetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListThreatEntitySetsError](src/AmazonGuardduty/Errors/ListThreatEntitySetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListThreatEntitySetsResponse, ListThreatEntitySetsError&gt;&gt; ListThreatEntitySetsAsResult(ListThreatEntitySetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateThreatEntitySet(UpdateThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the threat entity set associated with the specified threatEntitySetId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatentityset.UpdateThreatEntitySet(new UpdateThreatEntitySetRequest
    {
        DetectorId = "some example string",
        ThreatEntitySetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateThreatEntitySetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatentityset.UpdateThreatEntitySetAsResult(new UpdateThreatEntitySetRequest
{
    DetectorId = "some example string",
    ThreatEntitySetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThreatEntitySetRequest](src/AmazonGuardduty/Requests/Threatentityset/UpdateThreatEntitySetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateThreatEntitySetError](src/AmazonGuardduty/Errors/UpdateThreatEntitySetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateThreatEntitySetError&gt;&gt; UpdateThreatEntitySetAsResult(UpdateThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Threatintelset

> Source: [Threatintelset](src/AmazonGuardduty/Api/Threatintelset.cs)

<details>
<summary><code>Task&lt;CreateThreatIntelSetResponse&gt; CreateThreatIntelSet2(CreateThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new ThreatIntelSet. ThreatIntelSets consist of known malicious IP addresses. GuardDuty generates findings based on ThreatIntelSets. Only users of the administrator account can use this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatintelset.CreateThreatIntelSet2(new CreateThreatIntelSet2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type CreateThreatIntelSetResponse
}
catch (ApiException<CreateThreatIntelSet2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatintelset.CreateThreatIntelSet2AsResult(new CreateThreatIntelSet2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateThreatIntelSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThreatIntelSet2Request](src/AmazonGuardduty/Requests/Threatintelset/CreateThreatIntelSet2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateThreatIntelSetResponse](src/AmazonGuardduty/Models/CreateThreatIntelSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateThreatIntelSet2Error](src/AmazonGuardduty/Errors/CreateThreatIntelSet2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateThreatIntelSetResponse, CreateThreatIntelSet2Error&gt;&gt; CreateThreatIntelSet2AsResult(CreateThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteThreatIntelSet2(DeleteThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the ThreatIntelSet specified by the ThreatIntelSet ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatintelset.DeleteThreatIntelSet2(new DeleteThreatIntelSet2Request
    {
        DetectorId = "some example string",
        ThreatIntelSetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteThreatIntelSet2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatintelset.DeleteThreatIntelSet2AsResult(new DeleteThreatIntelSet2Request
{
    DetectorId = "some example string",
    ThreatIntelSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThreatIntelSet2Request](src/AmazonGuardduty/Requests/Threatintelset/DeleteThreatIntelSet2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteThreatIntelSet2Error](src/AmazonGuardduty/Errors/DeleteThreatIntelSet2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteThreatIntelSet2Error&gt;&gt; DeleteThreatIntelSet2AsResult(DeleteThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetThreatIntelSetResponse&gt; GetThreatIntelSet2(GetThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the ThreatIntelSet that is specified by the ThreatIntelSet ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatintelset.GetThreatIntelSet2(new GetThreatIntelSet2Request
    {
        DetectorId = "some example string",
        ThreatIntelSetId = "some example string",
    });
    // TODO: Handle 'response' of type GetThreatIntelSetResponse
}
catch (ApiException<GetThreatIntelSet2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatintelset.GetThreatIntelSet2AsResult(new GetThreatIntelSet2Request
{
    DetectorId = "some example string",
    ThreatIntelSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetThreatIntelSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetThreatIntelSet2Request](src/AmazonGuardduty/Requests/Threatintelset/GetThreatIntelSet2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetThreatIntelSetResponse](src/AmazonGuardduty/Models/GetThreatIntelSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetThreatIntelSet2Error](src/AmazonGuardduty/Errors/GetThreatIntelSet2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetThreatIntelSetResponse, GetThreatIntelSet2Error&gt;&gt; GetThreatIntelSet2AsResult(GetThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThreatIntelSetsResponse&gt; ListThreatIntelSets2(ListThreatIntelSets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the ThreatIntelSets of the GuardDuty service specified by the detector ID. If you use this operation from a member account, the ThreatIntelSets associated with the administrator account are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatintelset.ListThreatIntelSets2(new ListThreatIntelSets2Request
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type ListThreatIntelSetsResponse
}
catch (ApiException<ListThreatIntelSets2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatintelset.ListThreatIntelSets2AsResult(new ListThreatIntelSets2Request
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListThreatIntelSetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThreatIntelSets2Request](src/AmazonGuardduty/Requests/Threatintelset/ListThreatIntelSets2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThreatIntelSetsResponse](src/AmazonGuardduty/Models/ListThreatIntelSetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListThreatIntelSets2Error](src/AmazonGuardduty/Errors/ListThreatIntelSets2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListThreatIntelSetsResponse, ListThreatIntelSets2Error&gt;&gt; ListThreatIntelSets2AsResult(ListThreatIntelSets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateThreatIntelSet2(UpdateThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the ThreatIntelSet specified by the ThreatIntelSet ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Threatintelset.UpdateThreatIntelSet2(new UpdateThreatIntelSet2Request
    {
        DetectorId = "some example string",
        ThreatIntelSetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateThreatIntelSet2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Threatintelset.UpdateThreatIntelSet2AsResult(new UpdateThreatIntelSet2Request
{
    DetectorId = "some example string",
    ThreatIntelSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThreatIntelSet2Request](src/AmazonGuardduty/Requests/Threatintelset/UpdateThreatIntelSet2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateThreatIntelSet2Error](src/AmazonGuardduty/Errors/UpdateThreatIntelSet2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateThreatIntelSet2Error&gt;&gt; UpdateThreatIntelSet2AsResult(UpdateThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Trustedentityset

> Source: [Trustedentityset](src/AmazonGuardduty/Api/Trustedentityset.cs)

<details>
<summary><code>Task&lt;CreateTrustedEntitySetResponse&gt; CreateTrustedEntitySet(CreateTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new trusted entity set. In the trusted entity set, you can provide IP addresses and domains that you believe are secure for communication in your Amazon Web Services environment. GuardDuty will not generate findings for the entries that are specified in a trusted entity set. At any given time, you can have only one trusted entity set. Only users of the administrator account can manage the entity sets, which automatically apply to member accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustedentityset.CreateTrustedEntitySet(new CreateTrustedEntitySetRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type CreateTrustedEntitySetResponse
}
catch (ApiException<CreateTrustedEntitySetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustedentityset.CreateTrustedEntitySetAsResult(new CreateTrustedEntitySetRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateTrustedEntitySetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTrustedEntitySetRequest](src/AmazonGuardduty/Requests/Trustedentityset/CreateTrustedEntitySetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTrustedEntitySetResponse](src/AmazonGuardduty/Models/CreateTrustedEntitySetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[CreateTrustedEntitySetError](src/AmazonGuardduty/Errors/CreateTrustedEntitySetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateTrustedEntitySetResponse, CreateTrustedEntitySetError&gt;&gt; CreateTrustedEntitySetAsResult(CreateTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteTrustedEntitySet(DeleteTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the trusted entity set that is associated with the specified trustedEntitySetId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustedentityset.DeleteTrustedEntitySet(new DeleteTrustedEntitySetRequest
    {
        DetectorId = "some example string",
        TrustedEntitySetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteTrustedEntitySetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustedentityset.DeleteTrustedEntitySetAsResult(new DeleteTrustedEntitySetRequest
{
    DetectorId = "some example string",
    TrustedEntitySetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTrustedEntitySetRequest](src/AmazonGuardduty/Requests/Trustedentityset/DeleteTrustedEntitySetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[DeleteTrustedEntitySetError](src/AmazonGuardduty/Errors/DeleteTrustedEntitySetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteTrustedEntitySetError&gt;&gt; DeleteTrustedEntitySetAsResult(DeleteTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTrustedEntitySetResponse&gt; GetTrustedEntitySet(GetTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the trusted entity set associated with the specified trustedEntitySetId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustedentityset.GetTrustedEntitySet(new GetTrustedEntitySetRequest
    {
        DetectorId = "some example string",
        TrustedEntitySetId = "some example string",
    });
    // TODO: Handle 'response' of type GetTrustedEntitySetResponse
}
catch (ApiException<GetTrustedEntitySetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustedentityset.GetTrustedEntitySetAsResult(new GetTrustedEntitySetRequest
{
    DetectorId = "some example string",
    TrustedEntitySetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTrustedEntitySetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrustedEntitySetRequest](src/AmazonGuardduty/Requests/Trustedentityset/GetTrustedEntitySetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTrustedEntitySetResponse](src/AmazonGuardduty/Models/GetTrustedEntitySetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[GetTrustedEntitySetError](src/AmazonGuardduty/Errors/GetTrustedEntitySetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTrustedEntitySetResponse, GetTrustedEntitySetError&gt;&gt; GetTrustedEntitySetAsResult(GetTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTrustedEntitySetsResponse&gt; ListTrustedEntitySets(ListTrustedEntitySetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the trusted entity sets associated with the specified GuardDuty detector ID. If you use this operation from a member account, the trusted entity sets that are returned as a response, belong to the administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustedentityset.ListTrustedEntitySets(new ListTrustedEntitySetsRequest
    {
        DetectorId = "some example string",
    });
    // TODO: Handle 'response' of type ListTrustedEntitySetsResponse
}
catch (ApiException<ListTrustedEntitySetsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustedentityset.ListTrustedEntitySetsAsResult(new ListTrustedEntitySetsRequest
{
    DetectorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTrustedEntitySetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTrustedEntitySetsRequest](src/AmazonGuardduty/Requests/Trustedentityset/ListTrustedEntitySetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTrustedEntitySetsResponse](src/AmazonGuardduty/Models/ListTrustedEntitySetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[ListTrustedEntitySetsError](src/AmazonGuardduty/Errors/ListTrustedEntitySetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTrustedEntitySetsResponse, ListTrustedEntitySetsError&gt;&gt; ListTrustedEntitySetsAsResult(ListTrustedEntitySetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateTrustedEntitySet(UpdateTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the trusted entity set associated with the specified trustedEntitySetId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustedentityset.UpdateTrustedEntitySet(new UpdateTrustedEntitySetRequest
    {
        DetectorId = "some example string",
        TrustedEntitySetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateTrustedEntitySetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustedentityset.UpdateTrustedEntitySetAsResult(new UpdateTrustedEntitySetRequest
{
    DetectorId = "some example string",
    TrustedEntitySetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTrustedEntitySetRequest](src/AmazonGuardduty/Requests/Trustedentityset/UpdateTrustedEntitySetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGuardduty/Core/Exceptions/ApiException.cs)&lt;[UpdateTrustedEntitySetError](src/AmazonGuardduty/Errors/UpdateTrustedEntitySetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateTrustedEntitySetError&gt;&gt; UpdateTrustedEntitySetAsResult(UpdateTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

