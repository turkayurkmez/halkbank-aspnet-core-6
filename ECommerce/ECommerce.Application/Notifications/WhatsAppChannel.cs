using System;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Notifications;

public class WhatsAppChannel(ILogger<WhatsAppChannel> logger) : INotificationChannel
{
    public string Name =>"WhatsApp";

    public async Task SendAsync(string to, string message)
    {
        await Task.CompletedTask;

        logger.LogInformation("[{Channel}] {to} {message} gönderildi",Name, to,message);

    }
}
