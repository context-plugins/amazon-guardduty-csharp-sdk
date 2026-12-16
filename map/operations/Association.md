<!-- Generated file — do not edit; regenerated with the SDK. -->

# Association — operations

Accessor: `client.Association` · Source: `src/AmazonGuardduty/Api/Association.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCustomDetectionRuleAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomDetectionRuleAssociation(DeleteCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleId`, `AssociationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCustomDetectionRuleAssociationError>> DeleteCustomDetectionRuleAssociationAsResult(DeleteCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCustomDetectionRuleAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomDetectionRuleAssociationRequest` | `src/AmazonGuardduty/Requests/Association/DeleteCustomDetectionRuleAssociationRequest.cs` |
| `DeleteCustomDetectionRuleAssociationError` | `src/AmazonGuardduty/Errors/DeleteCustomDetectionRuleAssociationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetCustomDetectionRuleAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetCustomDetectionRuleAssociation(GetCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleId`, `AssociationId`
- **Returns**: `GetCustomDetectionRuleAssociationResponse`
- **Result**: `Task<ApiResult<GetCustomDetectionRuleAssociationResponse, GetCustomDetectionRuleAssociationError>> GetCustomDetectionRuleAssociationAsResult(GetCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCustomDetectionRuleAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCustomDetectionRuleAssociationRequest` | `src/AmazonGuardduty/Requests/Association/GetCustomDetectionRuleAssociationRequest.cs` |
| `GetCustomDetectionRuleAssociationResponse` | `src/AmazonGuardduty/Models/GetCustomDetectionRuleAssociationResponse.cs` |
| `GetCustomDetectionRuleAssociationError` | `src/AmazonGuardduty/Errors/GetCustomDetectionRuleAssociationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateCustomDetectionRuleAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCustomDetectionRuleAssociation(UpdateCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleId`, `AssociationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateCustomDetectionRuleAssociationError>> UpdateCustomDetectionRuleAssociationAsResult(UpdateCustomDetectionRuleAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCustomDetectionRuleAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomDetectionRuleAssociationRequest` | `src/AmazonGuardduty/Requests/Association/UpdateCustomDetectionRuleAssociationRequest.cs` |
| `CustomDetectionRuleRuleAssociationRequest` | `src/AmazonGuardduty/Models/CustomDetectionRuleRuleAssociationRequest.cs` |
| `UpdateCustomDetectionRuleAssociationError` | `src/AmazonGuardduty/Errors/UpdateCustomDetectionRuleAssociationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGuardduty/Models/ConflictException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

