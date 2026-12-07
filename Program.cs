using RmqApp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<MessagePublisher>();
builder.Services.AddHostedService<RabbitMqConsumerService>();

var app = builder.Build();

app.MapGet("/", () => "RabbitMQ Producer & Consumer App is running");

app.MapPost("/send", async (MessagePublisher publisher, string text) =>
{
    await publisher.PublishAsync(text);
    return Results.Ok($"Сообщение отправлено: {text}");
});

app.Run();
