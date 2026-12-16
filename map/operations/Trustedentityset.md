<!-- Generated file — do not edit; regenerated with the SDK. -->

# Trustedentityset — operations

Accessor: `client.Trustedentityset` · Source: `src/AmazonGuardduty/Api/Trustedentityset.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrustedEntitySet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrustedEntitySet(CreateTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateTrustedEntitySetResponse`
- **Result**: `Task<ApiResult<CreateTrustedEntitySetResponse, CreateTrustedEntitySetError>> CreateTrustedEntitySetAsResult(CreateTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTrustedEntitySetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTrustedEntitySetRequest` | `src/AmazonGuardduty/Requests/Trustedentityset/CreateTrustedEntitySetRequest.cs` |
| `DetectorTrustedentitysetRequest` | `src/AmazonGuardduty/Models/DetectorTrustedentitysetRequest.cs` |
| `CreateTrustedEntitySetResponse` | `src/AmazonGuardduty/Models/CreateTrustedEntitySetResponse.cs` |
| `CreateTrustedEntitySetError` | `src/AmazonGuardduty/Errors/CreateTrustedEntitySetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteTrustedEntitySet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrustedEntitySet(DeleteTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `TrustedEntitySetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteTrustedEntitySetError>> DeleteTrustedEntitySetAsResult(DeleteTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTrustedEntitySetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTrustedEntitySetRequest` | `src/AmazonGuardduty/Requests/Trustedentityset/DeleteTrustedEntitySetRequest.cs` |
| `DeleteTrustedEntitySetError` | `src/AmazonGuardduty/Errors/DeleteTrustedEntitySetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetTrustedEntitySet

- **Auth**: `options.Sigv4`
- **Signature**: `GetTrustedEntitySet(GetTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `TrustedEntitySetId`
- **Returns**: `GetTrustedEntitySetResponse`
- **Result**: `Task<ApiResult<GetTrustedEntitySetResponse, GetTrustedEntitySetError>> GetTrustedEntitySetAsResult(GetTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTrustedEntitySetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrustedEntitySetRequest` | `src/AmazonGuardduty/Requests/Trustedentityset/GetTrustedEntitySetRequest.cs` |
| `GetTrustedEntitySetResponse` | `src/AmazonGuardduty/Models/GetTrustedEntitySetResponse.cs` |
| `GetTrustedEntitySetError` | `src/AmazonGuardduty/Errors/GetTrustedEntitySetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListTrustedEntitySets

- **Auth**: `options.Sigv4`
- **Signature**: `ListTrustedEntitySets(ListTrustedEntitySetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListTrustedEntitySetsResponse`
- **Result**: `Task<ApiResult<ListTrustedEntitySetsResponse, ListTrustedEntitySetsError>> ListTrustedEntitySetsAsResult(ListTrustedEntitySetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTrustedEntitySetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTrustedEntitySetsRequest` | `src/AmazonGuardduty/Requests/Trustedentityset/ListTrustedEntitySetsRequest.cs` |
| `ListTrustedEntitySetsResponse` | `src/AmazonGuardduty/Models/ListTrustedEntitySetsResponse.cs` |
| `ListTrustedEntitySetsError` | `src/AmazonGuardduty/Errors/ListTrustedEntitySetsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateTrustedEntitySet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTrustedEntitySet(UpdateTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `TrustedEntitySetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateTrustedEntitySetError>> UpdateTrustedEntitySetAsResult(UpdateTrustedEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTrustedEntitySetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTrustedEntitySetRequest` | `src/AmazonGuardduty/Requests/Trustedentityset/UpdateTrustedEntitySetRequest.cs` |
| `DetectorTrustedentitysetRequestUpdateTrustedEntitySet` | `src/AmazonGuardduty/Models/DetectorTrustedentitysetRequestUpdateTrustedEntitySet.cs` |
| `UpdateTrustedEntitySetError` | `src/AmazonGuardduty/Errors/UpdateTrustedEntitySetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

