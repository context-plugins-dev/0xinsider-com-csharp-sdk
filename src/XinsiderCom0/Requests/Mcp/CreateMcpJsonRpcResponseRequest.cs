using XinsiderCom0.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Mcp;

/// <summary>
/// The inputs of the CreateMcpJsonRpcResponse operation.
/// </summary>
public sealed record CreateMcpJsonRpcResponseRequest
{
    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Session ID minted by the server on initialize; echoed on every subsequent request.
    /// </summary>
    public string? McpSessionId { get; init; }

    /// <summary>
    /// The negotiated MCP protocol revision, sent on every request after initialize (MCP Streamable HTTP transport). Accepted values: 2025-11-25, 2025-06-18, 2025-03-26, 2024-11-05. Any other value answers HTTP 400 with JSON-RPC error -32600. Absent, the request is served as 2025-03-26.
    /// </summary>
    public McpProtocolVersion? McpProtocolVersion { get; init; }

    /// <summary>
    /// MCP JSON-RPC 2.0 request or notification envelope. Omit id for supported notifications.
    /// </summary>
    public required ApiV1McpRequest Body { get; init; }
}
