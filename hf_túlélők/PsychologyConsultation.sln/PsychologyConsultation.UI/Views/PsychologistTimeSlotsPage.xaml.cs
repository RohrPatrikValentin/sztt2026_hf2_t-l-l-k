using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.UI.ViewModels;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class PsychologistTimeSlotsPage : Page
    {
        public PsychologistTimeSlotsPage()
        {
            InitializeComponent();

            DataContext =
                new PsychologistTimeSlotsViewModel(App.Context);
        }
    }
}