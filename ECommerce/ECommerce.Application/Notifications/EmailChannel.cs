using System;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Notifications;

public class EmailChannel(ILogger<EmailChannel> logger) : INotificationChannel
{
    public string Name => "E-posta";

    public async Task SendAsync(string to, string message)
    {
        logger.LogInformation("[{Channel}] {to} {message} gönderildi",Name, to,message);
        await Task.CompletedTask;
    }
}
