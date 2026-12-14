using System.Windows;
using System.Windows.Controls;

namespace SHADOW;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string page)
            return;

        PageTitle.Text = page == "Overview" ? "Good to see you." : page;
        PageEyebrow.Text = page == "Overview" ? "PERSONAL AI COMMAND CENTER" : "SHADOW WORKSPACE";
        PageSubtitle.Text = page switch
        {
            "Overview" => "Your workspace is ready. Choose a capability to get started.",
            "AI Chat" => "Conversation workspace — model connectivity is the next implementation stage.",
            "Agents" => "The orchestrator and specialist-agent framework is planned for this workspace.",
            "Voice Studio" => "Speech input, speech output and wake-word services will be integrated here.",
            "Memory" => "Your local memory store and privacy controls will live here.",
            "Computer" => "Desktop actions will use explicit permissions and confirmation gates.",
            "Files & Projects" => "Project browsing and coding workflows will be integrated here.",
            "Settings" => "Language, model, privacy, accessibility and device settings will live here.",
            _ => "SHADOW workspace"
        };

        if (page == "Overview")
        {
            PageTitle.Text = "Good to see you.";
        }
    }
}
