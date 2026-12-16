<!-- Generated file — do not edit; regenerated with the SDK. -->

# Threatintelset — operations

Accessor: `client.Threatintelset` · Source: `src/AmazonGuardduty/Api/Threatintelset.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateThreatIntelSet2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateThreatIntelSet2(CreateThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateThreatIntelSetResponse`
- **Result**: `Task<ApiResult<CreateThreatIntelSetResponse, CreateThreatIntelSet2Error>> CreateThreatIntelSet2AsResult(CreateThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateThreatIntelSet2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateThreatIntelSet2Request` | `src/AmazonGuardduty/Requests/Threatintelset/CreateThreatIntelSet2Request.cs` |
| `DetectorThreatintelsetRequest` | `src/AmazonGuardduty/Models/DetectorThreatintelsetRequest.cs` |
| `CreateThreatIntelSetResponse` | `src/AmazonGuardduty/Models/CreateThreatIntelSetResponse.cs` |
| `CreateThreatIntelSet2Error` | `src/AmazonGuardduty/Errors/CreateThreatIntelSet2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteThreatIntelSet2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteThreatIntelSet2(DeleteThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `ThreatIntelSetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteThreatIntelSet2Error>> DeleteThreatIntelSet2AsResult(DeleteThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteThreatIntelSet2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThreatIntelSet2Request` | `src/AmazonGuardduty/Requests/Threatintelset/DeleteThreatIntelSet2Request.cs` |
| `DeleteThreatIntelSet2Error` | `src/AmazonGuardduty/Errors/DeleteThreatIntelSet2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetThreatIntelSet2

- **Auth**: `options.Sigv4`
- **Signature**: `GetThreatIntelSet2(GetThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `ThreatIntelSetId`
- **Returns**: `GetThreatIntelSetResponse`
- **Result**: `Task<ApiResult<GetThreatIntelSetResponse, GetThreatIntelSet2Error>> GetThreatIntelSet2AsResult(GetThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetThreatIntelSet2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetThreatIntelSet2Request` | `src/AmazonGuardduty/Requests/Threatintelset/GetThreatIntelSet2Request.cs` |
| `GetThreatIntelSetResponse` | `src/AmazonGuardduty/Models/GetThreatIntelSetResponse.cs` |
| `GetThreatIntelSet2Error` | `src/AmazonGuardduty/Errors/GetThreatIntelSet2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListThreatIntelSets2

- **Auth**: `options.Sigv4`
- **Signature**: `ListThreatIntelSets2(ListThreatIntelSets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListThreatIntelSetsResponse`
- **Result**: `Task<ApiResult<ListThreatIntelSetsResponse, ListThreatIntelSets2Error>> ListThreatIntelSets2AsResult(ListThreatIntelSets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThreatIntelSets2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThreatIntelSets2Request` | `src/AmazonGuardduty/Requests/Threatintelset/ListThreatIntelSets2Request.cs` |
| `ListThreatIntelSetsResponse` | `src/AmazonGuardduty/Models/ListThreatIntelSetsResponse.cs` |
| `ListThreatIntelSets2Error` | `src/AmazonGuardduty/Errors/ListThreatIntelSets2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateThreatIntelSet2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateThreatIntelSet2(UpdateThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `ThreatIntelSetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThreatIntelSet2Error>> UpdateThreatIntelSet2AsResult(UpdateThreatIntelSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateThreatIntelSet2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThreatIntelSet2Request` | `src/AmazonGuardduty/Requests/Threatintelset/UpdateThreatIntelSet2Request.cs` |
| `DetectorThreatintelsetRequestUpdateThreatIntelSet` | `src/AmazonGuardduty/Models/DetectorThreatintelsetRequestUpdateThreatIntelSet.cs` |
| `UpdateThreatIntelSet2Error` | `src/AmazonGuardduty/Errors/UpdateThreatIntelSet2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

