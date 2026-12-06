using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.UI.ViewModels;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class ManageSpecializationsPage : Page
    {
        public ManageSpecializationsPage()
        {
            InitializeComponent();

            DataContext =
                new ManageSpecializationsViewModel(App.Context);
        }
    }
}