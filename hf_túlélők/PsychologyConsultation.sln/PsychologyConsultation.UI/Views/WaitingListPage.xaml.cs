using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.UI.ViewModels;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class WaitingListPage : Page
    {
        public WaitingListPage()
        {
            InitializeComponent();

            DataContext = new WaitingListViewModel(App.Context);
        }
    }
}