using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.UI.ViewModels;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class LoginPage : Page
    {
        public LoginViewModel ViewModel { get; }

        public LoginPage()
        {
            InitializeComponent();

            ViewModel = new LoginViewModel(App.Context);

            DataContext = ViewModel;

            ViewModel.LoginSucceeded += OnLoginSucceeded;
        }

        private void OnLoginSucceeded()
        {
            MainWindow.Navigation.NavigateTo(
                typeof(ShellPage));

            MainWindow.Navigation.ClearHistory();
        }
    }
}