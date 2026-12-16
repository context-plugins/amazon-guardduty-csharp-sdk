<!-- Generated file — do not edit; regenerated with the SDK. -->

# MemberApi — operations

Accessor: `client.MemberApi` · Source: `src/AmazonGuardduty/Api/MemberApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMembers2(CreateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateMembersResponse`
- **Result**: `Task<ApiResult<CreateMembersResponse, CreateMembers2Error>> CreateMembers2AsResult(CreateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMembers2Request` | `src/AmazonGuardduty/Requests/MemberApi/CreateMembers2Request.cs` |
| `DetectorMemberRequest` | `src/AmazonGuardduty/Models/DetectorMemberRequest.cs` |
| `CreateMembersResponse` | `src/AmazonGuardduty/Models/CreateMembersResponse.cs` |
| `CreateMembers2Error` | `src/AmazonGuardduty/Errors/CreateMembers2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMembers2(DeleteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `DeleteMembersResponse`
- **Result**: `Task<ApiResult<DeleteMembersResponse, DeleteMembers2Error>> DeleteMembers2AsResult(DeleteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMembers2Request` | `src/AmazonGuardduty/Requests/MemberApi/DeleteMembers2Request.cs` |
| `DetectorMemberDeleteRequest` | `src/AmazonGuardduty/Models/DetectorMemberDeleteRequest.cs` |
| `DeleteMembersResponse` | `src/AmazonGuardduty/Models/DeleteMembersResponse.cs` |
| `DeleteMembers2Error` | `src/AmazonGuardduty/Errors/DeleteMembers2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DisassociateMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateMembers2(DisassociateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `DisassociateMembersResponse`
- **Result**: `Task<ApiResult<DisassociateMembersResponse, DisassociateMembers2Error>> DisassociateMembers2AsResult(DisassociateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateMembers2Request` | `src/AmazonGuardduty/Requests/MemberApi/DisassociateMembers2Request.cs` |
| `DetectorMemberDisassociateRequest` | `src/AmazonGuardduty/Models/DetectorMemberDisassociateRequest.cs` |
| `DisassociateMembersResponse` | `src/AmazonGuardduty/Models/DisassociateMembersResponse.cs` |
| `DisassociateMembers2Error` | `src/AmazonGuardduty/Errors/DisassociateMembers2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetMemberDetectors2

- **Auth**: `options.Sigv4`
- **Signature**: `GetMemberDetectors2(GetMemberDetectors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetMemberDetectorsResponse`
- **Result**: `Task<ApiResult<GetMemberDetectorsResponse, GetMemberDetectors2Error>> GetMemberDetectors2AsResult(GetMemberDetectors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMemberDetectors2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMemberDetectors2Request` | `src/AmazonGuardduty/Requests/MemberApi/GetMemberDetectors2Request.cs` |
| `DetectorMemberDetectorGetRequest` | `src/AmazonGuardduty/Models/DetectorMemberDetectorGetRequest.cs` |
| `GetMemberDetectorsResponse` | `src/AmazonGuardduty/Models/GetMemberDetectorsResponse.cs` |
| `GetMemberDetectors2Error` | `src/AmazonGuardduty/Errors/GetMemberDetectors2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `GetMembers2(GetMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `GetMembersResponse`
- **Result**: `Task<ApiResult<GetMembersResponse, GetMembers2Error>> GetMembers2AsResult(GetMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMembers2Request` | `src/AmazonGuardduty/Requests/MemberApi/GetMembers2Request.cs` |
| `DetectorMemberGetRequest` | `src/AmazonGuardduty/Models/DetectorMemberGetRequest.cs` |
| `GetMembersResponse` | `src/AmazonGuardduty/Models/GetMembersResponse.cs` |
| `GetMembers2Error` | `src/AmazonGuardduty/Errors/GetMembers2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### InviteMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `InviteMembers2(InviteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `InviteMembersResponse`
- **Result**: `Task<ApiResult<InviteMembersResponse, InviteMembers2Error>> InviteMembers2AsResult(InviteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InviteMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InviteMembers2Request` | `src/AmazonGuardduty/Requests/MemberApi/InviteMembers2Request.cs` |
| `DetectorMemberInviteRequest` | `src/AmazonGuardduty/Models/DetectorMemberInviteRequest.cs` |
| `InviteMembersResponse` | `src/AmazonGuardduty/Models/InviteMembersResponse.cs` |
| `InviteMembers2Error` | `src/AmazonGuardduty/Errors/InviteMembers2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `ListMembers2(ListMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `onlyAssociated` ← `OnlyAssociated`
- **Returns**: `ListMembersResponse`
- **Result**: `Task<ApiResult<ListMembersResponse, ListMembers2Error>> ListMembers2AsResult(ListMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMembers2Request` | `src/AmazonGuardduty/Requests/MemberApi/ListMembers2Request.cs` |
| `ListMembersResponse` | `src/AmazonGuardduty/Models/ListMembersResponse.cs` |
| `ListMembers2Error` | `src/AmazonGuardduty/Errors/ListMembers2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### StartMonitoringMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `StartMonitoringMembers2(StartMonitoringMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `StartMonitoringMembersResponse`
- **Result**: `Task<ApiResult<StartMonitoringMembersResponse, StartMonitoringMembers2Error>> StartMonitoringMembers2AsResult(StartMonitoringMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMonitoringMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMonitoringMembers2Request` | `src/AmazonGuardduty/Requests/MemberApi/StartMonitoringMembers2Request.cs` |
| `DetectorMemberStartRequest` | `src/AmazonGuardduty/Models/DetectorMemberStartRequest.cs` |
| `StartMonitoringMembersResponse` | `src/AmazonGuardduty/Models/StartMonitoringMembersResponse.cs` |
| `StartMonitoringMembers2Error` | `src/AmazonGuardduty/Errors/StartMonitoringMembers2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### StopMonitoringMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `StopMonitoringMembers2(StopMonitoringMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `StopMonitoringMembersResponse`
- **Result**: `Task<ApiResult<StopMonitoringMembersResponse, StopMonitoringMembers2Error>> StopMonitoringMembers2AsResult(StopMonitoringMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopMonitoringMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopMonitoringMembers2Request` | `src/AmazonGuardduty/Requests/MemberApi/StopMonitoringMembers2Request.cs` |
| `DetectorMemberStopRequest` | `src/AmazonGuardduty/Models/DetectorMemberStopRequest.cs` |
| `StopMonitoringMembersResponse` | `src/AmazonGuardduty/Models/StopMonitoringMembersResponse.cs` |
| `StopMonitoringMembers2Error` | `src/AmazonGuardduty/Errors/StopMonitoringMembers2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateMemberDetectors2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMemberDetectors2(UpdateMemberDetectors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `UpdateMemberDetectorsResponse`
- **Result**: `Task<ApiResult<UpdateMemberDetectorsResponse, UpdateMemberDetectors2Error>> UpdateMemberDetectors2AsResult(UpdateMemberDetectors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMemberDetectors2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMemberDetectors2Request` | `src/AmazonGuardduty/Requests/MemberApi/UpdateMemberDetectors2Request.cs` |
| `DetectorMemberDetectorUpdateRequest` | `src/AmazonGuardduty/Models/DetectorMemberDetectorUpdateRequest.cs` |
| `UpdateMemberDetectorsResponse` | `src/AmazonGuardduty/Models/UpdateMemberDetectorsResponse.cs` |
| `UpdateMemberDetectors2Error` | `src/AmazonGuardduty/Errors/UpdateMemberDetectors2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

