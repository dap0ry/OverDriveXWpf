using System.Windows;
using System.Windows.Input;
using OverDriveXWpf.ViewModels;

namespace OverDriveXWpf.Views
{
    public partial class RegisterView : Window
    {
        private RegisterViewModel _viewModel;

        public RegisterView()
        {
            InitializeComponent();
            _viewModel = new RegisterViewModel();
            DataContext = _viewModel;
            _viewModel.NavigateToLogin += () => Close();
        }

        private void PwdBox_PasswordChanged(object sender, RoutedEventArgs e)
            => _viewModel.Password = PwdBox.Password;

        private void ConfirmPwdBox_PasswordChanged(object sender, RoutedEventArgs e)
            => _viewModel.ConfirmPassword = ConfirmPwdBox.Password;

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed) DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
