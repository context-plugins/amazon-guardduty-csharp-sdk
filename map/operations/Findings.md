<!-- Generated file — do not edit; regenerated with the SDK. -->

# Findings — operations

Accessor: `client.Findings` · Source: `src/AmazonGuardduty/Api/Findings.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArchiveFindings2

- **Auth**: `options.Sigv4`
- **Signature**: `ArchiveFindings2(ArchiveFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ArchiveFindings2Error>> ArchiveFindings2AsResult(ArchiveFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ArchiveFindings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArchiveFindings2Request` | `src/AmazonGuardduty/Requests/Findings/ArchiveFindings2Request.cs` |
| `DetectorFindingsArchiveRequest` | `src/AmazonGuardduty/Models/DetectorFindingsArchiveRequest.cs` |
| `ArchiveFindings2Error` | `src/AmazonGuardduty/Errors/ArchiveFindings2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### CreateSampleFindings2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSampleFindings2(CreateSampleFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateSampleFindings2Error>> CreateSampleFindings2AsResult(CreateSampleFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSampleFindings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSampleFindings2Request` | `src/AmazonGuardduty/Requests/Findings/CreateSampleFindings2Request.cs` |
| `DetectorFindingsCreateRequest` | `src/AmazonGuardduty/Models/DetectorFindingsCreateRequest.cs` |
| `CreateSampleFindings2Error` | `src/AmazonGuardduty/Errors/CreateSampleFindings2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetFindings2

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindings2(GetFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetFindingsResponse`
- **Result**: `Task<ApiResult<GetFindingsResponse, GetFindings2Error>> GetFindings2AsResult(GetFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindings2Request` | `src/AmazonGuardduty/Requests/Findings/GetFindings2Request.cs` |
| `DetectorFindingsGetRequest` | `src/AmazonGuardduty/Models/DetectorFindingsGetRequest.cs` |
| `GetFindingsResponse` | `src/AmazonGuardduty/Models/GetFindingsResponse.cs` |
| `GetFindings2Error` | `src/AmazonGuardduty/Errors/GetFindings2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetFindingsStatistics2

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindingsStatistics2(GetFindingsStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetFindingsStatisticsResponse`
- **Result**: `Task<ApiResult<GetFindingsStatisticsResponse, GetFindingsStatistics2Error>> GetFindingsStatistics2AsResult(GetFindingsStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindingsStatistics2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingsStatistics2Request` | `src/AmazonGuardduty/Requests/Findings/GetFindingsStatistics2Request.cs` |
| `DetectorFindingsStatisticsRequest` | `src/AmazonGuardduty/Models/DetectorFindingsStatisticsRequest.cs` |
| `GetFindingsStatisticsResponse` | `src/AmazonGuardduty/Models/GetFindingsStatisticsResponse.cs` |
| `GetFindingsStatistics2Error` | `src/AmazonGuardduty/Errors/GetFindingsStatistics2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListFindings2

- **Auth**: `options.Sigv4`
- **Signature**: `ListFindings2(ListFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `ListFindingsResponse`
- **Result**: `Task<ApiResult<ListFindingsResponse, ListFindings2Error>> ListFindings2AsResult(ListFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFindings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFindings2Request` | `src/AmazonGuardduty/Requests/Findings/ListFindings2Request.cs` |
| `DetectorFindingsRequest` | `src/AmazonGuardduty/Models/DetectorFindingsRequest.cs` |
| `ListFindingsResponse` | `src/AmazonGuardduty/Models/ListFindingsResponse.cs` |
| `ListFindings2Error` | `src/AmazonGuardduty/Errors/ListFindings2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UnarchiveFindings2

- **Auth**: `options.Sigv4`
- **Signature**: `UnarchiveFindings2(UnarchiveFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UnarchiveFindings2Error>> UnarchiveFindings2AsResult(UnarchiveFindings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnarchiveFindings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnarchiveFindings2Request` | `src/AmazonGuardduty/Requests/Findings/UnarchiveFindings2Request.cs` |
| `DetectorFindingsUnarchiveRequest` | `src/AmazonGuardduty/Models/DetectorFindingsUnarchiveRequest.cs` |
| `UnarchiveFindings2Error` | `src/AmazonGuardduty/Errors/UnarchiveFindings2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateFindingsFeedback2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFindingsFeedback2(UpdateFindingsFeedback2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateFindingsFeedback2Error>> UpdateFindingsFeedback2AsResult(UpdateFindingsFeedback2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFindingsFeedback2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFindingsFeedback2Request` | `src/AmazonGuardduty/Requests/Findings/UpdateFindingsFeedback2Request.cs` |
| `DetectorFindingsFeedbackRequest` | `src/AmazonGuardduty/Models/DetectorFindingsFeedbackRequest.cs` |
| `UpdateFindingsFeedback2Error` | `src/AmazonGuardduty/Errors/UpdateFindingsFeedback2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

