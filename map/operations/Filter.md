<!-- Generated file — do not edit; regenerated with the SDK. -->

# Filter — operations

Accessor: `client.Filter` · Source: `src/AmazonGuardduty/Api/Filter.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFilter2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFilter2(CreateFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreateFilterResponse`
- **Error**: `ApiException<CreateFilter2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFilter2Request` | `src/AmazonGuardduty/Requests/Filter/CreateFilter2Request.cs` |
| `DetectorFilterRequest` | `src/AmazonGuardduty/Models/DetectorFilterRequest.cs` |
| `CreateFilterResponse` | `src/AmazonGuardduty/Models/CreateFilterResponse.cs` |
| `CreateFilter2Error` | `src/AmazonGuardduty/Errors/CreateFilter2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeleteFilter2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFilter2(DeleteFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `FilterName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteFilter2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFilter2Request` | `src/AmazonGuardduty/Requests/Filter/DeleteFilter2Request.cs` |
| `DeleteFilter2Error` | `src/AmazonGuardduty/Errors/DeleteFilter2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### GetFilter2

- **Auth**: `options.Sigv4`
- **Signature**: `GetFilter2(GetFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `FilterName`
- **Returns**: `GetFilterResponse`
- **Error**: `ApiException<GetFilter2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFilter2Request` | `src/AmazonGuardduty/Requests/Filter/GetFilter2Request.cs` |
| `GetFilterResponse` | `src/AmazonGuardduty/Models/GetFilterResponse.cs` |
| `GetFilter2Error` | `src/AmazonGuardduty/Errors/GetFilter2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListFilters2

- **Auth**: `options.Sigv4`
- **Signature**: `ListFilters2(ListFilters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListFiltersResponse`
- **Error**: `ApiException<ListFilters2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFilters2Request` | `src/AmazonGuardduty/Requests/Filter/ListFilters2Request.cs` |
| `ListFiltersResponse` | `src/AmazonGuardduty/Models/ListFiltersResponse.cs` |
| `ListFilters2Error` | `src/AmazonGuardduty/Errors/ListFilters2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdateFilter2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFilter2(UpdateFilter2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `FilterName`
- **Returns**: `UpdateFilterResponse`
- **Error**: `ApiException<UpdateFilter2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFilter2Request` | `src/AmazonGuardduty/Requests/Filter/UpdateFilter2Request.cs` |
| `DetectorFilterRequestUpdateFilter` | `src/AmazonGuardduty/Models/DetectorFilterRequestUpdateFilter.cs` |
| `UpdateFilterResponse` | `src/AmazonGuardduty/Models/UpdateFilterResponse.cs` |
| `UpdateFilter2Error` | `src/AmazonGuardduty/Errors/UpdateFilter2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

