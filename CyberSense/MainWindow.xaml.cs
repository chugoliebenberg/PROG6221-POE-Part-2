// ST10443431 Carl Hugo Liebenberg
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CyberSense
{
    public partial class MainWindow : Window
    {
        private string _userName = string.Empty;
        private readonly Chatbot _chatbot = new();
        private readonly AudioPlayer _audioPlayer = new();

        private readonly string[] _quickTopics =
        {
            "Password Safety", "Phishing", "Safe Browsing",
            "Scams", "Privacy", "Help"
        };

        public MainWindow()
        {
            InitializeComponent();
            BuildQuickButtons();
            Loaded += (_, _) => _audioPlayer.PlayGreeting();
        }

        //  Name screen
        private void NameInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) EnterButton_Click(sender, e);
        }

        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameInputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                NameErrorText.Visibility = Visibility.Visible;
                return;
            }

            _userName = name;
            _chatbot.SetUserName(name);

            NameScreen.Visibility = Visibility.Collapsed;
            ChatScreen.Visibility = Visibility.Visible;
            UserLabel.Text = $"USER: {_userName.ToUpper()}";

            AppendBotMessage($"Hello, {_userName}! Welcome to CyberSense.");
            AppendBotMessage("I'm your Cybersecurity Awareness Assistant. Ask me about passwords, phishing, scams, privacy, or safe browsing.");
            AppendBotMessage("Type 'help' at any time to see what I can do.");
        }

        //  Chat screen 
        private void UserInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) SendButton_Click(sender, e);
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string input = UserInputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            AppendUserMessage(input);
            UserInputBox.Clear();

            string response = _chatbot.GetResponse(input);
            AppendBotMessage(response);
        }

        //  Message bubbles 
        private void AppendUserMessage(string text)
        {
            var bubble = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0, 60, 90)),
                CornerRadius = new CornerRadius(12, 12, 2, 12),
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(80, 4, 8, 4),
                HorizontalAlignment = HorizontalAlignment.Right,
                MaxWidth = 580
            };
            bubble.Child = new TextBlock
            {
                Text = $"{_userName}: {text}",
                Foreground = new SolidColorBrush(Color.FromRgb(180, 230, 255)),
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Segoe UI")
            };
            ChatPanel.Children.Add(bubble);
            ScrollToBottom();
        }

        private void AppendBotMessage(string text)
        {
            var stack = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 4, 80, 4) };

            var avatar = new Border
            {
                Width = 28,
                Height = 28,
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Top,
                Background = new SolidColorBrush(Color.FromRgb(0, 180, 216))
            };
            avatar.Child = new TextBlock
            {
                Text = "CS",
                FontSize = 9,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(10, 14, 26)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontFamily = new FontFamily("Courier New")
            };

            var bubble = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(15, 23, 41)),
                CornerRadius = new CornerRadius(2, 12, 12, 12),
                Padding = new Thickness(14, 8, 14, 8),
                MaxWidth = 580,
                BorderBrush = new SolidColorBrush(Color.FromRgb(26, 58, 92)),
                BorderThickness = new Thickness(1)
            };
            bubble.Child = new TextBlock
            {
                Text = text,
                Foreground = new SolidColorBrush(Color.FromRgb(224, 234, 248)),
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Segoe UI")
            };

            stack.Children.Add(avatar);
            stack.Children.Add(bubble);
            ChatPanel.Children.Add(stack);
            ScrollToBottom();
        }

        private void ScrollToBottom()
        {
            ChatScrollViewer.UpdateLayout();
            ChatScrollViewer.ScrollToEnd();
        }

        //  Quick buttons 
        private void BuildQuickButtons()
        {
            foreach (var topic in _quickTopics)
            {
                var btn = new Button
                {
                    Content = topic,
                    Margin = new Thickness(4, 0, 4, 0),
                    Padding = new Thickness(14, 6, 14, 6),
                    FontSize = 11,
                    FontFamily = new FontFamily("Courier New"),
                    Cursor = Cursors.Hand,
                    Background = new SolidColorBrush(Color.FromRgb(15, 23, 41)),
                    Foreground = new SolidColorBrush(Color.FromRgb(0, 229, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(26, 58, 92)),
                    BorderThickness = new Thickness(1)
                };

                string capturedTopic = topic;
                btn.Click += (_, _) =>
                {
                    AppendUserMessage(capturedTopic);
                    AppendBotMessage(_chatbot.GetResponse(capturedTopic));
                };
                QuickPanel.Children.Add(btn);
            }
        }
    }
}