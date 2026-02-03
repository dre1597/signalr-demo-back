using SignalRDemo.Hubs;
using SignalRDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOpenApi()
    .AddSignalR()
    .AddMessagePackProtocol();

builder.Services.AddHostedService<MarketBroadcastService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .SetIsOriginAllowed(_ => true));
});

var app = builder.Build();


app.UseCors();

app.MapHub<MarketHub>("/market-hub");

await app.RunAsync();
