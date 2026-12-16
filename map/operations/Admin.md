<!-- Generated file — do not edit; regenerated with the SDK. -->

# Admin — operations

Accessor: `client.Admin` · Source: `src/AmazonGuardduty/Api/Admin.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeOrganizationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrganizationConfiguration(DescribeOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeOrganizationConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeOrganizationConfigurationResponse, DescribeOrganizationConfigurationError>> DescribeOrganizationConfigurationAsResult(DescribeOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeOrganizationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOrganizationConfigurationRequest` | `src/AmazonGuardduty/Requests/Admin/DescribeOrganizationConfigurationRequest.cs` |
| `DescribeOrganizationConfigurationResponse` | `src/AmazonGuardduty/Models/DescribeOrganizationConfigurationResponse.cs` |
| `DescribeOrganizationConfigurationError` | `src/AmazonGuardduty/Errors/DescribeOrganizationConfigurationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DisableOrganizationAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DisableOrganizationAdminAccount(DisableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisableOrganizationAdminAccountError>> DisableOrganizationAdminAccountAsResult(DisableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableOrganizationAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableOrganizationAdminAccountRequest` | `src/AmazonGuardduty/Requests/Admin/DisableOrganizationAdminAccountRequest.cs` |
| `AdminDisableRequest` | `src/AmazonGuardduty/Models/AdminDisableRequest.cs` |
| `DisableOrganizationAdminAccountError` | `src/AmazonGuardduty/Errors/DisableOrganizationAdminAccountError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### EnableOrganizationAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `EnableOrganizationAdminAccount(EnableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, EnableOrganizationAdminAccountError>> EnableOrganizationAdminAccountAsResult(EnableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableOrganizationAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableOrganizationAdminAccountRequest` | `src/AmazonGuardduty/Requests/Admin/EnableOrganizationAdminAccountRequest.cs` |
| `AdminEnableRequest` | `src/AmazonGuardduty/Models/AdminEnableRequest.cs` |
| `EnableOrganizationAdminAccountError` | `src/AmazonGuardduty/Errors/EnableOrganizationAdminAccountError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListOrganizationAdminAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `ListOrganizationAdminAccounts(ListOrganizationAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListOrganizationAdminAccountsResponse`
- **Result**: `Task<ApiResult<ListOrganizationAdminAccountsResponse, ListOrganizationAdminAccountsError>> ListOrganizationAdminAccountsAsResult(ListOrganizationAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOrganizationAdminAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOrganizationAdminAccountsRequest` | `src/AmazonGuardduty/Requests/Admin/ListOrganizationAdminAccountsRequest.cs` |
| `ListOrganizationAdminAccountsResponse` | `src/AmazonGuardduty/Models/ListOrganizationAdminAccountsResponse.cs` |
| `ListOrganizationAdminAccountsError` | `src/AmazonGuardduty/Errors/ListOrganizationAdminAccountsError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateOrganizationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOrganizationConfiguration(UpdateOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateOrganizationConfigurationError>> UpdateOrganizationConfigurationAsResult(UpdateOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateOrganizationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOrganizationConfigurationRequest` | `src/AmazonGuardduty/Requests/Admin/UpdateOrganizationConfigurationRequest.cs` |
| `DetectorAdminRequest` | `src/AmazonGuardduty/Models/DetectorAdminRequest.cs` |
| `UpdateOrganizationConfigurationError` | `src/AmazonGuardduty/Errors/UpdateOrganizationConfigurationError.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

