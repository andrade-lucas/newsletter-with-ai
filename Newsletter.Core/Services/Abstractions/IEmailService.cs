using System;

namespace Newsletter.Core.Services.Abstractions;

public interface IEmailService
{
    Task SendEmailAsync(string toName, string toEmail, string subject, string body, CancellationToken cancellationToken = default);
}
