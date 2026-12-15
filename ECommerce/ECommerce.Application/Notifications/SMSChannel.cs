using System;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Notifications;

public class SMSChannel(ILogger<SMSChannel> logger) : INotificationChannel
{
    public string Name => "SMS";

    public async Task SendAsync(string to, string message)
    {
        logger.LogInformation("[{Channel}] {to} {message} gönderildi", Name, to, message);
        await Task.CompletedTask;
    }
}
