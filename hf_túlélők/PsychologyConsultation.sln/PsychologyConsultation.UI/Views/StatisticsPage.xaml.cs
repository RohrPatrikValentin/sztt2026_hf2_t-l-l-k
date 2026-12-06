using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.UI.ViewModels;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class StatisticsPage : Page
    {
        public StatisticsPage()
        {
            InitializeComponent();

            DataContext = new StatisticsViewModel(App.Context);
        }
    }
}