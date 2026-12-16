<!-- Generated file — do not edit; regenerated with the SDK. -->

# Publishingdestination — operations

Accessor: `client.Publishingdestination` · Source: `src/AmazonGuardduty/Api/Publishingdestination.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePublishingDestination2

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePublishingDestination2(CreatePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Returns**: `CreatePublishingDestinationResponse`
- **Result**: `Task<ApiResult<CreatePublishingDestinationResponse, CreatePublishingDestination2Error>> CreatePublishingDestination2AsResult(CreatePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePublishingDestination2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePublishingDestination2Request` | `src/AmazonGuardduty/Requests/Publishingdestination/CreatePublishingDestination2Request.cs` |
| `DetectorPublishingDestinationRequest` | `src/AmazonGuardduty/Models/DetectorPublishingDestinationRequest.cs` |
| `CreatePublishingDestinationResponse` | `src/AmazonGuardduty/Models/CreatePublishingDestinationResponse.cs` |
| `CreatePublishingDestination2Error` | `src/AmazonGuardduty/Errors/CreatePublishingDestination2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DeletePublishingDestination2

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePublishingDestination2(DeletePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `DestinationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeletePublishingDestination2Error>> DeletePublishingDestination2AsResult(DeletePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePublishingDestination2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePublishingDestination2Request` | `src/AmazonGuardduty/Requests/Publishingdestination/DeletePublishingDestination2Request.cs` |
| `DeletePublishingDestination2Error` | `src/AmazonGuardduty/Errors/DeletePublishingDestination2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### DescribePublishingDestination2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePublishingDestination2(DescribePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `DestinationId`
- **Returns**: `DescribePublishingDestinationResponse`
- **Result**: `Task<ApiResult<DescribePublishingDestinationResponse, DescribePublishingDestination2Error>> DescribePublishingDestination2AsResult(DescribePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePublishingDestination2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePublishingDestination2Request` | `src/AmazonGuardduty/Requests/Publishingdestination/DescribePublishingDestination2Request.cs` |
| `DescribePublishingDestinationResponse` | `src/AmazonGuardduty/Models/DescribePublishingDestinationResponse.cs` |
| `DescribePublishingDestination2Error` | `src/AmazonGuardduty/Errors/DescribePublishingDestination2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### ListPublishingDestinations2

- **Auth**: `options.Sigv4`
- **Signature**: `ListPublishingDestinations2(ListPublishingDestinations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPublishingDestinationsResponse`
- **Result**: `Task<ApiResult<ListPublishingDestinationsResponse, ListPublishingDestinations2Error>> ListPublishingDestinations2AsResult(ListPublishingDestinations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPublishingDestinations2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPublishingDestinations2Request` | `src/AmazonGuardduty/Requests/Publishingdestination/ListPublishingDestinations2Request.cs` |
| `ListPublishingDestinationsResponse` | `src/AmazonGuardduty/Models/ListPublishingDestinationsResponse.cs` |
| `ListPublishingDestinations2Error` | `src/AmazonGuardduty/Errors/ListPublishingDestinations2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

### UpdatePublishingDestination2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePublishingDestination2(UpdatePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DetectorId`, `DestinationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePublishingDestination2Error>> UpdatePublishingDestination2AsResult(UpdatePublishingDestination2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePublishingDestination2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePublishingDestination2Request` | `src/AmazonGuardduty/Requests/Publishingdestination/UpdatePublishingDestination2Request.cs` |
| `DetectorPublishingDestinationRequestUpdatePublishingDestination` | `src/AmazonGuardduty/Models/DetectorPublishingDestinationRequestUpdatePublishingDestination.cs` |
| `UpdatePublishingDestination2Error` | `src/AmazonGuardduty/Errors/UpdatePublishingDestination2Error.cs` |
| `BadRequestException` | `src/AmazonGuardduty/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonGuardduty/Models/InternalServerErrorException.cs` |

