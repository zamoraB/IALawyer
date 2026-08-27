using Anthropic.SDK;
using Anthropic.SDK.Messaging;
using AsistenteJuridico.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AsistenteJuridico.Services.LLM;

public class ClaudeProvider : ILLMProvider
{
    private readonly AnthropicClient _client;
    private readonly string _model;
    private readonly ILogger<ClaudeProvider> _logger;
    private readonly string _systemPrompt;

    public string ModelName => _model;

    public ClaudeProvider(IConfiguration config, ILogger<ClaudeProvider> logger)
    {
        _logger = logger;
        var apiKey = config["Claude:ApiKey"]
            ?? throw new InvalidOperationException("Claude:ApiKey is not configured.");
        _model  = config["Claude:Model"] ?? "claude-sonnet-4-6";
        var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(300) };
        _client = new AnthropicClient(apiKey, httpClient);
        _systemPrompt = PromptLoader.Load();
    }

    public async Task<string> AskAsync(
        string caseText,
        string context,
        CancellationToken cancellationToken = default)
    {
        var userContent = $"""
            CASO DEL CLIENTE:
            {caseText}

            {context}
            """;

        var messages = new List<Message>
        {
            new(RoleType.User, userContent)
        };

        var parameters = new MessageParameters
        {
            Model         = _model,
            MaxTokens     = 4096,
            Temperature   = 0.2m,
            Stream        = false,
            SystemMessage = _systemPrompt,
            Messages      = messages
        };

        try
        {
            var result = await _client.Messages.GetClaudeMessageAsync(parameters, cancellationToken);
            return result.Message.ToString() ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Claude API call failed");
            throw;
        }
    }
}
