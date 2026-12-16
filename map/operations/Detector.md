<!-- Generated file — do not edit; regenerated with the SDK. -->

# Detector — operations

Accessor: `client.Detector` · Source: `src/AmazonGuardduty/Api/Detector.cs` · 57 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptAdministratorInvitation2

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptAdministratorInvitation2(AcceptAdministratorInvitation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AcceptAdministratorInvitation2Error>> AcceptAdministratorInvitation2AsResult(AcceptAdministratorInvitation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptAdministratorInvitation2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptAdministratorInvitation2Request` | `src/AmazonGuardduty/Requests/Detector/AcceptAdministratorInvitation2Request.cs` |
| `DetectorAdministratorRequest` | `src/AmazonGuardduty/Models/DetectorAdministratorRequest.cs` |
| `AcceptAdministratorInvitation2Error` | `src/AmazonGuardduty/Errors/AcceptAdministratorInvitation2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### AcceptInvitation

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptInvitation(AcceptInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AcceptInvitationError>> AcceptInvitationAsResult(AcceptInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptInvitationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptInvitationRequest` | `src/AmazonGuardduty/Requests/Detector/AcceptInvitationRequest.cs` |
| `DetectorMasterRequest` | `src/AmazonGuardduty/Models/DetectorMasterRequest.cs` |
| `AcceptInvitationError` | `src/AmazonGuardduty/Errors/AcceptInvitationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ArchiveFindings

- **Auth**: `options.Sigv4`
- **Signature**: `ArchiveFindings(ArchiveFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ArchiveFindingsError>> ArchiveFindingsAsResult(ArchiveFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ArchiveFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArchiveFindingsRequest` | `src/AmazonGuardduty/Requests/Detector/ArchiveFindingsRequest.cs` |
| `DetectorFindingsArchiveRequest` | `src/AmazonGuardduty/Models/DetectorFindingsArchiveRequest.cs` |
| `ArchiveFindingsError` | `src/AmazonGuardduty/Errors/ArchiveFindingsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### CreateDetector

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDetector(CreateDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDetectorResponse`
- **Result**: `Task<ApiResult<CreateDetectorResponse, CreateDetectorError>> CreateDetectorAsResult(CreateDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDetectorRequest` | `src/AmazonGuardduty/Requests/Detector/CreateDetectorRequest.cs` |
| `DetectorRequest` | `src/AmazonGuardduty/Models/DetectorRequest.cs` |
| `CreateDetectorResponse` | `src/AmazonGuardduty/Models/CreateDetectorResponse.cs` |
| `CreateDetectorError` | `src/AmazonGuardduty/Errors/CreateDetectorError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### CreateFilter

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFilter(CreateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateFilterResponse`
- **Result**: `Task<ApiResult<CreateFilterResponse, CreateFilterError>> CreateFilterAsResult(CreateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFilterRequest` | `src/AmazonGuardduty/Requests/Detector/CreateFilterRequest.cs` |
| `DetectorFilterRequest` | `src/AmazonGuardduty/Models/DetectorFilterRequest.cs` |
| `CreateFilterResponse` | `src/AmazonGuardduty/Models/CreateFilterResponse.cs` |
| `CreateFilterError` | `src/AmazonGuardduty/Errors/CreateFilterError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### CreateIpSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIpSet(CreateIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateIpSetResponse`
- **Result**: `Task<ApiResult<CreateIpSetResponse, CreateIpSetError>> CreateIpSetAsResult(CreateIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIpSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIpSetRequest` | `src/AmazonGuardduty/Requests/Detector/CreateIpSetRequest.cs` |
| `DetectorIpsetRequest` | `src/AmazonGuardduty/Models/DetectorIpsetRequest.cs` |
| `CreateIpSetResponse` | `src/AmazonGuardduty/Models/CreateIpSetResponse.cs` |
| `CreateIpSetError` | `src/AmazonGuardduty/Errors/CreateIpSetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### CreateMembers

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMembers(CreateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateMembersResponse`
- **Result**: `Task<ApiResult<CreateMembersResponse, CreateMembersError>> CreateMembersAsResult(CreateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMembersRequest` | `src/AmazonGuardduty/Requests/Detector/CreateMembersRequest.cs` |
| `DetectorMemberRequest` | `src/AmazonGuardduty/Models/DetectorMemberRequest.cs` |
| `CreateMembersResponse` | `src/AmazonGuardduty/Models/CreateMembersResponse.cs` |
| `CreateMembersError` | `src/AmazonGuardduty/Errors/CreateMembersError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### CreatePublishingDestination

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePublishingDestination(CreatePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreatePublishingDestinationResponse`
- **Result**: `Task<ApiResult<CreatePublishingDestinationResponse, CreatePublishingDestinationError>> CreatePublishingDestinationAsResult(CreatePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePublishingDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePublishingDestinationRequest` | `src/AmazonGuardduty/Requests/Detector/CreatePublishingDestinationRequest.cs` |
| `DetectorPublishingDestinationRequest` | `src/AmazonGuardduty/Models/DetectorPublishingDestinationRequest.cs` |
| `CreatePublishingDestinationResponse` | `src/AmazonGuardduty/Models/CreatePublishingDestinationResponse.cs` |
| `CreatePublishingDestinationError` | `src/AmazonGuardduty/Errors/CreatePublishingDestinationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### CreateSampleFindings

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSampleFindings(CreateSampleFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateSampleFindingsError>> CreateSampleFindingsAsResult(CreateSampleFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSampleFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSampleFindingsRequest` | `src/AmazonGuardduty/Requests/Detector/CreateSampleFindingsRequest.cs` |
| `DetectorFindingsCreateRequest` | `src/AmazonGuardduty/Models/DetectorFindingsCreateRequest.cs` |
| `CreateSampleFindingsError` | `src/AmazonGuardduty/Errors/CreateSampleFindingsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### CreateThreatIntelSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateThreatIntelSet(CreateThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateThreatIntelSetResponse`
- **Result**: `Task<ApiResult<CreateThreatIntelSetResponse, CreateThreatIntelSetError>> CreateThreatIntelSetAsResult(CreateThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateThreatIntelSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateThreatIntelSetRequest` | `src/AmazonGuardduty/Requests/Detector/CreateThreatIntelSetRequest.cs` |
| `DetectorThreatintelsetRequest` | `src/AmazonGuardduty/Models/DetectorThreatintelsetRequest.cs` |
| `CreateThreatIntelSetResponse` | `src/AmazonGuardduty/Models/CreateThreatIntelSetResponse.cs` |
| `CreateThreatIntelSetError` | `src/AmazonGuardduty/Errors/CreateThreatIntelSetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteDetector

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDetector(DeleteDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDetectorError>> DeleteDetectorAsResult(DeleteDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDetectorRequest` | `src/AmazonGuardduty/Requests/Detector/DeleteDetectorRequest.cs` |
| `DeleteDetectorError` | `src/AmazonGuardduty/Errors/DeleteDetectorError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteFilter

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFilter(DeleteFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `FilterName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteFilterError>> DeleteFilterAsResult(DeleteFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFilterRequest` | `src/AmazonGuardduty/Requests/Detector/DeleteFilterRequest.cs` |
| `DeleteFilterError` | `src/AmazonGuardduty/Errors/DeleteFilterError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteIpSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIpSet(DeleteIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `IpSetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteIpSetError>> DeleteIpSetAsResult(DeleteIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIpSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIpSetRequest` | `src/AmazonGuardduty/Requests/Detector/DeleteIpSetRequest.cs` |
| `DeleteIpSetError` | `src/AmazonGuardduty/Errors/DeleteIpSetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteMembers

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMembers(DeleteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `DeleteMembersResponse`
- **Result**: `Task<ApiResult<DeleteMembersResponse, DeleteMembersError>> DeleteMembersAsResult(DeleteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMembersRequest` | `src/AmazonGuardduty/Requests/Detector/DeleteMembersRequest.cs` |
| `DetectorMemberDeleteRequest` | `src/AmazonGuardduty/Models/DetectorMemberDeleteRequest.cs` |
| `DeleteMembersResponse` | `src/AmazonGuardduty/Models/DeleteMembersResponse.cs` |
| `DeleteMembersError` | `src/AmazonGuardduty/Errors/DeleteMembersError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeletePublishingDestination

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePublishingDestination(DeletePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `DestinationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeletePublishingDestinationError>> DeletePublishingDestinationAsResult(DeletePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePublishingDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePublishingDestinationRequest` | `src/AmazonGuardduty/Requests/Detector/DeletePublishingDestinationRequest.cs` |
| `DeletePublishingDestinationError` | `src/AmazonGuardduty/Errors/DeletePublishingDestinationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteThreatIntelSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteThreatIntelSet(DeleteThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `ThreatIntelSetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteThreatIntelSetError>> DeleteThreatIntelSetAsResult(DeleteThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteThreatIntelSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThreatIntelSetRequest` | `src/AmazonGuardduty/Requests/Detector/DeleteThreatIntelSetRequest.cs` |
| `DeleteThreatIntelSetError` | `src/AmazonGuardduty/Errors/DeleteThreatIntelSetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DescribeMalwareScans

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMalwareScans(DescribeMalwareScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `DescribeMalwareScansResponse`
- **Result**: `Task<ApiResult<DescribeMalwareScansResponse, DescribeMalwareScansError>> DescribeMalwareScansAsResult(DescribeMalwareScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMalwareScansError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMalwareScansRequest` | `src/AmazonGuardduty/Requests/Detector/DescribeMalwareScansRequest.cs` |
| `DetectorMalwareScansRequest` | `src/AmazonGuardduty/Models/DetectorMalwareScansRequest.cs` |
| `DescribeMalwareScansResponse` | `src/AmazonGuardduty/Models/DescribeMalwareScansResponse.cs` |
| `DescribeMalwareScansError` | `src/AmazonGuardduty/Errors/DescribeMalwareScansError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DescribeOrganizationConfiguration2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrganizationConfiguration2(DescribeOrganizationConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeOrganizationConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeOrganizationConfigurationResponse, DescribeOrganizationConfiguration2Error>> DescribeOrganizationConfiguration2AsResult(DescribeOrganizationConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeOrganizationConfiguration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOrganizationConfiguration2Request` | `src/AmazonGuardduty/Requests/Detector/DescribeOrganizationConfiguration2Request.cs` |
| `DescribeOrganizationConfigurationResponse` | `src/AmazonGuardduty/Models/DescribeOrganizationConfigurationResponse.cs` |
| `DescribeOrganizationConfiguration2Error` | `src/AmazonGuardduty/Errors/DescribeOrganizationConfiguration2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DescribePublishingDestination

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePublishingDestination(DescribePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `DestinationId`
- **Returns**: `DescribePublishingDestinationResponse`
- **Result**: `Task<ApiResult<DescribePublishingDestinationResponse, DescribePublishingDestinationError>> DescribePublishingDestinationAsResult(DescribePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePublishingDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePublishingDestinationRequest` | `src/AmazonGuardduty/Requests/Detector/DescribePublishingDestinationRequest.cs` |
| `DescribePublishingDestinationResponse` | `src/AmazonGuardduty/Models/DescribePublishingDestinationResponse.cs` |
| `DescribePublishingDestinationError` | `src/AmazonGuardduty/Errors/DescribePublishingDestinationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DisassociateFromAdministratorAccount2

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateFromAdministratorAccount2(DisassociateFromAdministratorAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateFromAdministratorAccount2Error>> DisassociateFromAdministratorAccount2AsResult(DisassociateFromAdministratorAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateFromAdministratorAccount2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateFromAdministratorAccount2Request` | `src/AmazonGuardduty/Requests/Detector/DisassociateFromAdministratorAccount2Request.cs` |
| `DisassociateFromAdministratorAccount2Error` | `src/AmazonGuardduty/Errors/DisassociateFromAdministratorAccount2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DisassociateFromMasterAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateFromMasterAccount(DisassociateFromMasterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateFromMasterAccountError>> DisassociateFromMasterAccountAsResult(DisassociateFromMasterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateFromMasterAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateFromMasterAccountRequest` | `src/AmazonGuardduty/Requests/Detector/DisassociateFromMasterAccountRequest.cs` |
| `DisassociateFromMasterAccountError` | `src/AmazonGuardduty/Errors/DisassociateFromMasterAccountError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DisassociateMembers

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateMembers(DisassociateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `DisassociateMembersResponse`
- **Result**: `Task<ApiResult<DisassociateMembersResponse, DisassociateMembersError>> DisassociateMembersAsResult(DisassociateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateMembersRequest` | `src/AmazonGuardduty/Requests/Detector/DisassociateMembersRequest.cs` |
| `DetectorMemberDisassociateRequest` | `src/AmazonGuardduty/Models/DetectorMemberDisassociateRequest.cs` |
| `DisassociateMembersResponse` | `src/AmazonGuardduty/Models/DisassociateMembersResponse.cs` |
| `DisassociateMembersError` | `src/AmazonGuardduty/Errors/DisassociateMembersError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetAdministratorAccount2

- **Auth**: `options.Sigv4`
- **Signature**: `GetAdministratorAccount2(GetAdministratorAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetAdministratorAccountResponse`
- **Result**: `Task<ApiResult<GetAdministratorAccountResponse, GetAdministratorAccount2Error>> GetAdministratorAccount2AsResult(GetAdministratorAccount2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAdministratorAccount2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAdministratorAccount2Request` | `src/AmazonGuardduty/Requests/Detector/GetAdministratorAccount2Request.cs` |
| `GetAdministratorAccountResponse` | `src/AmazonGuardduty/Models/GetAdministratorAccountResponse.cs` |
| `GetAdministratorAccount2Error` | `src/AmazonGuardduty/Errors/GetAdministratorAccount2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetCoverageStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `GetCoverageStatistics(GetCoverageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetCoverageStatisticsResponse`
- **Result**: `Task<ApiResult<GetCoverageStatisticsResponse, GetCoverageStatisticsError>> GetCoverageStatisticsAsResult(GetCoverageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoverageStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoverageStatisticsRequest` | `src/AmazonGuardduty/Requests/Detector/GetCoverageStatisticsRequest.cs` |
| `DetectorCoverageStatisticsRequest` | `src/AmazonGuardduty/Models/DetectorCoverageStatisticsRequest.cs` |
| `GetCoverageStatisticsResponse` | `src/AmazonGuardduty/Models/GetCoverageStatisticsResponse.cs` |
| `GetCoverageStatisticsError` | `src/AmazonGuardduty/Errors/GetCoverageStatisticsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetDetector

- **Auth**: `options.Sigv4`
- **Signature**: `GetDetector(GetDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetDetectorResponse`
- **Result**: `Task<ApiResult<GetDetectorResponse, GetDetectorError>> GetDetectorAsResult(GetDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDetectorRequest` | `src/AmazonGuardduty/Requests/Detector/GetDetectorRequest.cs` |
| `GetDetectorResponse` | `src/AmazonGuardduty/Models/GetDetectorResponse.cs` |
| `GetDetectorError` | `src/AmazonGuardduty/Errors/GetDetectorError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetFilter

- **Auth**: `options.Sigv4`
- **Signature**: `GetFilter(GetFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `FilterName`
- **Returns**: `GetFilterResponse`
- **Result**: `Task<ApiResult<GetFilterResponse, GetFilterError>> GetFilterAsResult(GetFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFilterRequest` | `src/AmazonGuardduty/Requests/Detector/GetFilterRequest.cs` |
| `GetFilterResponse` | `src/AmazonGuardduty/Models/GetFilterResponse.cs` |
| `GetFilterError` | `src/AmazonGuardduty/Errors/GetFilterError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetFindings

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindings(GetFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetFindingsResponse`
- **Result**: `Task<ApiResult<GetFindingsResponse, GetFindingsError>> GetFindingsAsResult(GetFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingsRequest` | `src/AmazonGuardduty/Requests/Detector/GetFindingsRequest.cs` |
| `DetectorFindingsGetRequest` | `src/AmazonGuardduty/Models/DetectorFindingsGetRequest.cs` |
| `GetFindingsResponse` | `src/AmazonGuardduty/Models/GetFindingsResponse.cs` |
| `GetFindingsError` | `src/AmazonGuardduty/Errors/GetFindingsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetFindingsStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindingsStatistics(GetFindingsStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetFindingsStatisticsResponse`
- **Result**: `Task<ApiResult<GetFindingsStatisticsResponse, GetFindingsStatisticsError>> GetFindingsStatisticsAsResult(GetFindingsStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindingsStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingsStatisticsRequest` | `src/AmazonGuardduty/Requests/Detector/GetFindingsStatisticsRequest.cs` |
| `DetectorFindingsStatisticsRequest` | `src/AmazonGuardduty/Models/DetectorFindingsStatisticsRequest.cs` |
| `GetFindingsStatisticsResponse` | `src/AmazonGuardduty/Models/GetFindingsStatisticsResponse.cs` |
| `GetFindingsStatisticsError` | `src/AmazonGuardduty/Errors/GetFindingsStatisticsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetIpSet

- **Auth**: `options.Sigv4`
- **Signature**: `GetIpSet(GetIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `IpSetId`
- **Returns**: `GetIpSetResponse`
- **Result**: `Task<ApiResult<GetIpSetResponse, GetIpSetError>> GetIpSetAsResult(GetIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIpSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIpSetRequest` | `src/AmazonGuardduty/Requests/Detector/GetIpSetRequest.cs` |
| `GetIpSetResponse` | `src/AmazonGuardduty/Models/GetIpSetResponse.cs` |
| `GetIpSetError` | `src/AmazonGuardduty/Errors/GetIpSetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetMalwareScanSettings

- **Auth**: `options.Sigv4`
- **Signature**: `GetMalwareScanSettings(GetMalwareScanSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetMalwareScanSettingsResponse`
- **Result**: `Task<ApiResult<GetMalwareScanSettingsResponse, GetMalwareScanSettingsError>> GetMalwareScanSettingsAsResult(GetMalwareScanSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMalwareScanSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMalwareScanSettingsRequest` | `src/AmazonGuardduty/Requests/Detector/GetMalwareScanSettingsRequest.cs` |
| `GetMalwareScanSettingsResponse` | `src/AmazonGuardduty/Models/GetMalwareScanSettingsResponse.cs` |
| `GetMalwareScanSettingsError` | `src/AmazonGuardduty/Errors/GetMalwareScanSettingsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetMasterAccount

- **Auth**: `options.Sigv4`
- **Signature**: `GetMasterAccount(GetMasterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetMasterAccountResponse`
- **Result**: `Task<ApiResult<GetMasterAccountResponse, GetMasterAccountError>> GetMasterAccountAsResult(GetMasterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMasterAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMasterAccountRequest` | `src/AmazonGuardduty/Requests/Detector/GetMasterAccountRequest.cs` |
| `GetMasterAccountResponse` | `src/AmazonGuardduty/Models/GetMasterAccountResponse.cs` |
| `GetMasterAccountError` | `src/AmazonGuardduty/Errors/GetMasterAccountError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetMemberDetectors

- **Auth**: `options.Sigv4`
- **Signature**: `GetMemberDetectors(GetMemberDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetMemberDetectorsResponse`
- **Result**: `Task<ApiResult<GetMemberDetectorsResponse, GetMemberDetectorsError>> GetMemberDetectorsAsResult(GetMemberDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMemberDetectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMemberDetectorsRequest` | `src/AmazonGuardduty/Requests/Detector/GetMemberDetectorsRequest.cs` |
| `DetectorMemberDetectorGetRequest` | `src/AmazonGuardduty/Models/DetectorMemberDetectorGetRequest.cs` |
| `GetMemberDetectorsResponse` | `src/AmazonGuardduty/Models/GetMemberDetectorsResponse.cs` |
| `GetMemberDetectorsError` | `src/AmazonGuardduty/Errors/GetMemberDetectorsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetMembers

- **Auth**: `options.Sigv4`
- **Signature**: `GetMembers(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetMembersResponse`
- **Result**: `Task<ApiResult<GetMembersResponse, GetMembersError>> GetMembersAsResult(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMembersRequest` | `src/AmazonGuardduty/Requests/Detector/GetMembersRequest.cs` |
| `DetectorMemberGetRequest` | `src/AmazonGuardduty/Models/DetectorMemberGetRequest.cs` |
| `GetMembersResponse` | `src/AmazonGuardduty/Models/GetMembersResponse.cs` |
| `GetMembersError` | `src/AmazonGuardduty/Errors/GetMembersError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetRemainingFreeTrialDays

- **Auth**: `options.Sigv4`
- **Signature**: `GetRemainingFreeTrialDays(GetRemainingFreeTrialDaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetRemainingFreeTrialDaysResponse`
- **Result**: `Task<ApiResult<GetRemainingFreeTrialDaysResponse, GetRemainingFreeTrialDaysError>> GetRemainingFreeTrialDaysAsResult(GetRemainingFreeTrialDaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRemainingFreeTrialDaysError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRemainingFreeTrialDaysRequest` | `src/AmazonGuardduty/Requests/Detector/GetRemainingFreeTrialDaysRequest.cs` |
| `DetectorFreeTrialDaysRemainingRequest` | `src/AmazonGuardduty/Models/DetectorFreeTrialDaysRemainingRequest.cs` |
| `GetRemainingFreeTrialDaysResponse` | `src/AmazonGuardduty/Models/GetRemainingFreeTrialDaysResponse.cs` |
| `GetRemainingFreeTrialDaysError` | `src/AmazonGuardduty/Errors/GetRemainingFreeTrialDaysError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetThreatIntelSet

- **Auth**: `options.Sigv4`
- **Signature**: `GetThreatIntelSet(GetThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `ThreatIntelSetId`
- **Returns**: `GetThreatIntelSetResponse`
- **Result**: `Task<ApiResult<GetThreatIntelSetResponse, GetThreatIntelSetError>> GetThreatIntelSetAsResult(GetThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetThreatIntelSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetThreatIntelSetRequest` | `src/AmazonGuardduty/Requests/Detector/GetThreatIntelSetRequest.cs` |
| `GetThreatIntelSetResponse` | `src/AmazonGuardduty/Models/GetThreatIntelSetResponse.cs` |
| `GetThreatIntelSetError` | `src/AmazonGuardduty/Errors/GetThreatIntelSetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetUsageStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `GetUsageStatistics(GetUsageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetUsageStatisticsResponse`
- **Result**: `Task<ApiResult<GetUsageStatisticsResponse, GetUsageStatisticsError>> GetUsageStatisticsAsResult(GetUsageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetUsageStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUsageStatisticsRequest` | `src/AmazonGuardduty/Requests/Detector/GetUsageStatisticsRequest.cs` |
| `DetectorUsageStatisticsRequest` | `src/AmazonGuardduty/Models/DetectorUsageStatisticsRequest.cs` |
| `GetUsageStatisticsResponse` | `src/AmazonGuardduty/Models/GetUsageStatisticsResponse.cs` |
| `GetUsageStatisticsError` | `src/AmazonGuardduty/Errors/GetUsageStatisticsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### InviteMembers

- **Auth**: `options.Sigv4`
- **Signature**: `InviteMembers(InviteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `InviteMembersResponse`
- **Result**: `Task<ApiResult<InviteMembersResponse, InviteMembersError>> InviteMembersAsResult(InviteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InviteMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InviteMembersRequest` | `src/AmazonGuardduty/Requests/Detector/InviteMembersRequest.cs` |
| `DetectorMemberInviteRequest` | `src/AmazonGuardduty/Models/DetectorMemberInviteRequest.cs` |
| `InviteMembersResponse` | `src/AmazonGuardduty/Models/InviteMembersResponse.cs` |
| `InviteMembersError` | `src/AmazonGuardduty/Errors/InviteMembersError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListCoverage

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoverage(ListCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `ListCoverageResponse`
- **Result**: `Task<ApiResult<ListCoverageResponse, ListCoverageError>> ListCoverageAsResult(ListCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoverageRequest` | `src/AmazonGuardduty/Requests/Detector/ListCoverageRequest.cs` |
| `DetectorCoverageRequest` | `src/AmazonGuardduty/Models/DetectorCoverageRequest.cs` |
| `ListCoverageResponse` | `src/AmazonGuardduty/Models/ListCoverageResponse.cs` |
| `ListCoverageError` | `src/AmazonGuardduty/Errors/ListCoverageError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListDetectors

- **Auth**: `options.Sigv4`
- **Signature**: `ListDetectors(ListDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDetectorsResponse`
- **Result**: `Task<ApiResult<ListDetectorsResponse, ListDetectorsError>> ListDetectorsAsResult(ListDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDetectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDetectorsRequest` | `src/AmazonGuardduty/Requests/Detector/ListDetectorsRequest.cs` |
| `ListDetectorsResponse` | `src/AmazonGuardduty/Models/ListDetectorsResponse.cs` |
| `ListDetectorsError` | `src/AmazonGuardduty/Errors/ListDetectorsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListFilters

- **Auth**: `options.Sigv4`
- **Signature**: `ListFilters(ListFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListFiltersResponse`
- **Result**: `Task<ApiResult<ListFiltersResponse, ListFiltersError>> ListFiltersAsResult(ListFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFiltersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFiltersRequest` | `src/AmazonGuardduty/Requests/Detector/ListFiltersRequest.cs` |
| `ListFiltersResponse` | `src/AmazonGuardduty/Models/ListFiltersResponse.cs` |
| `ListFiltersError` | `src/AmazonGuardduty/Errors/ListFiltersError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListFindings

- **Auth**: `options.Sigv4`
- **Signature**: `ListFindings(ListFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `ListFindingsResponse`
- **Result**: `Task<ApiResult<ListFindingsResponse, ListFindingsError>> ListFindingsAsResult(ListFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFindingsRequest` | `src/AmazonGuardduty/Requests/Detector/ListFindingsRequest.cs` |
| `DetectorFindingsRequest` | `src/AmazonGuardduty/Models/DetectorFindingsRequest.cs` |
| `ListFindingsResponse` | `src/AmazonGuardduty/Models/ListFindingsResponse.cs` |
| `ListFindingsError` | `src/AmazonGuardduty/Errors/ListFindingsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListIpSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListIpSets(ListIpSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListIpSetsResponse`
- **Result**: `Task<ApiResult<ListIpSetsResponse, ListIpSetsError>> ListIpSetsAsResult(ListIpSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIpSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIpSetsRequest` | `src/AmazonGuardduty/Requests/Detector/ListIpSetsRequest.cs` |
| `ListIpSetsResponse` | `src/AmazonGuardduty/Models/ListIpSetsResponse.cs` |
| `ListIpSetsError` | `src/AmazonGuardduty/Errors/ListIpSetsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListMembers

- **Auth**: `options.Sigv4`
- **Signature**: `ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `onlyAssociated` ← `OnlyAssociated`
- **Returns**: `ListMembersResponse`
- **Result**: `Task<ApiResult<ListMembersResponse, ListMembersError>> ListMembersAsResult(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMembersRequest` | `src/AmazonGuardduty/Requests/Detector/ListMembersRequest.cs` |
| `ListMembersResponse` | `src/AmazonGuardduty/Models/ListMembersResponse.cs` |
| `ListMembersError` | `src/AmazonGuardduty/Errors/ListMembersError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListPublishingDestinations

- **Auth**: `options.Sigv4`
- **Signature**: `ListPublishingDestinations(ListPublishingDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPublishingDestinationsResponse`
- **Result**: `Task<ApiResult<ListPublishingDestinationsResponse, ListPublishingDestinationsError>> ListPublishingDestinationsAsResult(ListPublishingDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPublishingDestinationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPublishingDestinationsRequest` | `src/AmazonGuardduty/Requests/Detector/ListPublishingDestinationsRequest.cs` |
| `ListPublishingDestinationsResponse` | `src/AmazonGuardduty/Models/ListPublishingDestinationsResponse.cs` |
| `ListPublishingDestinationsError` | `src/AmazonGuardduty/Errors/ListPublishingDestinationsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListThreatIntelSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListThreatIntelSets(ListThreatIntelSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListThreatIntelSetsResponse`
- **Result**: `Task<ApiResult<ListThreatIntelSetsResponse, ListThreatIntelSetsError>> ListThreatIntelSetsAsResult(ListThreatIntelSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThreatIntelSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThreatIntelSetsRequest` | `src/AmazonGuardduty/Requests/Detector/ListThreatIntelSetsRequest.cs` |
| `ListThreatIntelSetsResponse` | `src/AmazonGuardduty/Models/ListThreatIntelSetsResponse.cs` |
| `ListThreatIntelSetsError` | `src/AmazonGuardduty/Errors/ListThreatIntelSetsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### StartMonitoringMembers

- **Auth**: `options.Sigv4`
- **Signature**: `StartMonitoringMembers(StartMonitoringMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `StartMonitoringMembersResponse`
- **Result**: `Task<ApiResult<StartMonitoringMembersResponse, StartMonitoringMembersError>> StartMonitoringMembersAsResult(StartMonitoringMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMonitoringMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMonitoringMembersRequest` | `src/AmazonGuardduty/Requests/Detector/StartMonitoringMembersRequest.cs` |
| `DetectorMemberStartRequest` | `src/AmazonGuardduty/Models/DetectorMemberStartRequest.cs` |
| `StartMonitoringMembersResponse` | `src/AmazonGuardduty/Models/StartMonitoringMembersResponse.cs` |
| `StartMonitoringMembersError` | `src/AmazonGuardduty/Errors/StartMonitoringMembersError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### StopMonitoringMembers

- **Auth**: `options.Sigv4`
- **Signature**: `StopMonitoringMembers(StopMonitoringMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `StopMonitoringMembersResponse`
- **Result**: `Task<ApiResult<StopMonitoringMembersResponse, StopMonitoringMembersError>> StopMonitoringMembersAsResult(StopMonitoringMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopMonitoringMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopMonitoringMembersRequest` | `src/AmazonGuardduty/Requests/Detector/StopMonitoringMembersRequest.cs` |
| `DetectorMemberStopRequest` | `src/AmazonGuardduty/Models/DetectorMemberStopRequest.cs` |
| `StopMonitoringMembersResponse` | `src/AmazonGuardduty/Models/StopMonitoringMembersResponse.cs` |
| `StopMonitoringMembersError` | `src/AmazonGuardduty/Errors/StopMonitoringMembersError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UnarchiveFindings

- **Auth**: `options.Sigv4`
- **Signature**: `UnarchiveFindings(UnarchiveFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UnarchiveFindingsError>> UnarchiveFindingsAsResult(UnarchiveFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnarchiveFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnarchiveFindingsRequest` | `src/AmazonGuardduty/Requests/Detector/UnarchiveFindingsRequest.cs` |
| `DetectorFindingsUnarchiveRequest` | `src/AmazonGuardduty/Models/DetectorFindingsUnarchiveRequest.cs` |
| `UnarchiveFindingsError` | `src/AmazonGuardduty/Errors/UnarchiveFindingsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateDetector

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDetector(UpdateDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateDetectorError>> UpdateDetectorAsResult(UpdateDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDetectorRequest` | `src/AmazonGuardduty/Requests/Detector/UpdateDetectorRequest.cs` |
| `DetectorRequestUpdateDetector` | `src/AmazonGuardduty/Models/DetectorRequestUpdateDetector.cs` |
| `UpdateDetectorError` | `src/AmazonGuardduty/Errors/UpdateDetectorError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateFilter

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFilter(UpdateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `FilterName`
- **Returns**: `UpdateFilterResponse`
- **Result**: `Task<ApiResult<UpdateFilterResponse, UpdateFilterError>> UpdateFilterAsResult(UpdateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFilterRequest` | `src/AmazonGuardduty/Requests/Detector/UpdateFilterRequest.cs` |
| `DetectorFilterRequestUpdateFilter` | `src/AmazonGuardduty/Models/DetectorFilterRequestUpdateFilter.cs` |
| `UpdateFilterResponse` | `src/AmazonGuardduty/Models/UpdateFilterResponse.cs` |
| `UpdateFilterError` | `src/AmazonGuardduty/Errors/UpdateFilterError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateFindingsFeedback

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFindingsFeedback(UpdateFindingsFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateFindingsFeedbackError>> UpdateFindingsFeedbackAsResult(UpdateFindingsFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFindingsFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFindingsFeedbackRequest` | `src/AmazonGuardduty/Requests/Detector/UpdateFindingsFeedbackRequest.cs` |
| `DetectorFindingsFeedbackRequest` | `src/AmazonGuardduty/Models/DetectorFindingsFeedbackRequest.cs` |
| `UpdateFindingsFeedbackError` | `src/AmazonGuardduty/Errors/UpdateFindingsFeedbackError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateIpSet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIpSet(UpdateIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `IpSetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateIpSetError>> UpdateIpSetAsResult(UpdateIpSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateIpSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIpSetRequest` | `src/AmazonGuardduty/Requests/Detector/UpdateIpSetRequest.cs` |
| `DetectorIpsetRequestUpdateIpSet` | `src/AmazonGuardduty/Models/DetectorIpsetRequestUpdateIpSet.cs` |
| `UpdateIpSetError` | `src/AmazonGuardduty/Errors/UpdateIpSetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateMalwareScanSettings

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMalwareScanSettings(UpdateMalwareScanSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateMalwareScanSettingsError>> UpdateMalwareScanSettingsAsResult(UpdateMalwareScanSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMalwareScanSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMalwareScanSettingsRequest` | `src/AmazonGuardduty/Requests/Detector/UpdateMalwareScanSettingsRequest.cs` |
| `GetMalwareScanSettingsResponse` | `src/AmazonGuardduty/Models/GetMalwareScanSettingsResponse.cs` |
| `UpdateMalwareScanSettingsError` | `src/AmazonGuardduty/Errors/UpdateMalwareScanSettingsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateMemberDetectors

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMemberDetectors(UpdateMemberDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `UpdateMemberDetectorsResponse`
- **Result**: `Task<ApiResult<UpdateMemberDetectorsResponse, UpdateMemberDetectorsError>> UpdateMemberDetectorsAsResult(UpdateMemberDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMemberDetectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMemberDetectorsRequest` | `src/AmazonGuardduty/Requests/Detector/UpdateMemberDetectorsRequest.cs` |
| `DetectorMemberDetectorUpdateRequest` | `src/AmazonGuardduty/Models/DetectorMemberDetectorUpdateRequest.cs` |
| `UpdateMemberDetectorsResponse` | `src/AmazonGuardduty/Models/UpdateMemberDetectorsResponse.cs` |
| `UpdateMemberDetectorsError` | `src/AmazonGuardduty/Errors/UpdateMemberDetectorsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateOrganizationConfiguration2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOrganizationConfiguration2(UpdateOrganizationConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateOrganizationConfiguration2Error>> UpdateOrganizationConfiguration2AsResult(UpdateOrganizationConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateOrganizationConfiguration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOrganizationConfiguration2Request` | `src/AmazonGuardduty/Requests/Detector/UpdateOrganizationConfiguration2Request.cs` |
| `DetectorAdminRequest` | `src/AmazonGuardduty/Models/DetectorAdminRequest.cs` |
| `UpdateOrganizationConfiguration2Error` | `src/AmazonGuardduty/Errors/UpdateOrganizationConfiguration2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdatePublishingDestination

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePublishingDestination(UpdatePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `DestinationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePublishingDestinationError>> UpdatePublishingDestinationAsResult(UpdatePublishingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePublishingDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePublishingDestinationRequest` | `src/AmazonGuardduty/Requests/Detector/UpdatePublishingDestinationRequest.cs` |
| `DetectorPublishingDestinationRequestUpdatePublishingDestination` | `src/AmazonGuardduty/Models/DetectorPublishingDestinationRequestUpdatePublishingDestination.cs` |
| `UpdatePublishingDestinationError` | `src/AmazonGuardduty/Errors/UpdatePublishingDestinationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateThreatIntelSet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateThreatIntelSet(UpdateThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `ThreatIntelSetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThreatIntelSetError>> UpdateThreatIntelSetAsResult(UpdateThreatIntelSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateThreatIntelSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThreatIntelSetRequest` | `src/AmazonGuardduty/Requests/Detector/UpdateThreatIntelSetRequest.cs` |
| `DetectorThreatintelsetRequestUpdateThreatIntelSet` | `src/AmazonGuardduty/Models/DetectorThreatintelsetRequestUpdateThreatIntelSet.cs` |
| `UpdateThreatIntelSetError` | `src/AmazonGuardduty/Errors/UpdateThreatIntelSetError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

