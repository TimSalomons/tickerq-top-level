using TickerQ.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTickerQ(opt => {});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.UseTickerQ();

app.Run();
