
using System.Text;
using System.Text.Json;
using ESM.Application.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ESM.NotificationWorker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _configuration;

    public Worker(
        ILogger<Worker> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"]!,
            Port = int.Parse(_configuration["RabbitMQ:Port"]!),
            UserName = _configuration["RabbitMQ:UserName"]!,
            Password = _configuration["RabbitMQ:Password"]!
        };

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

        var queueName =
            _configuration["RabbitMQ:QueueName"]!;

        await channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, args) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(args.Body.ToArray());

                var studentEvent =
                    JsonSerializer.Deserialize<StudentRegisteredEvent>(json);

                if (studentEvent == null)
                    throw new InvalidOperationException(
                        "Invalid student registration event.");

                _logger.LogInformation(
                    "Welcome email notification for {Name}, Email: {Email}, Student ID: {Id}",
                    studentEvent.FullName,
                    studentEvent.Email,
                    studentEvent.StudentId);

                // Acknowledge after successful processing
                await channel.BasicAckAsync(
                    args.DeliveryTag,
                    multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process student event");

                // Requeue for this basic demonstration.
                await channel.BasicNackAsync(
                    args.DeliveryTag,
                    multiple: false,
                    requeue: true);
            }
        };

        await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        _logger.LogInformation(
            "Notification Worker started. Listening to {Queue}",
            queueName);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }
}
