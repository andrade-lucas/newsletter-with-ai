using System;
using Microsoft.Extensions.Logging;
using Newsletter.Core.Services.Abstractions;

namespace Newsletter.Infra.Services;

public class EmailService(ILogger<EmailService> logger) : IEmailService
{
    public async Task SendEmailAsync(string toName, string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        await Task.Delay(150, cancellationToken);

        logger.LogInformation($"Email sent to {toName} <{toEmail}> with subject '{subject}'");
    }
}
