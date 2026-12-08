using ChatClientWithTools.Models;

namespace ChatClientWithTools.Controls;

// Picks the template for each message: a user or assistant bubble, an error, the "thinking" placeholder,
// a tool call, or a card for the tool's result.
public class ChatMessageTemplateSelector : DataTemplateSelector
{
    public DataTemplate UserTemplate { get; set; } = null!;
    public DataTemplate AssistantTemplate { get; set; } = null!;
    public DataTemplate TypingTemplate { get; set; } = null!;
    public DataTemplate ErrorTemplate { get; set; } = null!;
    public DataTemplate ToolCallTemplate { get; set; } = null!;
    public DataTemplate WeatherTemplate { get; set; } = null!;
    public DataTemplate CalculatorTemplate { get; set; } = null!;
    public DataTemplate FileListTemplate { get; set; } = null!;
    public DataTemplate SystemInfoTemplate { get; set; } = null!;
    public DataTemplate TimerTemplate { get; set; } = null!;
    public DataTemplate ToolResultTemplate { get; set; } = null!;

    // The placeholder text that ChatViewModel shows while it waits for a reply.
    public string TypingText { get; set; } = "🤔 Thinking...";

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        var message = (ChatMessage)item;

        if (message.From == Sender.User)
            return UserTemplate;
        if (message.IsError)
            return ErrorTemplate;
        if (message.IsToolCall)
            return ToolCallTemplate;
        if (message.IsToolResult)
        {
            return message.ToolResult switch
            {
                WeatherResult => WeatherTemplate,
                CalculationResult => CalculatorTemplate,
                FileListResult => FileListTemplate,
                SystemInfoResult => SystemInfoTemplate,
                TimerResult => TimerTemplate,
                _ => ToolResultTemplate
            };
        }
        if (message.Text == TypingText)
            return TypingTemplate;

        return AssistantTemplate;
    }
}
