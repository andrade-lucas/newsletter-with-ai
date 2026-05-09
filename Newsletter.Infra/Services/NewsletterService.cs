using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newsletter.Core.Agents.Abstractions;
using Newsletter.Core.Enums;
using Newsletter.Core.Models;
using Newsletter.Core.Repositories.Abstractions;
using Newsletter.Core.Services.Abstractions;

namespace Newsletter.Infra.Services;

public class NewsletterService(
    ILogger<NewsletterService> logger,
    IArticleRepository articleRepository,
    [FromKeyedServices(AgentType.TitleGenerator)]IAgent<IEnumerable<Article>, string> titleGeneratorAgent,
    [FromKeyedServices(AgentType.NewsletterGenerator)]IAgent<IEnumerable<Article>, string> newsletterGeneratorAgent,
    ISubscriberRepository subscriberRepository,
    IEmailService emailService
) : INewsletterService
{
    public async Task SendAsync(CancellationToken cancellationToken = default)
    {
        // Recupera os posts da semana
        logger.LogInformation("Recuperando os posts da semana...");
        var posts = await articleRepository.GetFromLastWeekAsync(cancellationToken);

        if (!posts.Any())
        {
            logger.LogInformation("Nenhum post encontrado para a semana.");
            return;
        }

        // Gera um título para a newsletter
        var title = await titleGeneratorAgent.RunAsync(posts, cancellationToken);

        // Gera o conteúdo da newsletter
        var newsletterContent = await newsletterGeneratorAgent.RunAsync(posts, cancellationToken);

        // Recupera os assinantes
        var subscribers = await subscriberRepository.GetAllAsync(cancellationToken);

        List<Task> emailTasks = [];

        // Envia a newsletter para cada assinante
        foreach (var subscriber in subscribers)
        {
            emailTasks.Add(emailService.SendEmailAsync(
                toName: subscriber.Name,
                toEmail: subscriber.Email,
                subject: title,
                body: newsletterContent,
                cancellationToken: cancellationToken));
        }
        await Task.WhenAll(emailTasks);
    }
}
