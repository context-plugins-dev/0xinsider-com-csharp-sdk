using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CacheControl>))]
public sealed record CacheControl : OpenStringEnum<CacheControl>
{
    private CacheControl(string value) : base(value)
    {
    }

    public static readonly CacheControl PrivateNoCache = new("private, no-cache");

    public TResult Match<TResult>(Func<TResult> onPrivateNoCache, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PrivateNoCache => onPrivateNoCache(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrivateNoCache, Action<string> otherwise)
    {
        if (this == PrivateNoCache) onPrivateNoCache();
        else otherwise(Value);
    }
}
