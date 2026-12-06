using Microsoft.UI.Xaml.Controls;
using PsychologyConsultation.Core.Enums;

namespace PsychologyConsultation.UI.Views
{
    public sealed partial class ShellPage : Page
    {
        public ShellPage()
        {
            InitializeComponent();

            ConfigureMenu();
        }

        private void ConfigureMenu()
        {
            var session = App.Context.Session;

            NavigationMenu.MenuItems.Clear();

            switch (session.CurrentRole)
            {
                case Role.Client:

                    WelcomeText.Text =
                        $"Üdvözöljük, {session.CurrentClient?.Name}!";

                    AddMenuItem(
                        "Időpontkeresés", "Search");

                    AddMenuItem(
                        "Foglalásaim", "Bookings");

                    AddMenuItem(
                        "Várólista", "WaitingList");

                    break;

                case Role.Psychologist:

                    WelcomeText.Text =
                        $"Üdvözöljük, {session.CurrentPsychologist?.Name}!";

                    AddMenuItem(
                        "Idősávjaim", "TimeSlots");

                    AddMenuItem(
                        "Konzultációim", "Consultations");

                    break;

                case Role.Admin:

                    WelcomeText.Text =
                        "Adminisztrátori felület";

                    AddMenuItem(
                        "Pszichológusok", "Psychologists");

                    AddMenuItem(
                        "Szakterületek", "Specializations");

                    AddMenuItem(
                        "Statisztikák", "Statistics");

                    break;
            }
        }

        private void AddMenuItem(
            string title,
            string tag)
        {
            NavigationMenu.MenuItems.Add(
                new NavigationViewItem
                {
                    Content = title,
                    Tag = tag
                });
        }

        private void NavigationMenu_SelectionChanged(
            NavigationView sender,
            NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is not NavigationViewItem item)
            {
                return;
            }

            string? tag = item.Tag?.ToString();

            if (tag == "Logout")
            {
                App.Context.Session.Logout();

                MainWindow.Navigation.NavigateTo(
                    typeof(LoginPage));

                MainWindow.Navigation.ClearHistory();

                return;
            }

            PageTitle.Text =
                item.Content?.ToString() ?? string.Empty;

            switch (tag)
            {
                case "Search":
                    ContentFrame.Navigate(typeof(SearchTimeSlotsPage));
                    break;

                case "Bookings":
                    ContentFrame.Navigate(typeof(MyBookingsPage));
                    break;

                case "WaitingList":
                    ContentFrame.Navigate(typeof(WaitingListPage));
                    break;

                case "TimeSlots":
                    ContentFrame.Navigate(typeof(PsychologistTimeSlotsPage));
                    break;

                case "Consultations":
                    ContentFrame.Navigate(typeof(PsychologistConsultationsPage));
                    break;

                case "Psychologists":
                    ContentFrame.Navigate(typeof(ManagePsychologistsPage));
                    break;

                case "Specializations":
                    ContentFrame.Navigate(typeof(ManageSpecializationsPage));
                    break;

                case "Statistics":
                    ContentFrame.Navigate(typeof(StatisticsPage));
                    break;
            }
        }
        
    }
}