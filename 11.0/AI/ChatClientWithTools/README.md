---
name: .NET MAUI - Chat Client with Tools
description: Chat UI demonstrating Microsoft.Extensions.AI function calling (tools) with weather (geocode + current), calculator, file listing, system info, and timers.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: chat-client-with-tools
---

# ChatClientWithTools (MAUI + Microsoft.Extensions.AI Tools)

This .NET Multi-platform App UI (.NET MAUI) sample shows how to enhance a large language model (LLM) chat with function calling through `Microsoft.Extensions.AI`. Tools improve the reliability and repeatability of responses, and let the LLM answer queries it otherwise couldn't.

![A weather tool call on Mac Catalyst, and the empty state on iOS, in the light theme on the left and the dark theme on the right](images/chatclientwithtools.png)

## What's in the sample

The app supplies a set of `AIFunction` tools to `IChatClient` through `ChatOptions.Tools`. Each tool subclasses `AIFunction` and overrides `Name`, `Description`, `JsonSchema`, and `InvokeCoreAsync`, returning a serializable object for binding. The strongly described JSON schemas help the LLM pick the right arguments.

- **Weather** (`WeatherTool`, `get_weather`): Current conditions for a location. It resolves the location to coordinates with a direct geocoding API first, then queries the weather by latitude and longitude, with a mock fallback and a note.
- **Calculator** (`CalculatorTool`, `calculate`): Evaluates arithmetic and percentages. It sanitizes the expression and returns a formatted result.
- **File operations** (`FileOperationsTool`, `list_files`): Lists files and folders in a common or given path. It limits the count and resolves shortcuts such as Documents, Desktop, and Downloads.
- **System info** (`SystemInfoTool`, `get_system_info`): Battery, storage, memory, and device info. It uses safe simulated values on unsupported platforms.
- **Timer** (`TimerTool`, `set_timer`): Creates a one-shot timer with a title. It keeps timers in memory and prints completion to the console.

## Key files

- `Services/HostingExtensions.cs`: Registers `IChatClient` (`AzureOpenAIClient` under the hood) and all tool singletons.
- `Services/Tools/*.cs`: Tool implementations, as plain `AIFunction` subclasses with no custom base abstraction, to keep things clear.
- `ViewModels/ChatViewModel.cs`: Collects tools and invokes `_chatClient.GetResponseAsync`, passing `ChatOptions.Tools`, then turns the function calls and results in the response into tool messages.
- `Models/ChatMessage.cs`: Chat and tool result model with typed helper accessors and UI flags.
- `MainPage.xaml`: Chat layout, a `DataTemplateSelector` that picks a bubble, tool call chip, or rich card per tool result, `EmptyView` sample prompts, and a **Clear** button in the header that resets to the `EmptyView`.

## Sample prompts

Try:

- "What's the weather in Seattle, Washington?"
- "Calculate 15% tip on $47.50"
- "List the files in my Documents folder"
- "Show me current battery level and available storage"
- "Set a 5-minute timer for my coffee break"
- "What's 25 * 18 + 150?"
- "Check the weather in Tokyo and London"

## Architecture highlights

### Tool invocation flow

1. User sends natural language input.
2. `ChatViewModel` builds `ChatOptions` with the registered tool objects.
3. `IChatClient` (Microsoft.Extensions.AI) decides if any tools should be invoked and executes them, passing JSON arguments that conform to each tool's declared schema.
4. Tool result objects surface in the response as `FunctionCallContent` and `FunctionResultContent`. `ChatViewModel` turns them into tool call and tool result messages, which are bound to specialized UI cards.
5. UI shows structured cards or plain text depending on `ChatMessage` flags.

### Reliability and fallback

- Weather: If the geocode or weather fetch fails (or there's no API key), it returns deterministic mock data with a short annotation so the user knows it's simulated.
- System info and battery: Returns simulated ranges on unsupported platforms so the UI still illustrates the concept.
- File listing: Restricts to user directories and caps entries to prevent large payloads.

### UI features

- `EmptyView` with categorized starter prompts (Weather, Calculator, Files, System Info, Timers).
- Rich result cards, with a Fluent Emoji per tool and weather condition.
- A **Clear** button in the header to wipe conversation state quickly (teaching scenario friendly).
- Auto-scroll to the latest message.

## Configure the chat client

You need:

- An Azure AI Foundry (or Azure OpenAI) endpoint and API key, for a model that supports tools (function calling).
- Optional: An OpenWeatherMap API key for real weather. Otherwise, the app uses mock data.

Set these environment variables for your user account (PowerShell examples):

```powershell
[System.Environment]::SetEnvironmentVariable('AZURE_OPENAI_ENDPOINT','https://your-endpoint','User')
[System.Environment]::SetEnvironmentVariable('AZURE_OPENAI_API_KEY','your-api-key','User')
[System.Environment]::SetEnvironmentVariable('AZURE_OPENAI_MODEL','gpt-4o-mini','User')  # optional
[System.Environment]::SetEnvironmentVariable('WEATHER_API_KEY','your-openweather-key','User') # optional
```

Restart your IDE or terminal so the process sees the new values.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as Visual Studio on Windows, or Xcode on a Mac for Mac Catalyst.
1. Configure the chat client as described in [Configure the chat client](#configure-the-chat-client).
1. Open `src/ChatClientWithTools.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build src/ChatClientWithTools.csproj -t:Run -f net11.0-windows10.0.19041.0
   ```

   For Mac Catalyst, use `net11.0-maccatalyst`. The project also targets `net11.0-android` and `net11.0-ios`, but it doesn't register a chat client there.

1. Use a sample prompt or type your own. Use **Clear** in the header to reset and revisit the instructional prompt list.

## Notes

- Requires a model that supports tool (function) calling. Adjust `AZURE_OPENAI_MODEL` as needed.
- The chat client is registered on Windows and Mac Catalyst only. On iOS and Android, or when the environment variables are missing, the app shows a setup note below the header that explains how to configure it.
- Weather and other external APIs may rate limit; mock fallbacks keep the UX consistent.
- Timers are in-memory only (lost on app exit) and currently surface completion through a console log.
- File operations are intentionally conservative; expand them with care for security.
- This sample emphasizes pedagogy over exhaustive production hardening.
- If you want a lighter starting point without tools, see the [SimpleChatClient](../ChatClient) sample.

## Learn more

- [Microsoft.Extensions.AI overview](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai)
- [Azure AI Foundry OpenAI quickstart (environment setup)](https://learn.microsoft.com/azure/ai-foundry/openai/chatgpt-quickstart#set-up)
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)
- [AI tool calling](https://learn.microsoft.com/dotnet/ai/conceptual/calling-tools)
