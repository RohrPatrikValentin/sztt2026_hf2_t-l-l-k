using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.UI.ViewModels;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class PsychologistConsultationsPage : Page
    {
        public PsychologistConsultationsPage()
        {
            InitializeComponent();

            DataContext =
                new PsychologistConsultationsViewModel(App.Context);
        }
    }
}