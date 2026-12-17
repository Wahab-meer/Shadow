using System.Windows;

namespace SHADOW;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ShowPage(string title, string subtitle)
    {
        PageTitle.Text = title;
        PageSubtitle.Text = subtitle;
        PageEyebrow.Text = "SHADOW WORKSPACE";
    }

    private void Home_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Welcome back.", "Your voice-first assistant is taking shape.");

    private void Conversation_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Conversation", "The chat and voice runtime will appear here when connected.");

    private void Character_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Character", "Character identity, voice and personality settings are planned.");

    private void Memory_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Memory", "User-controlled memory and encrypted local storage are planned.");

    private void Skills_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Skills", "Skills will be registered only when their real actions and tests exist.");

    private void Settings_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Settings", "Provider, language, microphone and privacy settings are planned.");
}
