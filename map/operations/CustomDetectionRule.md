<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomDetectionRule — operations

Accessor: `client.CustomDetectionRule` · Source: `src/AmazonGuardduty/Api/CustomDetectionRule.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomDetectionRuleAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomDetectionRuleAssociation(CreateCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCustomDetectionRuleAssociationResponse`
- **Result**: `Task<ApiResult<CreateCustomDetectionRuleAssociationResponse, CreateCustomDetectionRuleAssociationError>> CreateCustomDetectionRuleAssociationAsResult(CreateCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCustomDetectionRuleAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomDetectionRuleAssociationRequest` | `src/AmazonGuardduty/Requests/CustomDetectionRule/CreateCustomDetectionRuleAssociationRequest.cs` |
| `CustomDetectionRuleAssociationRequest` | `src/AmazonGuardduty/Models/CustomDetectionRuleAssociationRequest.cs` |
| `CreateCustomDetectionRuleAssociationResponse` | `src/AmazonGuardduty/Models/CreateCustomDetectionRuleAssociationResponse.cs` |
| `CreateCustomDetectionRuleAssociationError` | `src/AmazonGuardduty/Errors/CreateCustomDetectionRuleAssociationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGuardduty/Models/ConflictException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### CreateCustomDetectionRuleOrgConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomDetectionRuleOrgConfiguration(CreateCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateCustomDetectionRuleOrgConfigurationError>> CreateCustomDetectionRuleOrgConfigurationAsResult(CreateCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCustomDetectionRuleOrgConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomDetectionRuleOrgConfigurationRequest` | `src/AmazonGuardduty/Requests/CustomDetectionRule/CreateCustomDetectionRuleOrgConfigurationRequest.cs` |
| `CustomDetectionRuleOrgConfigurationRequest` | `src/AmazonGuardduty/Models/CustomDetectionRuleOrgConfigurationRequest.cs` |
| `CreateCustomDetectionRuleOrgConfigurationError` | `src/AmazonGuardduty/Errors/CreateCustomDetectionRuleOrgConfigurationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGuardduty/Models/ConflictException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteCustomDetectionRuleOrgConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomDetectionRuleOrgConfiguration(DeleteCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleId`, `Mode`
- **Query params (wire ← C#)**: `mode` ← `Mode`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCustomDetectionRuleOrgConfigurationError>> DeleteCustomDetectionRuleOrgConfigurationAsResult(DeleteCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCustomDetectionRuleOrgConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomDetectionRuleOrgConfigurationRequest` | `src/AmazonGuardduty/Requests/CustomDetectionRule/DeleteCustomDetectionRuleOrgConfigurationRequest.cs` |
| `ModeVariantAqzxpl` | `src/AmazonGuardduty/Models/Enums/ModeVariantAqzxpl.cs` |
| `DeleteCustomDetectionRuleOrgConfigurationError` | `src/AmazonGuardduty/Errors/DeleteCustomDetectionRuleOrgConfigurationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGuardduty/Models/ConflictException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetCustomDetectionRule

- **Auth**: `options.Sigv4`
- **Signature**: `GetCustomDetectionRule(GetCustomDetectionRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleId`
- **Returns**: `GetCustomDetectionRuleResponse`
- **Result**: `Task<ApiResult<GetCustomDetectionRuleResponse, GetCustomDetectionRuleError>> GetCustomDetectionRuleAsResult(GetCustomDetectionRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCustomDetectionRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCustomDetectionRuleRequest` | `src/AmazonGuardduty/Requests/CustomDetectionRule/GetCustomDetectionRuleRequest.cs` |
| `GetCustomDetectionRuleResponse` | `src/AmazonGuardduty/Models/GetCustomDetectionRuleResponse.cs` |
| `GetCustomDetectionRuleError` | `src/AmazonGuardduty/Errors/GetCustomDetectionRuleError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetCustomDetectionRuleOrgConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetCustomDetectionRuleOrgConfiguration(GetCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleId`, `Mode`
- **Query params (wire ← C#)**: `mode` ← `Mode`
- **Returns**: `GetCustomDetectionRuleOrgConfigurationResponse`
- **Result**: `Task<ApiResult<GetCustomDetectionRuleOrgConfigurationResponse, GetCustomDetectionRuleOrgConfigurationError>> GetCustomDetectionRuleOrgConfigurationAsResult(GetCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCustomDetectionRuleOrgConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCustomDetectionRuleOrgConfigurationRequest` | `src/AmazonGuardduty/Requests/CustomDetectionRule/GetCustomDetectionRuleOrgConfigurationRequest.cs` |
| `ModeVariantAqzxpl` | `src/AmazonGuardduty/Models/Enums/ModeVariantAqzxpl.cs` |
| `GetCustomDetectionRuleOrgConfigurationResponse` | `src/AmazonGuardduty/Models/GetCustomDetectionRuleOrgConfigurationResponse.cs` |
| `GetCustomDetectionRuleOrgConfigurationError` | `src/AmazonGuardduty/Errors/GetCustomDetectionRuleOrgConfigurationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListCustomDetectionRuleAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomDetectionRuleAssociations(ListCustomDetectionRuleAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `ruleId` ← `RuleId`, `mode` ← `Mode`
- **Returns**: `ListCustomDetectionRuleAssociationsResponse`
- **Result**: `Task<ApiResult<ListCustomDetectionRuleAssociationsResponse, ListCustomDetectionRuleAssociationsError>> ListCustomDetectionRuleAssociationsAsResult(ListCustomDetectionRuleAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCustomDetectionRuleAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomDetectionRuleAssociationsRequest` | `src/AmazonGuardduty/Requests/CustomDetectionRule/ListCustomDetectionRuleAssociationsRequest.cs` |
| `ModeVariantAqzxpl` | `src/AmazonGuardduty/Models/Enums/ModeVariantAqzxpl.cs` |
| `ListCustomDetectionRuleAssociationsResponse` | `src/AmazonGuardduty/Models/ListCustomDetectionRuleAssociationsResponse.cs` |
| `ListCustomDetectionRuleAssociationsError` | `src/AmazonGuardduty/Errors/ListCustomDetectionRuleAssociationsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListCustomDetectionRuleOrgConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomDetectionRuleOrgConfigurations(ListCustomDetectionRuleOrgConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `status` ← `Status`
- **Returns**: `ListCustomDetectionRuleOrgConfigurationsResponse`
- **Result**: `Task<ApiResult<ListCustomDetectionRuleOrgConfigurationsResponse, ListCustomDetectionRuleOrgConfigurationsError>> ListCustomDetectionRuleOrgConfigurationsAsResult(ListCustomDetectionRuleOrgConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCustomDetectionRuleOrgConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomDetectionRuleOrgConfigurationsRequest` | `src/AmazonGuardduty/Requests/CustomDetectionRule/ListCustomDetectionRuleOrgConfigurationsRequest.cs` |
| `StatusListCustomDetectionRuleOrgConfigurations` | `src/AmazonGuardduty/Models/Enums/StatusListCustomDetectionRuleOrgConfigurations.cs` |
| `ListCustomDetectionRuleOrgConfigurationsResponse` | `src/AmazonGuardduty/Models/ListCustomDetectionRuleOrgConfigurationsResponse.cs` |
| `ListCustomDetectionRuleOrgConfigurationsError` | `src/AmazonGuardduty/Errors/ListCustomDetectionRuleOrgConfigurationsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListCustomDetectionRules

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomDetectionRules(ListCustomDetectionRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCustomDetectionRulesResponse`
- **Result**: `Task<ApiResult<ListCustomDetectionRulesResponse, ListCustomDetectionRulesError>> ListCustomDetectionRulesAsResult(ListCustomDetectionRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCustomDetectionRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomDetectionRulesRequest` | `src/AmazonGuardduty/Requests/CustomDetectionRule/ListCustomDetectionRulesRequest.cs` |
| `CustomDetectionRuleRuleRequest` | `src/AmazonGuardduty/Models/CustomDetectionRuleRuleRequest.cs` |
| `ListCustomDetectionRulesResponse` | `src/AmazonGuardduty/Models/ListCustomDetectionRulesResponse.cs` |
| `ListCustomDetectionRulesError` | `src/AmazonGuardduty/Errors/ListCustomDetectionRulesError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateCustomDetectionRuleOrgConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCustomDetectionRuleOrgConfiguration(UpdateCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateCustomDetectionRuleOrgConfigurationError>> UpdateCustomDetectionRuleOrgConfigurationAsResult(UpdateCustomDetectionRuleOrgConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCustomDetectionRuleOrgConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomDetectionRuleOrgConfigurationRequest` | `src/AmazonGuardduty/Requests/CustomDetectionRule/UpdateCustomDetectionRuleOrgConfigurationRequest.cs` |
| `CustomDetectionRuleOrgConfigurationRequestUpdateCustomDetectionRuleOrgConfiguration` | `src/AmazonGuardduty/Models/CustomDetectionRuleOrgConfigurationRequestUpdateCustomDetectionRuleOrgConfiguration.cs` |
| `UpdateCustomDetectionRuleOrgConfigurationError` | `src/AmazonGuardduty/Errors/UpdateCustomDetectionRuleOrgConfigurationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGuardduty/Models/ConflictException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

