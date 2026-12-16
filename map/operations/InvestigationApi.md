<!-- Generated file — do not edit; regenerated with the SDK. -->

# InvestigationApi — operations

Accessor: `client.InvestigationApi` · Source: `src/AmazonGuardduty/Api/InvestigationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInvestigation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateInvestigation(CreateInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateInvestigationResponse`
- **Result**: `Task<ApiResult<CreateInvestigationResponse, CreateInvestigationError>> CreateInvestigationAsResult(CreateInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInvestigationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInvestigationRequest` | `src/AmazonGuardduty/Requests/InvestigationApi/CreateInvestigationRequest.cs` |
| `DetectorInvestigationRequest` | `src/AmazonGuardduty/Models/DetectorInvestigationRequest.cs` |
| `CreateInvestigationResponse` | `src/AmazonGuardduty/Models/CreateInvestigationResponse.cs` |
| `CreateInvestigationError` | `src/AmazonGuardduty/Errors/CreateInvestigationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetInvestigation

- **Auth**: `options.Sigv4`
- **Signature**: `GetInvestigation(GetInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `InvestigationId`
- **Returns**: `GetInvestigationResponse`
- **Result**: `Task<ApiResult<GetInvestigationResponse, GetInvestigationError>> GetInvestigationAsResult(GetInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInvestigationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInvestigationRequest` | `src/AmazonGuardduty/Requests/InvestigationApi/GetInvestigationRequest.cs` |
| `GetInvestigationResponse` | `src/AmazonGuardduty/Models/GetInvestigationResponse.cs` |
| `GetInvestigationError` | `src/AmazonGuardduty/Errors/GetInvestigationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGuardduty/Models/ResourceNotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListInvestigations

- **Auth**: `options.Sigv4`
- **Signature**: `ListInvestigations(ListInvestigationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `ListInvestigationsResponse`
- **Result**: `Task<ApiResult<ListInvestigationsResponse, ListInvestigationsError>> ListInvestigationsAsResult(ListInvestigationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInvestigationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInvestigationsRequest` | `src/AmazonGuardduty/Requests/InvestigationApi/ListInvestigationsRequest.cs` |
| `DetectorInvestigationListRequest` | `src/AmazonGuardduty/Models/DetectorInvestigationListRequest.cs` |
| `ListInvestigationsResponse` | `src/AmazonGuardduty/Models/ListInvestigationsResponse.cs` |
| `ListInvestigationsError` | `src/AmazonGuardduty/Errors/ListInvestigationsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonGuardduty/Models/AccessDeniedException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

