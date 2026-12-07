using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGuardduty.Core.ErrorResponse;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models;

namespace AmazonGuardduty.Errors;

public sealed class ListCustomDetectionRuleOrgConfigurationsError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private ListCustomDetectionRuleOrgConfigurationsError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BadRequestException> badRequestExceptionValue,
        Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _badRequestExceptionValue = badRequestExceptionValue;
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
    }

    private static ListCustomDetectionRuleOrgConfigurationsError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default);

    private static ListCustomDetectionRuleOrgConfigurationsError AsBadRequestException(BadRequestException value) =>
        new(default, Optional<BadRequestException>.Some(value), default, default);

    private static ListCustomDetectionRuleOrgConfigurationsError AsInternalServerErrorException(InternalServerErrorException value) =>
        new(default, default, Optional<InternalServerErrorException>.Some(value), default);

    private static ListCustomDetectionRuleOrgConfigurationsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BadRequestException, TResult> onBadRequestException,
        Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(ListCustomDetectionRuleOrgConfigurationsError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BadRequestException> onBadRequestException,
        Action<InternalServerErrorException> onInternalServerErrorException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(ListCustomDetectionRuleOrgConfigurationsError)} holds no value.");
    }

    private static Task<ListCustomDetectionRuleOrgConfigurationsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListCustomDetectionRuleOrgConfigurationsError> Response { get; } = new(Create);
}
