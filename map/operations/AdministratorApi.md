<!-- Generated file — do not edit; regenerated with the SDK. -->

# AdministratorApi — operations

Accessor: `client.AdministratorApi` · Source: `src/AmazonGuardduty/Api/AdministratorApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptAdministratorInvitation

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptAdministratorInvitation(AcceptAdministratorInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AcceptAdministratorInvitationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptAdministratorInvitationRequest` | `src/AmazonGuardduty/Requests/AdministratorApi/AcceptAdministratorInvitationRequest.cs` |
| `DetectorAdministratorRequest` | `src/AmazonGuardduty/Models/DetectorAdministratorRequest.cs` |
| `AcceptAdministratorInvitationError` | `src/AmazonGuardduty/Errors/AcceptAdministratorInvitationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DisassociateFromAdministratorAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateFromAdministratorAccount(DisassociateFromAdministratorAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DisassociateFromAdministratorAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateFromAdministratorAccountRequest` | `src/AmazonGuardduty/Requests/AdministratorApi/DisassociateFromAdministratorAccountRequest.cs` |
| `DisassociateFromAdministratorAccountError` | `src/AmazonGuardduty/Errors/DisassociateFromAdministratorAccountError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetAdministratorAccount

- **Auth**: `options.Sigv4`
- **Signature**: `GetAdministratorAccount(GetAdministratorAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetAdministratorAccountResponse`
- **Error**: `ApiException<GetAdministratorAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAdministratorAccountRequest` | `src/AmazonGuardduty/Requests/AdministratorApi/GetAdministratorAccountRequest.cs` |
| `GetAdministratorAccountResponse` | `src/AmazonGuardduty/Models/GetAdministratorAccountResponse.cs` |
| `GetAdministratorAccountError` | `src/AmazonGuardduty/Errors/GetAdministratorAccountError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

