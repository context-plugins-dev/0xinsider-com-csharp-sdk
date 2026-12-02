using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// MCP method to invoke.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Method>))]
public sealed record Method : OpenStringEnum<Method>
{
    private Method(string value) : base(value)
    {
    }

    public static readonly Method Initialize = new("initialize");

    public static readonly Method NotificationsInitialized = new("notifications/initialized");

    public static readonly Method NotificationsCancelled = new("notifications/cancelled");

    public static readonly Method Ping = new("ping");

    public static readonly Method ToolsList = new("tools/list");

    public static readonly Method ToolsCall = new("tools/call");

    public TResult Match<TResult>(Func<TResult> onInitialize,
        Func<TResult> onNotificationsInitialized,
        Func<TResult> onNotificationsCancelled,
        Func<TResult> onPing,
        Func<TResult> onToolsList,
        Func<TResult> onToolsCall,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initialize => onInitialize(),
            _ when this == NotificationsInitialized => onNotificationsInitialized(),
            _ when this == NotificationsCancelled => onNotificationsCancelled(),
            _ when this == Ping => onPing(),
            _ when this == ToolsList => onToolsList(),
            _ when this == ToolsCall => onToolsCall(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitialize,
        Action onNotificationsInitialized,
        Action onNotificationsCancelled,
        Action onPing,
        Action onToolsList,
        Action onToolsCall,
        Action<string> otherwise)
    {
        if (this == Initialize) onInitialize();
        else if (this == NotificationsInitialized) onNotificationsInitialized();
        else if (this == NotificationsCancelled) onNotificationsCancelled();
        else if (this == Ping) onPing();
        else if (this == ToolsList) onToolsList();
        else if (this == ToolsCall) onToolsCall();
        else otherwise(Value);
    }
}
