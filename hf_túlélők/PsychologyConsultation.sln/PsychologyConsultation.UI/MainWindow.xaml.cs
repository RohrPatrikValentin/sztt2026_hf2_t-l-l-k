using Microsoft.UI.Xaml;
using PsychologyConsultation.UI.Services;
using PsychologyConsultation.UI.Views;

namespace PsychologyConsultation.UI
{
    public sealed partial class MainWindow : Window
    {
        public static NavigationService Navigation
        {
            get;
            private set;
        } = null!;

        public MainWindow()
        {
            InitializeComponent();

            Title = "Psychology Consultation";

            Navigation = new NavigationService(RootFrame);

            Navigation.NavigateTo(typeof(LoginPage));
        }
    }
}