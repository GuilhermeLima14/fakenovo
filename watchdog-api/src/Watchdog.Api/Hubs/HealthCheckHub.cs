
using Microsoft.AspNetCore.SignalR;

namespace Watchdog.Api.Hubs;

public sealed class HealthCheckHub : Hub
{
    public async Task GetHealthCheck() =>
        await Clients.All.SendAsync("HealthStatus", "Healthy");
}