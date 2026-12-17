using System.IO;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SHADOW.Core;

namespace SHADOW;

public partial class MainWindow : Window
{
    private readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(90) };
    private readonly IChatClient _chatClient;
    private readonly AgentOrchestrator _orchestrator;
    private readonly ProviderSettingsStore _settingsStore = new();
    private readonly ConversationHistoryStore _historyStore = new();
    private readonly ObservableCollection<ChatLine> _chatLines = new();
    private readonly List<ChatMessage> _conversation = new();
    private ChatProviderOptions? _providerOptions;
    private CancellationTokenSource? _activeChatCancellation;

    public MainWindow()
    {
        InitializeComponent();

        _chatClient = new OpenAiCompatibleChatClient(_httpClient);
        _providerOptions = _settingsStore.Load();

        var agentRegistry = new AgentRegistry();
        agentRegistry.Register(new ConversationAgent(_chatClient, () => _providerOptions));
        _orchestrator = new AgentOrchestrator(agentRegistry);
        ChatMessagesList.ItemsSource = _chatLines;

        if (_providerOptions is not null)
        {
            ApiBaseUrlBox.Text = _providerOptions.BaseUrl;
            ModelBox.Text = _providerOptions.Model;
            SettingsStatusText.Text = "Provider settings loaded. The saved API key is encrypted for this Windows account.";
            ChatStatusText.Text = $"Provider configured: {_providerOptions.Model}. Send a message to begin.";
        }

        var restoredMessages = _historyStore.Load();
        _conversation.AddRange(restoredMessages);
        foreach (var message in restoredMessages)
            _chatLines.Add(new ChatLine(message.Role.Equals("user", StringComparison.OrdinalIgnoreCase) ? "YOU" : "SHADOW", message.Content));

        if (restoredMessages.Count > 0)
        {
            ChatStatusText.Text = $"Restored {restoredMessages.Count} messages from encrypted local chat history.";
            ChatMessagesList.ScrollIntoView(_chatLines[^1]);
        }
    }

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string page)
            return;

        var isChat = page == "AI Chat";
        var isSettings = page == "Settings";

        OverviewView.Visibility = isChat || isSettings ? Visibility.Collapsed : Visibility.Visible;
        ChatView.Visibility = isChat ? Visibility.Visible : Visibility.Collapsed;
        SettingsView.Visibility = isSettings ? Visibility.Visible : Visibility.Collapsed;

        PageTitle.Text = page == "Overview" ? "Good to see you." : page;
        PageEyebrow.Text = page == "Overview" ? "PERSONAL AI COMMAND CENTER" : "SHADOW WORKSPACE";
        PageSubtitle.Text = page switch
        {
            "Overview" => "Your workspace is ready. Choose a capability to get started.",
            "AI Chat" => "Talk to your configured AI model. Responses arrive as they are generated.",
            "Agents" => "The orchestrator and specialist-agent framework is the next development stage.",
            "Voice Studio" => "Speech input, speech output and wake-word services are planned for this workspace.",
            "Memory" => "Persistent local memory and privacy controls are planned for this workspace.",
            "Computer" => "Desktop actions will use explicit permissions and confirmation gates.",
            "Files & Projects" => "Project browsing and coding workflows are planned for this workspace.",
            "Settings" => "Configure your OpenAI-compatible model provider and local preferences.",
            _ => "SHADOW workspace"
        };

        if (isChat)
        {
            ChatStatusText.Text = _providerOptions is null
                ? "Provider not configured. Open Settings and save your API endpoint, model and key."
                : $"Ready to chat using {_providerOptions.Model}.";
        }
    }

    private async void SendChat_Click(object sender, RoutedEventArgs e) => await SendChatAsync();

    private async void ChatInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Keyboard.Modifiers != ModifierKeys.Shift)
        {
            e.Handled = true;
            await SendChatAsync();
        }
    }

    private void CancelChat_Click(object sender, RoutedEventArgs e) =>
        _activeChatCancellation?.Cancel();

    private async Task SendChatAsync()
    {
        var text = ChatInputBox.Text.Trim();
        if (text.Length == 0 || _activeChatCancellation is not null)
            return;

        if (_providerOptions is null)
        {
            ChatStatusText.Text = "Configure your provider in Settings before sending a message.";
            return;
        }

        ChatInputBox.Clear();
        _chatLines.Add(new ChatLine("YOU", text));
        ChatMessagesList.ScrollIntoView(_chatLines[^1]);

        // Persist the user's turn immediately so cancellation or provider failure
        // cannot silently discard a message that was already shown as sent.
        _conversation.Add(new ChatMessage("user", text));
        var userMessageSaved = TrySaveConversationHistory();

        using var cancellation = new CancellationTokenSource();
        _activeChatCancellation = cancellation;
        SendChatButton.IsEnabled = false;
        CancelChatButton.Visibility = Visibility.Visible;
        var responseIndex = -1;
        var responseText = new System.Text.StringBuilder();

        try
        {
            ChatStatusText.Text = "SHADOW is generating a response…";
            var request = new AgentRequest(text, _conversation.ToArray(), "conversation");

            await foreach (var token in _orchestrator.StreamAsync(request, cancellation.Token))
            {
                responseText.Append(token);
                if (responseIndex < 0)
                {
                    responseIndex = _chatLines.Count;
                    _chatLines.Add(new ChatLine("SHADOW", token));
                }
                else
                {
                    _chatLines[responseIndex] = new ChatLine("SHADOW", responseText.ToString());
                }

                ChatMessagesList.ScrollIntoView(_chatLines[responseIndex]);
            }

            if (responseText.Length == 0)
                throw new InvalidOperationException("The AI provider returned an empty message.");

            _conversation.Add(new ChatMessage("assistant", responseText.ToString()));
            ChatStatusText.Text = TrySaveConversationHistory()
                ? $"Response received from {_providerOptions.Model}. Encrypted history saved."
                : "Response received, but encrypted conversation history could not be saved.";
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            if (responseIndex >= 0)
                _chatLines[responseIndex] = new ChatLine("SYSTEM", "Response cancelled.");
            ChatStatusText.Text = "Generation cancelled. You can send another message.";
        }
        catch (HttpRequestException ex)
        {
            ChatStatusText.Text = $"Network/provider error: {ex.Message}";
            _chatLines.Add(new ChatLine("ERROR", "The provider request failed. Check your connection, API endpoint and provider status."));
        }
        catch (TaskCanceledException)
        {
            ChatStatusText.Text = "The request timed out. You can try again.";
            _chatLines.Add(new ChatLine("ERROR", "The request timed out before a response arrived."));
        }
        catch (InvalidOperationException)
        {
            ChatStatusText.Text = "The provider returned an unexpected or empty response.";
            _chatLines.Add(new ChatLine("ERROR", "The response could not be read. Check that the endpoint supports the chat-completions streaming API."));
        }
        catch (System.Text.Json.JsonException)
        {
            ChatStatusText.Text = "The provider returned an unexpected response.";
            _chatLines.Add(new ChatLine("ERROR", "The response could not be read. Check that the endpoint supports the chat-completions streaming API."));
        }
        finally
        {
            _activeChatCancellation = null;
            SendChatButton.IsEnabled = true;
            CancelChatButton.Visibility = Visibility.Collapsed;
            ChatMessagesList.ScrollIntoView(_chatLines[^1]);
        }
    }

    private void ClearChatHistory_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show(
                "Permanently clear the saved conversation history on this PC?",
                "Clear chat history",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No) != MessageBoxResult.Yes)
            return;

        if (_activeChatCancellation is not null)
        {
            ChatStatusText.Text = "Stop the active response before clearing conversation history.";
            return;
        }

        try
        {
            _historyStore.Clear();
            _conversation.Clear();
            _chatLines.Clear();
            ChatStatusText.Text = "Encrypted local conversation history cleared.";
        }
        catch (IOException)
        {
            ChatStatusText.Text = "Could not clear the local conversation history file.";
        }
        catch (UnauthorizedAccessException)
        {
            ChatStatusText.Text = "Windows denied access to the conversation history file.";
        }
    }

    private bool TrySaveConversationHistory()
    {
        try
        {
            _historyStore.Save(_conversation);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                                   System.Security.Cryptography.CryptographicException)
        {
            return false;
        }
    }

    private async void TestProviderConnection_Click(object sender, RoutedEventArgs e)
    {
        var apiKey = string.IsNullOrWhiteSpace(ApiKeyBox.Password)
            ? _providerOptions?.ApiKey ?? string.Empty
            : ApiKeyBox.Password.Trim();

        try
        {
            var options = new ChatProviderOptions(
                ApiBaseUrlBox.Text.Trim(),
                ModelBox.Text.Trim(),
                apiKey);
            _ = options.GetChatCompletionsUri();

            TestProviderConnectionButton.IsEnabled = false;
            SettingsStatusText.Text = "Testing provider connection with a short request…";
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var request = new ChatRequest(
                options.Model,
                [new ChatMessage("user", "Reply with exactly: OK.")]);
            var response = await _chatClient.SendAsync(request, options, timeout.Token);

            SettingsStatusText.Text = $"Connection successful. Model response: {response.Content}";
        }
        catch (ArgumentException ex)
        {
            SettingsStatusText.Text = ex.Message;
        }
        catch (HttpRequestException ex)
        {
            SettingsStatusText.Text = $"Connection failed: {ex.Message}";
        }
        catch (TaskCanceledException)
        {
            SettingsStatusText.Text = "Connection test timed out after 30 seconds. Check the network and provider status.";
        }
        catch (InvalidOperationException)
        {
            SettingsStatusText.Text = "The provider connected but returned an empty or unsupported response.";
        }
        catch (System.Text.Json.JsonException)
        {
            SettingsStatusText.Text = "The provider returned data that could not be read as a chat response.";
        }
        finally
        {
            TestProviderConnectionButton.IsEnabled = true;
        }
    }

    private void SaveProviderSettings_Click(object sender, RoutedEventArgs e)
    {
        var apiKey = string.IsNullOrWhiteSpace(ApiKeyBox.Password)
            ? _providerOptions?.ApiKey ?? string.Empty
            : ApiKeyBox.Password.Trim();

        try
        {
            var options = new ChatProviderOptions(
                ApiBaseUrlBox.Text.Trim(),
                ModelBox.Text.Trim(),
                apiKey);

            _settingsStore.Save(options);
            _providerOptions = options;
            ApiKeyBox.Clear();
            SettingsStatusText.Text = "Settings saved securely for this Windows account. The API key is encrypted locally.";
            ChatStatusText.Text = $"Provider configured: {options.Model}.";
        }
        catch (ArgumentException ex)
        {
            SettingsStatusText.Text = ex.Message;
        }
        catch (IOException)
        {
            SettingsStatusText.Text = "Could not save encrypted settings. Check Windows account access and try again.";
        }
        catch (UnauthorizedAccessException)
        {
            SettingsStatusText.Text = "Could not save encrypted settings. Check Windows account access and try again.";
        }
        catch (System.Security.Cryptography.CryptographicException)
        {
            SettingsStatusText.Text = "Could not encrypt the API key on this Windows account.";
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _activeChatCancellation?.Cancel();
        _httpClient.Dispose();
        base.OnClosed(e);
    }

    private sealed class ConversationAgent(
        IChatClient chatClient,
        Func<ChatProviderOptions?> getProviderOptions) : IAgent
    {
        public AgentDescriptor Descriptor { get; } = new(
            "conversation",
            "Conversation Agent",
            "Handles general chat using the configured AI model.");

        public bool CanHandle(AgentRequest request) =>
            !string.IsNullOrWhiteSpace(request.Input);

        public async IAsyncEnumerable<string> ExecuteAsync(
            AgentRequest request,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var options = getProviderOptions()
                ?? throw new InvalidOperationException("No AI provider is configured.");

            var messages = request.History
                .Append(new ChatMessage("user", request.Input))
                .ToArray();
            var chatRequest = new ChatRequest(options.Model, messages);

            await foreach (var token in chatClient.StreamAsync(chatRequest, options, cancellationToken))
                yield return token;
        }
    }

    private sealed record ChatLine(string Role, string Content);
}
