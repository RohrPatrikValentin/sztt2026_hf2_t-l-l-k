using System;
using System.Linq;
using System.Collections.Generic;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.Core.Interfaces;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Exceptions;

namespace PsychologyConsultation.Core.Services
{
    public class SpecializationService : ISpecializationService
    {
        private readonly IRepository<Specialization> _specializations;

        private readonly IRepository<Psychologist> _psychologists;

        private readonly SessionService _session;

        public SpecializationService(
            IRepository<Specialization> specializations,
            IRepository<Psychologist> psychologists,
            SessionService session)
        {
            _specializations = specializations;
            _psychologists = psychologists;
            _session = session;
        }

        public IReadOnlyList<Specialization> GetAll()
        {
            _session.RequireRole(Role.Admin);

            return _specializations.GetAll();
        }

        public Specialization Create(
            string name,
            string description)
        {
            _session.RequireRole(Role.Admin);

            Validate(name, description);

            var specialization = new Specialization(
                Guid.NewGuid().ToString(),
                name,
                description,
                true);

            _specializations.Add(specialization);

            return specialization;
        }

        public void Update(
            string id,
            string name,
            string description)
        {
            _session.RequireRole(Role.Admin);

            Validate(name, description);

            var specialization = GetRequired(id);

            specialization.Name = name;
            specialization.Description = description;
        }

        public void Deactivate(string id)
        {
            _session.RequireRole(Role.Admin);

            var specialization = GetRequired(id);

            if (!specialization.Active)
            {
                return;
            }

            bool cannotDeactivate = _psychologists.GetAll()
                .Any(p =>
                    p.Specializations.Any(s =>
                        s.IdentificationNumber == id) &&
                    !p.Specializations.Any(s =>
                        s.Active &&
                        s.IdentificationNumber != id));

            if (cannotDeactivate)
            {
                throw new BusinessException(
                    "Egy pszichológus aktív szakterület nélkül maradna.");
            }

            specialization.Active = false;
        }

        private Specialization GetRequired(string id)
        {
            return _specializations.GetById(id)
                ?? throw new BusinessException(
                    "A szakterület nem található.");
        }

        private void Validate(
            string name,
            string description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessException(
                    "A szakterület neve kötelező.");
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new BusinessException(
                    "A szakterület leírása kötelező.");
            }
        }
    }
}