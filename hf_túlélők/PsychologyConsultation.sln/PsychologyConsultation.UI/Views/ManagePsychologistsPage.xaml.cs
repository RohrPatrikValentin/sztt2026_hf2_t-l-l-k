using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.UI.ViewModels;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class ManagePsychologistsPage : Page
    {
        public ManagePsychologistsPage()
        {
            InitializeComponent();

            DataContext =
                new ManagePsychologistsViewModel(App.Context);
        }
    }
}