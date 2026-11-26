using System.Diagnostics;
using System.Windows.Controls;

namespace OverDriveXWpf.Views
{
    public partial class CreditsView : UserControl
    {
        public CreditsView()
        {
            InitializeComponent();
        }

        private void GitHubButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://github.com/dap0ry/overdrive")
            {
                UseShellExecute = true
            });
        }

        private void BackyardButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://danielpozarivera.es/overdrive/developers_backyard.html")
            {
                UseShellExecute = true
            });
        }
    }
}
