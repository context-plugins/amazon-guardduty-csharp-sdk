<!-- Generated file — do not edit; regenerated with the SDK. -->

# MasterApi — operations

Accessor: `client.MasterApi` · Source: `src/AmazonGuardduty/Api/MasterApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptInvitation2

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptInvitation2(AcceptInvitation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AcceptInvitation2Error>> AcceptInvitation2AsResult(AcceptInvitation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptInvitation2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptInvitation2Request` | `src/AmazonGuardduty/Requests/MasterApi/AcceptInvitation2Request.cs` |
| `DetectorMasterRequest` | `src/AmazonGuardduty/Models/DetectorMasterRequest.cs` |
| `AcceptInvitation2Error` | `src/AmazonGuardduty/Errors/AcceptInvitation2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DisassociateFromMasterAccount2

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateFromMasterAccount2(DisassociateFromMasterAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateFromMasterAccount2Error>> DisassociateFromMasterAccount2AsResult(DisassociateFromMasterAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateFromMasterAccount2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateFromMasterAccount2Request` | `src/AmazonGuardduty/Requests/MasterApi/DisassociateFromMasterAccount2Request.cs` |
| `DisassociateFromMasterAccount2Error` | `src/AmazonGuardduty/Errors/DisassociateFromMasterAccount2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetMasterAccount2

- **Auth**: `options.Sigv4`
- **Signature**: `GetMasterAccount2(GetMasterAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetMasterAccountResponse`
- **Result**: `Task<ApiResult<GetMasterAccountResponse, GetMasterAccount2Error>> GetMasterAccount2AsResult(GetMasterAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMasterAccount2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMasterAccount2Request` | `src/AmazonGuardduty/Requests/MasterApi/GetMasterAccount2Request.cs` |
| `GetMasterAccountResponse` | `src/AmazonGuardduty/Models/GetMasterAccountResponse.cs` |
| `GetMasterAccount2Error` | `src/AmazonGuardduty/Errors/GetMasterAccount2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

