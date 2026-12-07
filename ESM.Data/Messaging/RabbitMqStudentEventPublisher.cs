
using System.Text.Json;
using ESM.Application.Events;
using ESM.Application.Interfaces;
using RabbitMQ.Client;

namespace ESM.Data.Messaging;

public class RabbitMqStudentEventPublisher :
    IStudentEventPublisher, IAsyncDisposable
{
    private const string ExchangeName = "esm.events";
    private const string QueueName = "student.registered";
    private const string RoutingKey = "student.registered";

    private readonly ConnectionFactory _factory;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqStudentEventPublisher()
    {
        _factory = new ConnectionFactory
        {
            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest",
            ClientProvidedName = "ESM.StudentPublisher"
        };
    }

    private async Task InitializeAsync()
    {
        if (_channel != null && _channel.IsOpen)
            return;

        _connection ??= await _factory.CreateConnectionAsync();

        _channel = await _connection.CreateChannelAsync();

        await _channel.ExchangeDeclareAsync(
            ExchangeName,
            ExchangeType.Direct,
            durable: true);

        await _channel.QueueDeclareAsync(
            QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        await _channel.QueueBindAsync(
            QueueName,
            ExchangeName,
            RoutingKey);
    }

    public async Task PublishStudentRegisteredAsync(
        StudentRegisteredEvent studentEvent)
    {
        await _lock.WaitAsync();

        try
        {
            await InitializeAsync();

            var json = JsonSerializer.Serialize(studentEvent);
            var body = System.Text.Encoding.UTF8.GetBytes(json);

            var properties = new BasicProperties
            {
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent
            };

            await _channel!.BasicPublishAsync(
                ExchangeName,
                RoutingKey,
                mandatory: true,
                basicProperties: properties,
                body: body);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel != null)
            await _channel.DisposeAsync();

        if (_connection != null)
            await _connection.DisposeAsync();

        _lock.Dispose();
    }
}
