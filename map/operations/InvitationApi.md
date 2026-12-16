<!-- Generated file — do not edit; regenerated with the SDK. -->

# InvitationApi — operations

Accessor: `client.InvitationApi` · Source: `src/AmazonGuardduty/Api/InvitationApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeclineInvitations

- **Auth**: `options.Sigv4`
- **Signature**: `DeclineInvitations(DeclineInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeclineInvitationsResponse`
- **Result**: `Task<ApiResult<DeclineInvitationsResponse, DeclineInvitationsError>> DeclineInvitationsAsResult(DeclineInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeclineInvitationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeclineInvitationsRequest` | `src/AmazonGuardduty/Requests/InvitationApi/DeclineInvitationsRequest.cs` |
| `InvitationDeclineRequest` | `src/AmazonGuardduty/Models/InvitationDeclineRequest.cs` |
| `DeclineInvitationsResponse` | `src/AmazonGuardduty/Models/DeclineInvitationsResponse.cs` |
| `DeclineInvitationsError` | `src/AmazonGuardduty/Errors/DeclineInvitationsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteInvitations

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInvitations(DeleteInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteInvitationsResponse`
- **Result**: `Task<ApiResult<DeleteInvitationsResponse, DeleteInvitationsError>> DeleteInvitationsAsResult(DeleteInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInvitationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInvitationsRequest` | `src/AmazonGuardduty/Requests/InvitationApi/DeleteInvitationsRequest.cs` |
| `InvitationDeleteRequest` | `src/AmazonGuardduty/Models/InvitationDeleteRequest.cs` |
| `DeleteInvitationsResponse` | `src/AmazonGuardduty/Models/DeleteInvitationsResponse.cs` |
| `DeleteInvitationsError` | `src/AmazonGuardduty/Errors/DeleteInvitationsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetInvitationsCount

- **Auth**: `options.Sigv4`
- **Signature**: `GetInvitationsCount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetInvitationsCountResponse`
- **Result**: `Task<ApiResult<GetInvitationsCountResponse, GetInvitationsCountError>> GetInvitationsCountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInvitationsCountError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInvitationsCountResponse` | `src/AmazonGuardduty/Models/GetInvitationsCountResponse.cs` |
| `GetInvitationsCountError` | `src/AmazonGuardduty/Errors/GetInvitationsCountError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListInvitations

- **Auth**: `options.Sigv4`
- **Signature**: `ListInvitations(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListInvitationsResponse`
- **Result**: `Task<ApiResult<ListInvitationsResponse, ListInvitationsError>> ListInvitationsAsResult(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInvitationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInvitationsRequest` | `src/AmazonGuardduty/Requests/InvitationApi/ListInvitationsRequest.cs` |
| `ListInvitationsResponse` | `src/AmazonGuardduty/Models/ListInvitationsResponse.cs` |
| `ListInvitationsError` | `src/AmazonGuardduty/Errors/ListInvitationsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

