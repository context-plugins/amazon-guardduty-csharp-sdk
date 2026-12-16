<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ipset — operations

Accessor: `client.Ipset` · Source: `src/AmazonGuardduty/Api/Ipset.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIpSet2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIpSet2(CreateIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateIpSetResponse`
- **Result**: `Task<ApiResult<CreateIpSetResponse, CreateIpSet2Error>> CreateIpSet2AsResult(CreateIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIpSet2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIpSet2Request` | `src/AmazonGuardduty/Requests/Ipset/CreateIpSet2Request.cs` |
| `DetectorIpsetRequest` | `src/AmazonGuardduty/Models/DetectorIpsetRequest.cs` |
| `CreateIpSetResponse` | `src/AmazonGuardduty/Models/CreateIpSetResponse.cs` |
| `CreateIpSet2Error` | `src/AmazonGuardduty/Errors/CreateIpSet2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteIpSet2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIpSet2(DeleteIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `IpSetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteIpSet2Error>> DeleteIpSet2AsResult(DeleteIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIpSet2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIpSet2Request` | `src/AmazonGuardduty/Requests/Ipset/DeleteIpSet2Request.cs` |
| `DeleteIpSet2Error` | `src/AmazonGuardduty/Errors/DeleteIpSet2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetIpSet2

- **Auth**: `options.Sigv4`
- **Signature**: `GetIpSet2(GetIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `IpSetId`
- **Returns**: `GetIpSetResponse`
- **Result**: `Task<ApiResult<GetIpSetResponse, GetIpSet2Error>> GetIpSet2AsResult(GetIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIpSet2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIpSet2Request` | `src/AmazonGuardduty/Requests/Ipset/GetIpSet2Request.cs` |
| `GetIpSetResponse` | `src/AmazonGuardduty/Models/GetIpSetResponse.cs` |
| `GetIpSet2Error` | `src/AmazonGuardduty/Errors/GetIpSet2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListIpSets2

- **Auth**: `options.Sigv4`
- **Signature**: `ListIpSets2(ListIpSets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListIpSetsResponse`
- **Result**: `Task<ApiResult<ListIpSetsResponse, ListIpSets2Error>> ListIpSets2AsResult(ListIpSets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIpSets2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIpSets2Request` | `src/AmazonGuardduty/Requests/Ipset/ListIpSets2Request.cs` |
| `ListIpSetsResponse` | `src/AmazonGuardduty/Models/ListIpSetsResponse.cs` |
| `ListIpSets2Error` | `src/AmazonGuardduty/Errors/ListIpSets2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateIpSet2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIpSet2(UpdateIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `IpSetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateIpSet2Error>> UpdateIpSet2AsResult(UpdateIpSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateIpSet2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIpSet2Request` | `src/AmazonGuardduty/Requests/Ipset/UpdateIpSet2Request.cs` |
| `DetectorIpsetRequestUpdateIpSet` | `src/AmazonGuardduty/Models/DetectorIpsetRequestUpdateIpSet.cs` |
| `UpdateIpSet2Error` | `src/AmazonGuardduty/Errors/UpdateIpSet2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

