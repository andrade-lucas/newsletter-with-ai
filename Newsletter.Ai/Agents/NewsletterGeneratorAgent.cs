using System;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newsletter.Ai.Models;
using Newsletter.Ai.Providers.Abstractions;
using Newsletter.Core;
using Newsletter.Core.Agents.Abstractions;
using Newsletter.Core.Enums;
using Newsletter.Core.Models;
using OpenAI;
using OpenAI.Chat;

namespace Newsletter.Ai.Agents;

public class NewsletterGeneratorAgent(
    ILogger<NewsletterGeneratorAgent> logger,
    [FromKeyedServices(PromptProvider.File)]IPromptProvider promptProvider
) : IAgent<IEnumerable<Article>, string>
{
    private const string AgentName = "NewsletterGeneratorAgent";
    private const string Prompt = "Gere um conteúdo de newsletter com base neste JSON: ";
    private const float Temperature = 0.7f;
    
    public async Task<string> RunAsync(IEnumerable<Article> data, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Generating newsletter content...");

        var client = new OpenAIClient(Configuration.OpenAi.ApiKey);
        var instructions = await promptProvider.GetPromptAsync(AgentName, cancellationToken);

        var agent = client.GetChatClient(AiModels.Gpt4OMini)
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = AgentName,
                Description = "Agente especialista em gerar conteúdo de newsletter via e-mail.",
                ChatOptions = new ChatOptions
                {
                    ModelId = AiModels.Gpt4OMini,
                    Temperature = Temperature,
                    Instructions = instructions
                },
            });

        var prompt = $"{Prompt} {JsonSerializer.Serialize(data)}";
        var response = await agent.RunAsync<string>(prompt, cancellationToken: cancellationToken);
        
        logger.LogInformation("Newsletter content generated successfully.");
        logger.LogInformation("-------");
        logger.LogInformation(response.Result);
        logger.LogInformation("-------");

        return response.Result;
    }
}
