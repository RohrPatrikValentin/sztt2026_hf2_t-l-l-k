using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.UI.ViewModels;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class SearchTimeSlotsPage : Page
    {
        public SearchTimeSlotsViewModel ViewModel { get; }

        public SearchTimeSlotsPage()
        {
            InitializeComponent();

            ViewModel = new SearchTimeSlotsViewModel(
                App.Context);

            DataContext = ViewModel;
        }
    }
}