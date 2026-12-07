using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGuardduty.Core.ErrorResponse;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models;

namespace AmazonGuardduty.Errors;

public sealed class GetOrganizationStatisticsError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private GetOrganizationStatisticsError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
    }

    private static GetOrganizationStatisticsError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default, default);

    private static GetOrganizationStatisticsError AsInternalServerErrorException(InternalServerErrorException value) =>
        new(default, Optional<InternalServerErrorException>.Some(value), default);

    private static GetOrganizationStatisticsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetOrganizationStatisticsError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<InternalServerErrorException> onInternalServerErrorException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetOrganizationStatisticsError)} holds no value.");
    }

    private static Task<GetOrganizationStatisticsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetOrganizationStatisticsError> Response { get; } = new(Create);
}
