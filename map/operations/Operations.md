<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonGuardduty/Api/Operations.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCoverageStatistics2

- **Auth**: `options.Sigv4`
- **Signature**: `GetCoverageStatistics2(GetCoverageStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetCoverageStatisticsResponse`
- **Result**: `Task<ApiResult<GetCoverageStatisticsResponse, GetCoverageStatistics2Error>> GetCoverageStatistics2AsResult(GetCoverageStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoverageStatistics2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoverageStatistics2Request` | `src/AmazonGuardduty/Requests/Operations/GetCoverageStatistics2Request.cs` |
| `DetectorCoverageStatisticsRequest` | `src/AmazonGuardduty/Models/DetectorCoverageStatisticsRequest.cs` |
| `GetCoverageStatisticsResponse` | `src/AmazonGuardduty/Models/GetCoverageStatisticsResponse.cs` |
| `GetCoverageStatistics2Error` | `src/AmazonGuardduty/Errors/GetCoverageStatistics2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetMalwareScanSettings2

- **Auth**: `options.Sigv4`
- **Signature**: `GetMalwareScanSettings2(GetMalwareScanSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetMalwareScanSettingsResponse`
- **Result**: `Task<ApiResult<GetMalwareScanSettingsResponse, GetMalwareScanSettings2Error>> GetMalwareScanSettings2AsResult(GetMalwareScanSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMalwareScanSettings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMalwareScanSettings2Request` | `src/AmazonGuardduty/Requests/Operations/GetMalwareScanSettings2Request.cs` |
| `GetMalwareScanSettingsResponse` | `src/AmazonGuardduty/Models/GetMalwareScanSettingsResponse.cs` |
| `GetMalwareScanSettings2Error` | `src/AmazonGuardduty/Errors/GetMalwareScanSettings2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetOrganizationStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `GetOrganizationStatistics(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetOrganizationStatisticsResponse`
- **Result**: `Task<ApiResult<GetOrganizationStatisticsResponse, GetOrganizationStatisticsError>> GetOrganizationStatisticsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOrganizationStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOrganizationStatisticsResponse` | `src/AmazonGuardduty/Models/GetOrganizationStatisticsResponse.cs` |
| `GetOrganizationStatisticsError` | `src/AmazonGuardduty/Errors/GetOrganizationStatisticsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetRemainingFreeTrialDays2

- **Auth**: `options.Sigv4`
- **Signature**: `GetRemainingFreeTrialDays2(GetRemainingFreeTrialDays2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetRemainingFreeTrialDaysResponse`
- **Result**: `Task<ApiResult<GetRemainingFreeTrialDaysResponse, GetRemainingFreeTrialDays2Error>> GetRemainingFreeTrialDays2AsResult(GetRemainingFreeTrialDays2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRemainingFreeTrialDays2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRemainingFreeTrialDays2Request` | `src/AmazonGuardduty/Requests/Operations/GetRemainingFreeTrialDays2Request.cs` |
| `DetectorFreeTrialDaysRemainingRequest` | `src/AmazonGuardduty/Models/DetectorFreeTrialDaysRemainingRequest.cs` |
| `GetRemainingFreeTrialDaysResponse` | `src/AmazonGuardduty/Models/GetRemainingFreeTrialDaysResponse.cs` |
| `GetRemainingFreeTrialDays2Error` | `src/AmazonGuardduty/Errors/GetRemainingFreeTrialDays2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetUsageStatistics2

- **Auth**: `options.Sigv4`
- **Signature**: `GetUsageStatistics2(GetUsageStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetUsageStatisticsResponse`
- **Result**: `Task<ApiResult<GetUsageStatisticsResponse, GetUsageStatistics2Error>> GetUsageStatistics2AsResult(GetUsageStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetUsageStatistics2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUsageStatistics2Request` | `src/AmazonGuardduty/Requests/Operations/GetUsageStatistics2Request.cs` |
| `DetectorUsageStatisticsRequest` | `src/AmazonGuardduty/Models/DetectorUsageStatisticsRequest.cs` |
| `GetUsageStatisticsResponse` | `src/AmazonGuardduty/Models/GetUsageStatisticsResponse.cs` |
| `GetUsageStatistics2Error` | `src/AmazonGuardduty/Errors/GetUsageStatistics2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListCoverage2

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoverage2(ListCoverage2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `ListCoverageResponse`
- **Result**: `Task<ApiResult<ListCoverageResponse, ListCoverage2Error>> ListCoverage2AsResult(ListCoverage2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoverage2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoverage2Request` | `src/AmazonGuardduty/Requests/Operations/ListCoverage2Request.cs` |
| `DetectorCoverageRequest` | `src/AmazonGuardduty/Models/DetectorCoverageRequest.cs` |
| `ListCoverageResponse` | `src/AmazonGuardduty/Models/ListCoverageResponse.cs` |
| `ListCoverage2Error` | `src/AmazonGuardduty/Errors/ListCoverage2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### SendObjectMalwareScan

- **Auth**: `options.Sigv4`
- **Signature**: `SendObjectMalwareScan(SendObjectMalwareScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, SendObjectMalwareScanError>> SendObjectMalwareScanAsResult(SendObjectMalwareScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendObjectMalwareScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendObjectMalwareScanRequest` | `src/AmazonGuardduty/Requests/Operations/SendObjectMalwareScanRequest.cs` |
| `ObjectMalwareScanSendRequest` | `src/AmazonGuardduty/Models/ObjectMalwareScanSendRequest.cs` |
| `SendObjectMalwareScanError` | `src/AmazonGuardduty/Errors/SendObjectMalwareScanError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateMalwareScanSettings2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMalwareScanSettings2(UpdateMalwareScanSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateMalwareScanSettings2Error>> UpdateMalwareScanSettings2AsResult(UpdateMalwareScanSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMalwareScanSettings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMalwareScanSettings2Request` | `src/AmazonGuardduty/Requests/Operations/UpdateMalwareScanSettings2Request.cs` |
| `GetMalwareScanSettingsResponse` | `src/AmazonGuardduty/Models/GetMalwareScanSettingsResponse.cs` |
| `UpdateMalwareScanSettings2Error` | `src/AmazonGuardduty/Errors/UpdateMalwareScanSettings2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

