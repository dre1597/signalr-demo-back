using Microsoft.AspNetCore.SignalR;
using SignalRDemo.Hubs;

namespace SignalRDemo.Services;

public class MarketBroadcastService(IHubContext<MarketHub> hub) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var random = new Random();

        while (!stoppingToken.IsCancellationRequested)
        {
            await hub.Clients.All.SendAsync("TickerUpdate", new
            {
                symbol = "BTCUSDT",
                price = random.Next(100, 200)
            }, stoppingToken);

            await hub.Clients.All.SendAsync("TradeExecuted", new
            {
                symbol = "BTCUSDT",
                price = random.Next(100, 200),
                quantity = random.Next(1, 5)
            }, stoppingToken);

            await hub.Clients.All.SendAsync("OrderBookUpdate", new
            {
                bids = new[] { new { price = random.Next(100, 150), quantity = 10 } },
                asks = new[] { new { price = random.Next(150, 200), quantity = 8 } }
            }, stoppingToken);

            await Task.Delay(1000, stoppingToken);
        }
    }
}