using Microsoft.UI.Xaml;
using System;
using System.IO;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Interfaces;
using PsychologyConsultation.Core.Exceptions;

namespace PsychologyConsultation.UI
{
    public partial class App : Application
    {
        private Window? _window;

        public static ApplicationContext Context
        {
            get;
            private set;
        } = null!;

        public App()
        {
            InitializeComponent();
        }

        protected override void OnLaunched(
            LaunchActivatedEventArgs args)
        {
            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "data.json");

            var factory = new ApplicationFactory(new JsonDataLoader(new DataValidator()));

            Context = factory.Create(filePath);

            _window = new MainWindow();
            _window.Activate();
        }
    }
}