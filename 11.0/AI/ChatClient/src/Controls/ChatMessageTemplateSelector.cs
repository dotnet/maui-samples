using SimpleChatClient.Models;

namespace SimpleChatClient.Controls;

// Picks the bubble for each message: the user's, the assistant's, an error, or the "typing" placeholder.
public class ChatMessageTemplateSelector : DataTemplateSelector
{
    public DataTemplate UserTemplate { get; set; } = null!;
    public DataTemplate AssistantTemplate { get; set; } = null!;
    public DataTemplate TypingTemplate { get; set; } = null!;
    public DataTemplate ErrorTemplate { get; set; } = null!;

    // The placeholder text that ChatViewModel shows while it waits for a reply.
    public string TypingText { get; set; } = "...";

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        var message = (ChatMessage)item;

        if (message.From == Sender.User)
            return UserTemplate;
        if (message.Text == TypingText)
            return TypingTemplate;
        if (message.Text.StartsWith("Error:", StringComparison.Ordinal))
            return ErrorTemplate;

        return AssistantTemplate;
    }
}
