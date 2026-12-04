using XinsiderCom0.Servers;

namespace XinsiderCom0;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public AuthServerOptions AuthServer { get; set; } = new();
}
