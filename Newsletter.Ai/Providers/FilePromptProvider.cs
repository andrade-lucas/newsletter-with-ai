using System;
using Newsletter.Ai.Providers.Abstractions;

namespace Newsletter.Ai.Providers;

public class FilePromptProvider : IPromptProvider
{
    public async Task<string> GetPromptAsync(string agentName, CancellationToken cancellationToken = default)
    {
        var assembly = typeof(FilePromptProvider).Assembly;
        var resourceName = $"Newsletter.Ai.Prompts.{agentName}.md";
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
            throw new FileNotFoundException($"Prompt for agente {agentName} not found: {resourceName}");
        
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync(cancellationToken);
    }
}
