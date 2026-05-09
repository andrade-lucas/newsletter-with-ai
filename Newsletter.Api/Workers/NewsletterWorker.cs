using System;
using Newsletter.Core.Services.Abstractions;

namespace Newsletter.Api.Workers;

public class NewsletterWorker(
    ILogger<NewsletterWorker> logger,
    IServiceScopeFactory serviceScopeFactory
) : BackgroundService
{
    private readonly TimeSpan _scheduleTime = new(8, 0, 0); // 8:00 AM
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Newsletter Worker is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;
            var nextRunTime = GetNextSundayAtEight(now);

            // var delay = nextRunTime - now;
            var delay = TimeSpan.FromSeconds(5); // For testing purposes, run every 10 seconds
            logger.LogInformation("Next newsletter generation scheduled at: {NextRunTime}", nextRunTime);

            try
            {
                await Task.Delay(delay, stoppingToken);

                logger.LogInformation("Starting newsletter generation process at: {CurrentTime}", DateTime.Now);
                
                await DoworkAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // The delay was canceled, likely due to application shutdown
                logger.LogInformation("Newsletter Worker is stopping.");
                break;
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }

    private DateTime GetNextSundayAtEight(DateTime current)
    {
        int daysUntilSunday = ((int)DayOfWeek.Sunday - (int)current.DayOfWeek + 7) % 7;
        DateTime nextSunday = current.Date.AddDays(daysUntilSunday).Add(_scheduleTime);
        if (nextSunday <= current)
            nextSunday = nextSunday.AddDays(7);
            
        return nextSunday;
    }

    private async Task DoworkAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var newsletterService = scope.ServiceProvider.GetRequiredService<INewsletterService>();

        try
        {
            await newsletterService.SendAsync(cancellationToken);
            logger.LogInformation("Newsletter generation and sending completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during newsletter generation and sending.");
        }
    }
}
