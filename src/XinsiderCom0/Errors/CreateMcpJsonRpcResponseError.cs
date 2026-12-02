using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using XinsiderCom0.Core.ErrorResponse;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models;

namespace XinsiderCom0.Errors;

public sealed class CreateMcpJsonRpcResponseError : ApiError
{
    private readonly Optional<ApiErrorModel> _apiErrorModelValue;

    private readonly Optional<McpJsonRpcError> _mcpJsonRpcErrorValue;

    private CreateMcpJsonRpcResponseError(Optional<ApiErrorModel> apiErrorModelValue,
        Optional<McpJsonRpcError> mcpJsonRpcErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiErrorModelValue = apiErrorModelValue;
        _mcpJsonRpcErrorValue = mcpJsonRpcErrorValue;
    }

    private static CreateMcpJsonRpcResponseError AsApiErrorModel(ApiErrorModel value) =>
        new(Optional<ApiErrorModel>.Some(value), default, default);

    private static CreateMcpJsonRpcResponseError AsMcpJsonRpcError(McpJsonRpcError value) =>
        new(default, Optional<McpJsonRpcError>.Some(value), default);

    private static CreateMcpJsonRpcResponseError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value) =>
        _apiErrorModelValue.TryGetValue(out value);

    public bool TryGetMcpJsonRpcError([NotNullWhen(true)] out McpJsonRpcError? value) =>
        _mcpJsonRpcErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiErrorModel, TResult> onApiErrorModel,
        Func<McpJsonRpcError, TResult> onMcpJsonRpcError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiErrorModel(out var apiErrorModelValue) => onApiErrorModel(apiErrorModelValue),
            _ when TryGetMcpJsonRpcError(out var mcpJsonRpcErrorValue) => onMcpJsonRpcError(mcpJsonRpcErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateMcpJsonRpcResponseError)} holds no value.")
        };

    public void Match(Action<ApiErrorModel> onApiErrorModel,
        Action<McpJsonRpcError> onMcpJsonRpcError,
        Action<RawError> otherwise)
    {
        if (TryGetApiErrorModel(out var apiErrorModelValue)) onApiErrorModel(apiErrorModelValue);
        else if (TryGetMcpJsonRpcError(out var mcpJsonRpcErrorValue)) onMcpJsonRpcError(mcpJsonRpcErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateMcpJsonRpcResponseError)} holds no value.");
    }

    private static Task<CreateMcpJsonRpcResponseError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<McpJsonRpcError>().As(AsMcpJsonRpcError),
            401 or 402 or 403 or 429 or 500 => response.Json<ApiErrorModel>().As(AsApiErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateMcpJsonRpcResponseError> Response { get; } = new(Create);
}
