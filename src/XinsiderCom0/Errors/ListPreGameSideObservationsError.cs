using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using XinsiderCom0.Core.ErrorResponse;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models;

namespace XinsiderCom0.Errors;

public sealed class ListPreGameSideObservationsError : ApiError
{
    private readonly Optional<ApiErrorModel> _apiErrorModelValue;

    private ListPreGameSideObservationsError(Optional<ApiErrorModel> apiErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiErrorModelValue = apiErrorModelValue;
    }

    private static ListPreGameSideObservationsError AsApiErrorModel(ApiErrorModel value) =>
        new(Optional<ApiErrorModel>.Some(value), default);

    private static ListPreGameSideObservationsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value) =>
        _apiErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiErrorModel, TResult> onApiErrorModel, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiErrorModel(out var apiErrorModelValue) => onApiErrorModel(apiErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListPreGameSideObservationsError)} holds no value.")
        };

    public void Match(Action<ApiErrorModel> onApiErrorModel, Action<RawError> otherwise)
    {
        if (TryGetApiErrorModel(out var apiErrorModelValue)) onApiErrorModel(apiErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListPreGameSideObservationsError)} holds no value.");
    }

    private static Task<ListPreGameSideObservationsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 402 or 403 or 408 or 410 or 423 or 429 or 500 or 503 => response.Json<ApiErrorModel>().As(
                AsApiErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListPreGameSideObservationsError> Response { get; } = new(Create);
}
