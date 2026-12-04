using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using XinsiderCom0.Core.ErrorResponse;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models;

namespace XinsiderCom0.Errors;

public sealed class CreateMcpJsonRpcResponseError : ApiError
{
    private readonly Optional<ApiError0XinsiderComMcpApi> _apiError0XinsiderComMcpApiValue;

    private readonly Optional<McpJsonRpcError> _mcpJsonRpcErrorValue;

    private CreateMcpJsonRpcResponseError(Optional<ApiError0XinsiderComMcpApi> apiError0XinsiderComMcpApiValue,
        Optional<McpJsonRpcError> mcpJsonRpcErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiError0XinsiderComMcpApiValue = apiError0XinsiderComMcpApiValue;
        _mcpJsonRpcErrorValue = mcpJsonRpcErrorValue;
    }

    private static CreateMcpJsonRpcResponseError AsApiError0XinsiderComMcpApi(ApiError0XinsiderComMcpApi value) =>
        new(Optional<ApiError0XinsiderComMcpApi>.Some(value), default, default);

    private static CreateMcpJsonRpcResponseError AsMcpJsonRpcError(McpJsonRpcError value) =>
        new(default, Optional<McpJsonRpcError>.Some(value), default);

    private static CreateMcpJsonRpcResponseError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiError0XinsiderComMcpApi([NotNullWhen(true)] out ApiError0XinsiderComMcpApi? value) =>
        _apiError0XinsiderComMcpApiValue.TryGetValue(out value);

    public bool TryGetMcpJsonRpcError([NotNullWhen(true)] out McpJsonRpcError? value) =>
        _mcpJsonRpcErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiError0XinsiderComMcpApi, TResult> onApiError0XinsiderComMcpApi,
        Func<McpJsonRpcError, TResult> onMcpJsonRpcError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiError0XinsiderComMcpApi(
                out var apiError0XinsiderComMcpApiValue) => onApiError0XinsiderComMcpApi(
                apiError0XinsiderComMcpApiValue),
            _ when TryGetMcpJsonRpcError(out var mcpJsonRpcErrorValue) => onMcpJsonRpcError(mcpJsonRpcErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateMcpJsonRpcResponseError)} holds no value.")
        };

    public void Match(Action<ApiError0XinsiderComMcpApi> onApiError0XinsiderComMcpApi,
        Action<McpJsonRpcError> onMcpJsonRpcError,
        Action<RawError> otherwise)
    {
        if (TryGetApiError0XinsiderComMcpApi(out var apiError0XinsiderComMcpApiValue)) onApiError0XinsiderComMcpApi(
            apiError0XinsiderComMcpApiValue);
        else if (TryGetMcpJsonRpcError(out var mcpJsonRpcErrorValue)) onMcpJsonRpcError(mcpJsonRpcErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateMcpJsonRpcResponseError)} holds no value.");
    }

    private static Task<CreateMcpJsonRpcResponseError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<McpJsonRpcError>().As(AsMcpJsonRpcError),
            401 or 402 or 403 or 429 or 500 => response.Json<ApiError0XinsiderComMcpApi>().As(
                AsApiError0XinsiderComMcpApi),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateMcpJsonRpcResponseError> Response { get; } = new(Create);
}
