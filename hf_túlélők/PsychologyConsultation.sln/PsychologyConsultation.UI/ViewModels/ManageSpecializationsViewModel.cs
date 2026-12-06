using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.UI.Commands;

namespace PsychologyConsultation.UI.ViewModels
{
    public class ManageSpecializationsViewModel : ViewModelBase
    {
        private readonly ApplicationContext _context;

        public ObservableCollection<Specialization> Specializations
        { get; } = new();

        private Specialization? _selectedSpecialization;
        private string _name = string.Empty;
        private string _description = string.Empty;
        private string _message = string.Empty;

        public Specialization? SelectedSpecialization
        {
            get => _selectedSpecialization;
            set
            {
                if (SetProperty(ref _selectedSpecialization, value))
                {
                    Name = value?.Name ?? string.Empty;
                    Description = value?.Description ?? string.Empty;
                }
            }
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public ICommand CreateCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeactivateCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand RefreshCommand { get; }

        public ManageSpecializationsViewModel(
            ApplicationContext context)
        {
            _context = context;

            CreateCommand = new RelayCommand(_ => Create());
            UpdateCommand = new RelayCommand(_ => Update());
            DeactivateCommand = new RelayCommand(_ => Deactivate());
            ClearCommand = new RelayCommand(_ => Clear());
            RefreshCommand = new RelayCommand(_ => Execute(Refresh));

            Execute(Refresh);
        }

        private void Refresh()
        {
            var items = _context.Specializations.GetAll();

            Clear();

            Specializations.Clear();

            foreach (var item in items)
            {
                Specializations.Add(item);
            }
        }

        private void Create()
        {
            Execute(() =>
            {
                _context.Specializations.Create(
                    Name, Description);

                Refresh();

                Message = "A szakterület sikeresen létrejött.";
            });
        }

        private void Update()
        {
            Execute(() =>
            {
                if (SelectedSpecialization == null)
                {
                    Message = "Válasszon ki egy szakterületet!";
                    return;
                }

                _context.Specializations.Update(
                    SelectedSpecialization.IdentificationNumber,
                    Name,
                    Description);

                Refresh();

                Message = "A szakterület sikeresen módosítva.";
            });
        }

        private void Deactivate()
        {
            Execute(() =>
            {
                if (SelectedSpecialization == null)
                {
                    Message = "Válasszon ki egy szakterületet!";
                    return;
                }

                _context.Specializations.Deactivate(
                    SelectedSpecialization.IdentificationNumber);

                Refresh();

                Message = "A szakterület inaktiválva.";
            });
        }

        private void Clear()
        {
            SelectedSpecialization = null;
            Name = string.Empty;
            Description = string.Empty;
            Message = string.Empty;
        }

        private void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
    }
}