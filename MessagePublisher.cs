using RabbitMQ.Client;
using System.Text;

namespace RmqApp;

public class MessagePublisher : IAsyncDisposable
{
    private readonly string _hostName;
    private IConnection? _connection;
    private IChannel? _channel;

    public MessagePublisher()
    {
        _hostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost";
    }

    public async Task PublishAsync(string message)
    {
        if (_connection is null || !_connection.IsOpen)
        {
            var factory = new ConnectionFactory { HostName = _hostName };
            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();
            await _channel.QueueDeclareAsync(queue: "hello", durable: false,
                exclusive: false, autoDelete: false, arguments: null);
        }

        var body = Encoding.UTF8.GetBytes(message);
        await _channel!.BasicPublishAsync(exchange: string.Empty,
            routingKey: "hello", body: body);
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null) await _channel.CloseAsync();
        if (_connection is not null) await _connection.CloseAsync();
    }
}
