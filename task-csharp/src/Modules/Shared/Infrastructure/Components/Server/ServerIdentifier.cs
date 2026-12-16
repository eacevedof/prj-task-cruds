using System.Net;
using System.Net.Sockets;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.Server;

public sealed class ServerIdentifier
{
    public static ServerIdentifier GetInstance() => new();

    public string GetServerName() =>
        Environment.GetEnvironmentVariable("HOSTNAME") ?? Dns.GetHostName();

    public string GetServerIp()
    {
        try
        {
            return Dns.GetHostEntry(Dns.GetHostName()).AddressList
                .FirstOrDefault(address => address.AddressFamily == AddressFamily.InterNetwork)
                ?.ToString() ?? GetServerName();
        }
        catch
        {
            return GetServerName();
        }
    }
}
