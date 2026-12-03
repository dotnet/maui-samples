using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ChatClientWithTools.Models;
using ChatClientWithTools.Services.Tools;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using UiChatMessage = ChatClientWithTools.Models.ChatMessage;

namespace ChatClientWithTools.ViewModels;

public partial class ChatViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    private string _inputText = string.Empty;

    [ObservableProperty]
    private bool _isProcessing = false;

    public ObservableCollection<UiChatMessage> Messages { get; } = new();

    private readonly IChatClient? _chatClient;
    private readonly ILogger<ChatViewModel> _logger;
    private readonly IServiceProvider _serviceProvider;

    // The chat client is only registered on Windows and Mac Catalyst, when the environment variables are set
    // (see MauiProgram.cs). Without one, the page shows setup instructions instead of crashing.
    public ChatViewModel(ILogger<ChatViewModel> logger, IServiceProvider serviceProvider, IChatClient? chatClient = null)
    {
        _chatClient = chatClient;
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public bool IsConfigured => _chatClient is not null;

    [RelayCommand(CanExecute = nameof(CanSend))]
    private async Task Send()
    {
        var text = InputText?.Trim();
        if (string.IsNullOrEmpty(text) || IsProcessing) return;

        IsProcessing = true;

        try
        {
            // Add the user's message
            var userMessage = new UiChatMessage
            {
                From = Sender.User,
                Text = text,
                Type = MessageType.Text
            };
            Messages.Add(userMessage);


            // Clear input
            InputText = string.Empty;

            // Add a placeholder assistant message 
            var placeholder = new UiChatMessage
            {
                From = Sender.Assistant,
                Text = "🤔 Thinking...",
                Type = MessageType.Text
            };
            Messages.Add(placeholder);
            var placeholderIndex = Messages.IndexOf(placeholder);

            // Call AI and update the placeholder with assistant response
            try
            {
                if (_chatClient is null)
                    throw new InvalidOperationException("No chat client is configured. See the setup note above.");

                // Include tools in the chat options
                var chatOptions = new ChatOptions
                {
                    Tools = await GetAvailableToolsAsync()
                };

                var response = await _chatClient.GetResponseAsync(text, chatOptions);
                var reply = response?.Messages?.LastOrDefault()?.Text ?? "(no response)";

                if (placeholderIndex >= 0 && placeholderIndex < Messages.Count)
                {
                    // Show the tools the model called, and their results, above the reply
                    foreach (var toolMessage in GetToolMessages(response))
                    {
                        Messages.Insert(placeholderIndex++, toolMessage);
                    }

                    Messages[placeholderIndex] = new UiChatMessage { From = Sender.Assistant, Text = reply };
                }
                else
                {
                    Messages.Add(new UiChatMessage { From = Sender.Assistant, Text = reply });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during chat completion");
                var errorMessage = $"Error: {ex.Message}";

                if (placeholderIndex >= 0 && placeholderIndex < Messages.Count)
                {
                    Messages[placeholderIndex] = new UiChatMessage
                    {
                        From = Sender.Assistant,
                        Text = errorMessage,
                        IsError = true
                    };
                }
                else
                {
                    Messages.Add(new UiChatMessage
                    {
                        From = Sender.Assistant,
                        Text = errorMessage,
                        IsError = true
                    });
                }
            }
        }
        finally
        {
            IsProcessing = false;
        }
    }

    [RelayCommand]
    private async Task SendPrompt(string? prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt) || IsProcessing)
            return;

        InputText = prompt.Trim();
        if (CanSend())
        {
            await Send();
        }
    }

    [RelayCommand]
    private void ClearChat()
    {
        Messages.Clear();
    }

    private Task<IList<AITool>> GetAvailableToolsAsync()
    {
        var tools = new List<AITool>();

        try
        {
            // Get all registered tools from DI
            tools.Add(_serviceProvider.GetRequiredService<CalculatorTool>());
            tools.Add(_serviceProvider.GetRequiredService<WeatherTool>());
            tools.Add(_serviceProvider.GetRequiredService<FileOperationsTool>());
            tools.Add(_serviceProvider.GetRequiredService<SystemInfoTool>());
            tools.Add(_serviceProvider.GetRequiredService<TimerTool>());

            _logger.LogDebug("Retrieved {ToolCount} tools for chat completion", tools.Count);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error retrieving tools for chat completion");
        }

        return Task.FromResult<IList<AITool>>(tools);
    }

    // UseFunctionInvocation runs the tools; the function calls and results it adds to the response
    // become ToolCall and ToolResult messages that the page shows as tool chips and result cards.
    private static List<UiChatMessage> GetToolMessages(ChatResponse? response)
    {
        var toolMessages = new List<UiChatMessage>();
        var toolNames = new Dictionary<string, string>();

        foreach (var content in response?.Messages.SelectMany(m => m.Contents) ?? [])
        {
            if (content is FunctionCallContent call)
            {
                toolNames[call.CallId] = call.Name;
                toolMessages.Add(new UiChatMessage
                {
                    From = Sender.Assistant,
                    Type = MessageType.ToolCall,
                    ToolName = call.Name,
                    Text = string.Join(", ", call.Arguments?.Select(a => $"{a.Key}: {a.Value}") ?? [])
                });
            }
            else if (content is FunctionResultContent result)
            {
                toolMessages.Add(new UiChatMessage
                {
                    From = Sender.Assistant,
                    Type = MessageType.ToolResult,
                    ToolName = toolNames.GetValueOrDefault(result.CallId),
                    ToolResult = result.Result,
                    Text = result.Result?.ToString() ?? string.Empty
                });
            }
        }

        return toolMessages;
    }

    private bool CanSend() => !string.IsNullOrWhiteSpace(InputText) && !IsProcessing;
}