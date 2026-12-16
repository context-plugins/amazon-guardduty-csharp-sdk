<!-- Generated file — do not edit; regenerated with the SDK. -->

# Threatentityset — operations

Accessor: `client.Threatentityset` · Source: `src/AmazonGuardduty/Api/Threatentityset.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateThreatEntitySet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateThreatEntitySet(CreateThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateThreatEntitySetResponse`
- **Result**: `Task<ApiResult<CreateThreatEntitySetResponse, CreateThreatEntitySetError>> CreateThreatEntitySetAsResult(CreateThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateThreatEntitySetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateThreatEntitySetRequest` | `src/AmazonGuardduty/Requests/Threatentityset/CreateThreatEntitySetRequest.cs` |
| `DetectorThreatentitysetRequest` | `src/AmazonGuardduty/Models/DetectorThreatentitysetRequest.cs` |
| `CreateThreatEntitySetResponse` | `src/AmazonGuardduty/Models/CreateThreatEntitySetResponse.cs` |
| `CreateThreatEntitySetError` | `src/AmazonGuardduty/Errors/CreateThreatEntitySetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteThreatEntitySet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteThreatEntitySet(DeleteThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `ThreatEntitySetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteThreatEntitySetError>> DeleteThreatEntitySetAsResult(DeleteThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteThreatEntitySetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThreatEntitySetRequest` | `src/AmazonGuardduty/Requests/Threatentityset/DeleteThreatEntitySetRequest.cs` |
| `DeleteThreatEntitySetError` | `src/AmazonGuardduty/Errors/DeleteThreatEntitySetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetThreatEntitySet

- **Auth**: `options.Sigv4`
- **Signature**: `GetThreatEntitySet(GetThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `ThreatEntitySetId`
- **Returns**: `GetThreatEntitySetResponse`
- **Result**: `Task<ApiResult<GetThreatEntitySetResponse, GetThreatEntitySetError>> GetThreatEntitySetAsResult(GetThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetThreatEntitySetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetThreatEntitySetRequest` | `src/AmazonGuardduty/Requests/Threatentityset/GetThreatEntitySetRequest.cs` |
| `GetThreatEntitySetResponse` | `src/AmazonGuardduty/Models/GetThreatEntitySetResponse.cs` |
| `GetThreatEntitySetError` | `src/AmazonGuardduty/Errors/GetThreatEntitySetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListThreatEntitySets

- **Auth**: `options.Sigv4`
- **Signature**: `ListThreatEntitySets(ListThreatEntitySetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListThreatEntitySetsResponse`
- **Result**: `Task<ApiResult<ListThreatEntitySetsResponse, ListThreatEntitySetsError>> ListThreatEntitySetsAsResult(ListThreatEntitySetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThreatEntitySetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThreatEntitySetsRequest` | `src/AmazonGuardduty/Requests/Threatentityset/ListThreatEntitySetsRequest.cs` |
| `ListThreatEntitySetsResponse` | `src/AmazonGuardduty/Models/ListThreatEntitySetsResponse.cs` |
| `ListThreatEntitySetsError` | `src/AmazonGuardduty/Errors/ListThreatEntitySetsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateThreatEntitySet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateThreatEntitySet(UpdateThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `ThreatEntitySetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThreatEntitySetError>> UpdateThreatEntitySetAsResult(UpdateThreatEntitySetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateThreatEntitySetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThreatEntitySetRequest` | `src/AmazonGuardduty/Requests/Threatentityset/UpdateThreatEntitySetRequest.cs` |
| `DetectorThreatentitysetRequestUpdateThreatEntitySet` | `src/AmazonGuardduty/Models/DetectorThreatentitysetRequestUpdateThreatEntitySet.cs` |
| `UpdateThreatEntitySetError` | `src/AmazonGuardduty/Errors/UpdateThreatEntitySetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

