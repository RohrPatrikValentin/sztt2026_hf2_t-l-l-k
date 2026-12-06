using System;
using System.Linq;
using System.Collections.ObjectModel;
using System.Windows.Input;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.UI.Commands;

namespace PsychologyConsultation.UI.ViewModels
{
    public class SpecializationChoiceViewModel : ViewModelBase
    {
        public Specialization Specialization { get; }

        public string Name => Specialization.Name;

        private bool _isSelected;

        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public SpecializationChoiceViewModel(
            Specialization specialization)
        {
            Specialization = specialization;
        }
    }

    public class ManagePsychologistsViewModel : ViewModelBase
    {
        private readonly ApplicationContext _context;

        public ObservableCollection<Psychologist> Psychologists
        { get; } = new();

        public ObservableCollection<SpecializationChoiceViewModel>
            SpecializationChoices
        { get; } = new();

        private Psychologist? _selectedPsychologist;

        private string _name = string.Empty;
        private string _email = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _message = string.Empty;

        public Psychologist? SelectedPsychologist
        {
            get => _selectedPsychologist;
            set
            {
                if (SetProperty(ref _selectedPsychologist, value))
                {
                    Name = value?.Name ?? string.Empty;
                    Email = value?.Email ?? string.Empty;
                    PhoneNumber = value?.PhoneNumber ?? string.Empty;

                    foreach (var choice in SpecializationChoices)
                    {
                        choice.IsSelected =
                            value?.Specializations.Any(s =>
                                s.IdentificationNumber ==
                                choice.Specialization.IdentificationNumber)
                            == true;
                    }
                }
            }
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set => SetProperty(ref _phoneNumber, value);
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

        public ManagePsychologistsViewModel(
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
            var psychologists = _context.Psychologists.GetAll();

            var specializations = _context.Specializations.GetAll();

            Clear();

            Psychologists.Clear();
            SpecializationChoices.Clear();

            foreach (var psychologist in psychologists)
            {
                Psychologists.Add(psychologist);
            }

            foreach (var specialization in specializations)
            {
                if (specialization.Active)
                {
                    SpecializationChoices.Add(
                        new SpecializationChoiceViewModel(
                            specialization));
                }
            }
        }

        private string[] GetSelectedSpecializationIds()
        {
            return SpecializationChoices
                .Where(s => s.IsSelected)
                .Select(s => s.Specialization.IdentificationNumber)
                .ToArray();
        }

        private string? GetPhoneNumber()
        {
            return string.IsNullOrWhiteSpace(PhoneNumber)
                ? null
                : PhoneNumber;
        }

        private void Create()
        {
            Execute(() =>
            {
                _context.Psychologists.Create(
                    Name,
                    Email,
                    GetPhoneNumber(),
                    GetSelectedSpecializationIds());

                Refresh();

                Message = "A pszichológus sikeresen létrejött.";
            });
        }

        private void Update()
        {
            Execute(() =>
            {
                if (SelectedPsychologist == null)
                {
                    Message = "Válasszon ki egy pszichológust!";
                    return;
                }

                _context.Psychologists.Update(
                    SelectedPsychologist.IdentificationNumber,
                    Name,
                    Email,
                    GetPhoneNumber(),
                    GetSelectedSpecializationIds());

                Refresh();

                Message = "A pszichológus adatai módosítva.";
            });
        }

        private void Deactivate()
        {
            Execute(() =>
            {
                if (SelectedPsychologist == null)
                {
                    Message = "Válasszon ki egy pszichológust!";
                    return;
                }

                _context.Psychologists.Deactivate(
                    SelectedPsychologist.IdentificationNumber);

                Refresh();

                Message = "A pszichológus inaktiválva.";
            });
        }

        private void Clear()
        {
            SelectedPsychologist = null;

            Name = string.Empty;
            Email = string.Empty;
            PhoneNumber = string.Empty;
            Message = string.Empty;

            foreach (var choice in SpecializationChoices)
            {
                choice.IsSelected = false;
            }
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