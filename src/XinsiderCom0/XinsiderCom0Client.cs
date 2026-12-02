using System.Net.Http;
using XinsiderCom0.Api;
using XinsiderCom0.Core;
using XinsiderCom0.Core.Configuration;
using XinsiderCom0.Core.Logging;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0;

/// <summary>
/// Operations tagged Account across 2 of this provider's published API definitions: 0xinsider-com-openapi.json, 0xinsider-com-openapi.json. Each path carries the servers of the definition it was published in.
/// </summary>
public sealed class XinsiderCom0Client
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public XinsiderCom0Client(HttpClient httpClient, XinsiderCom0ClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "XinsiderCom0Client/1.0.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("XINSIDER_COM0_LOG"),
            "XinsiderCom0Client",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options, _server, _rawClient, urlFactory);
    }

    /// <summary>
    /// Identify the account and credential authenticated for a paid API request.
    /// </summary>
    public Account Account => field ??= new Account(_rawClient, _server, _auth);

    /// <summary>
    /// Polymarket multi-leg combo fills, details, and live counts.
    /// </summary>
    public Combos Combos => field ??= new Combos(_rawClient, _server, _auth);

    /// <summary>
    /// Search across 0xinsider editorial content.
    /// </summary>
    public Content Content => field ??= new Content(_rawClient, _server, _auth);

    /// <summary>
    /// Durable public event replay streams.
    /// </summary>
    public Events Events => field ??= new Events(_rawClient, _server, _auth);

    /// <summary>
    /// Sports and esports games: both sides, schedules, provider status and the Polymarket markets linked to each game.
    /// </summary>
    public Games Games => field ??= new Games(_rawClient, _server, _auth);

    /// <summary>
    /// Deprecated spelling of Suspicious trades; both operations stay live as aliases until their 2027-02-01 sunset (#29351).
    /// </summary>
    public InsiderRadar InsiderRadar => field ??= new InsiderRadar(_rawClient, _server, _auth);

    /// <summary>
    /// Largest current open positions from graded traders (Polymarket-only).
    /// </summary>
    public LargePositions LargePositions => field ??= new LargePositions(_rawClient, _server, _auth);

    /// <summary>
    /// Recent and historical large trades.
    /// </summary>
    public LargeTrades LargeTrades => field ??= new LargeTrades(_rawClient, _server, _auth);

    /// <summary>
    /// Ranked trader discovery and category/strategy leaderboards.
    /// </summary>
    public Leaderboard Leaderboard => field ??= new Leaderboard(_rawClient, _server, _auth);

    /// <summary>
    /// Remote Model Context Protocol transport.
    /// </summary>
    public Mcp Mcp => field ??= new Mcp(_rawClient, _server, _auth);

    /// <summary>
    /// Market search, discovery, snapshots, and sharp-money flow.
    /// </summary>
    public Markets Markets => field ??= new Markets(_rawClient, _server, _auth);

    /// <summary>
    /// Self-serve agent registration: a sandbox key with no account, and the path to live access.
    /// </summary>
    public Onboarding Onboarding => field ??= new Onboarding(_rawClient, _server);

    /// <summary>
    /// One sourced sharp-money call a day: the side profitable wallets are backing, with pre-game odds, the holders, and the track record.
    /// </summary>
    public PickOfTheDayApi PickOfTheDayApi => field ??= new PickOfTheDayApi(_rawClient, _server, _auth);

    /// <summary>
    /// Current prediction-market position snapshots from backend-owned mirrors.
    /// </summary>
    public Positions Positions => field ??= new Positions(_rawClient, _server, _auth);

    /// <summary>
    /// Daily, weekly, monthly, and trader export report snapshots.
    /// </summary>
    public Reports Reports => field ??= new Reports(_rawClient, _server, _auth);

    /// <summary>
    /// Resumable real-time Server-Sent Events stream of live feed envelopes.
    /// </summary>
    public Streaming Streaming => field ??= new Streaming(_rawClient, _server, _auth);

    /// <summary>
    /// Trades whose recorded suspicion score meets the live flag threshold.
    /// </summary>
    public SuspiciousTrades SuspiciousTrades => field ??= new SuspiciousTrades(_rawClient, _server, _auth);

    /// <summary>
    /// Health and operational status checks.
    /// </summary>
    public SystemApi SystemApi => field ??= new SystemApi(_rawClient, _server);

    /// <summary>
    /// Traders, batch lookups, timelines, and export readiness.
    /// </summary>
    public Traders Traders => field ??= new Traders(_rawClient, _server, _auth);

    /// <summary>
    /// Developer API budget and usage introspection.
    /// </summary>
    public UsageApi UsageApi => field ??= new UsageApi(_rawClient, _server, _auth);

    /// <summary>
    /// Signed builder webhook destinations and delivery controls.
    /// </summary>
    public WebhooksApi WebhooksApi => field ??= new WebhooksApi(_rawClient, _server, _auth);
}
