using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.UI.ViewModels;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class MyBookingsPage : Page
    {
        public MyBookingsViewModel ViewModel { get; }

        public MyBookingsPage()
        {
            InitializeComponent();

            ViewModel = new MyBookingsViewModel(
                App.Context);

            DataContext = ViewModel;
        }
    }
}