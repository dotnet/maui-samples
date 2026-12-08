---
name: .NET MAUI - Simple Chat Client
description: Minimal chat UI using Microsoft.Extensions.AI and Azure AI Foundry (OpenAI-compatible) with .NET MAUI and MVVM.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: simple-chat-client
---

# SimpleChatClient (MAUI + Microsoft.Extensions.AI)

This minimal .NET Multi-platform App UI (.NET MAUI) sample wires Microsoft.Extensions.AI into a chat UI. You learn how to register an `IChatClient` backed by Azure AI Foundry (OpenAI-compatible) with dependency injection, and drive the chat from an MVVM view model.

![A conversation on Mac Catalyst, and the empty state on iOS, in the light theme on the left and the dark theme on the right](images/chatclient.png)

## What's in the sample

- **Chat client registration**: `Services/HostingExtensions.cs` adds `AddFoundryChatClient()`, which reads environment variables and registers a singleton `IChatClient` backed by `AzureOpenAIClient`. When the endpoint or key is missing, it skips the registration so the app can show setup instructions instead of crashing.
- **App startup**: `MauiProgram.cs` calls `AddFoundryChatClient()` on Windows and Mac Catalyst, and registers `ChatViewModel`.
- **View model**: `ViewModels/ChatViewModel.cs` injects `IChatClient` and exposes `Send` and `SendPrompt` commands with CommunityToolkit.Mvvm. It simulates typing by inserting a temporary "..." assistant message and replacing it with the final response. `IsConfigured` reports whether a chat client was registered.
- **Chat page**: `MainPage.xaml` has a `CollectionView` whose `DataTemplateSelector` picks a user, assistant, typing, or error bubble for each message, and an `EmptyView` with four sample prompts as suggestion cards for a first-run experience.

## Configure the chat client

You need an Azure AI Foundry (or Azure OpenAI) endpoint and API key. See [Set up: retrieve key and endpoint](https://learn.microsoft.com/azure/ai-foundry/openai/chatgpt-quickstart#set-up).

Set these environment variables for your user profile so the app can connect to your Foundry or OpenAI-compatible endpoint:

- `AZURE_OPENAI_ENDPOINT` (required), for example `https://your-endpoint`
- `AZURE_OPENAI_API_KEY` (required)
- `AZURE_OPENAI_MODEL` (optional; defaults to `gpt-4o-mini`)

PowerShell (per-user, persistent):

```powershell
[System.Environment]::SetEnvironmentVariable('AZURE_OPENAI_ENDPOINT','https://your-endpoint','User')
[System.Environment]::SetEnvironmentVariable('AZURE_OPENAI_API_KEY','your-api-key','User')
[System.Environment]::SetEnvironmentVariable('AZURE_OPENAI_MODEL','gpt-4o-mini','User')  # optional
```

Restart your IDE or terminal after you set the variables.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as Visual Studio on Windows, or Xcode on a Mac for Mac Catalyst.
1. Configure the chat client as described in [Configure the chat client](#configure-the-chat-client).
1. Open `src/SimpleChatClient.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build src/SimpleChatClient.csproj -t:Run -f net11.0-windows10.0.19041.0
   ```

   For Mac Catalyst, use `net11.0-maccatalyst`. The project also targets `net11.0-android` and `net11.0-ios`, but it doesn't register a chat client there.

1. Pick a sample prompt or type your own, and press **Send**.

## Notes

- This sample prefers environment variables for desktop development. On iOS and Android no chat client is registered, so the app shows a setup note below the header that explains how to configure it.
- If you change models or endpoints, restart the app after updating environment variables.
- The sample uses the [Microsoft.Extensions.AI](https://www.nuget.org/packages/Microsoft.Extensions.AI), [Microsoft.Extensions.AI.OpenAI](https://www.nuget.org/packages/Microsoft.Extensions.AI.OpenAI), and [Azure.AI.OpenAI](https://www.nuget.org/packages/Azure.AI.OpenAI) NuGet packages, and `CommunityToolkit.Mvvm`.

## Learn more

- [Microsoft.Extensions.AI overview](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai)
- [Azure AI Foundry integration with IChatClient (Aspire)](https://learn.microsoft.com/dotnet/aspire/azureai/azureai-foundry-integration#client-integration)
- [Azure OpenAI / Azure AI Foundry quickstart (environment setup)](https://learn.microsoft.com/azure/ai-foundry/openai/chatgpt-quickstart#set-up)
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)
- [Dependency injection in .NET MAUI](https://learn.microsoft.com/dotnet/maui/fundamentals/dependency-injection)
