using System.IO;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SHADOW.Core;

namespace SHADOW;

public partial class MainWindow : Window
{
    private readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(90) };
    private readonly IChatClient _chatClient;
    private readonly ProviderSettingsStore _settingsStore = new();
    private readonly ObservableCollection<ChatLine> _chatLines = new();
    private readonly List<ChatMessage> _conversation = new();
    private ChatProviderOptions? _providerOptions;

    public MainWindow()
    {
        InitializeComponent();

        _chatClient = new OpenAiCompatibleChatClient(_httpClient);
        _providerOptions = _settingsStore.Load();
        ChatMessagesList.ItemsSource = _chatLines;

        if (_providerOptions is not null)
        {
            ApiBaseUrlBox.Text = _providerOptions.BaseUrl;
            ModelBox.Text = _providerOptions.Model;
            SettingsStatusText.Text = "Provider settings loaded. The saved API key is encrypted for this Windows account.";
            ChatStatusText.Text = $"Provider configured: {_providerOptions.Model}. Send a message to begin.";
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
            "AI Chat" => "Talk to your configured AI model. Your conversation stays in this session.",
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

    private async void SendChat_Click(object sender, RoutedEventArgs e)
    {
        await SendChatAsync();
    }

    private async void ChatInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Keyboard.Modifiers != ModifierKeys.Shift)
        {
            e.Handled = true;
            await SendChatAsync();
        }
    }

    private async Task SendChatAsync()
    {
        var text = ChatInputBox.Text.Trim();
        if (text.Length == 0)
            return;

        if (_providerOptions is null)
        {
            ChatStatusText.Text = "Configure your provider in Settings before sending a message.";
            return;
        }

        ChatInputBox.Clear();
        _conversation.Add(new ChatMessage("user", text));
        _chatLines.Add(new ChatLine("YOU", text));
        ChatMessagesList.ScrollIntoView(_chatLines[^1]);
        ChatStatusText.Text = "SHADOW is waiting for the model response…";

        try
        {
            var request = new ChatRequest(_providerOptions.Model, _conversation.ToArray());
            var response = await _chatClient.SendAsync(request, _providerOptions);
            _conversation.Add(new ChatMessage("assistant", response.Content));
            _chatLines.Add(new ChatLine("SHADOW", response.Content));
            ChatMessagesList.ScrollIntoView(_chatLines[^1]);
            ChatStatusText.Text = $"Response received from {response.Model}.";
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
            ChatStatusText.Text = "The provider returned an unexpected response.";
            _chatLines.Add(new ChatLine("ERROR", "The response could not be read. Check that the endpoint supports the chat-completions API."));
        }
        catch (System.Text.Json.JsonException)
        {
            ChatStatusText.Text = "The provider returned an unexpected response.";
            _chatLines.Add(new ChatLine("ERROR", "The response could not be read. Check that the endpoint supports the chat-completions API."));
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
        _httpClient.Dispose();
        base.OnClosed(e);
    }

    private sealed record ChatLine(string Role, string Content);
}
