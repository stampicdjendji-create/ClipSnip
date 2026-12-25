using System.Windows;
using ClipSnip.Core;

namespace ClipSnip.UI
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();

            Title = Strings.AboutWindowTitle;
            TitleText.Text = Strings.AppTitle;
            SubtitleText.Text = Strings.AboutSubtitle;
            ShortcutsTitleText.Text = Strings.AboutShortcutsTitle;
            DescCaptureText.Text = Strings.AboutDescCapture;
            DescHistoryText.Text = Strings.AboutDescHistory;
            KeyNumbersText.Text = Strings.AboutKeyNumbers;
            DescNumbersText.Text = Strings.AboutDescNumbers;
            KeyFullText.Text = Strings.AboutKeyFull;
            DescFullText.Text = Strings.AboutDescFull;
            PrivacyText.Text = Strings.AboutPrivacy;
            OkButton.Content = Strings.AboutOk;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
