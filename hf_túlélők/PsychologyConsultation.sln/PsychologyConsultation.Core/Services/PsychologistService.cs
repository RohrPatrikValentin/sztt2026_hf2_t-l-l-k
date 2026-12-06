using System;
using System.Linq;
using System.Collections.Generic;
using System.Net.Mail;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.Core.Interfaces;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Exceptions;

namespace PsychologyConsultation.Core.Services
{
    public class PsychologistService : IPsychologistService
    {
        private readonly IRepository<Psychologist> _psychologists;

        private readonly IRepository<Specialization> _specializations;

        private readonly SessionService _session;

        public PsychologistService(
            IRepository<Psychologist> psychologists,
            IRepository<Specialization> specializations,
            SessionService session)
        {
            _psychologists = psychologists;
            _specializations = specializations;
            _session = session;
        }

        public IReadOnlyList<Psychologist> GetAll()
        {
            _session.RequireRole(Role.Admin);

            return _psychologists.GetAll();
        }

        public Psychologist Create(
            string name,
            string email,
            string? phoneNumber,
            IEnumerable<string> specializationIds)
        {
            _session.RequireRole(Role.Admin);

            Validate(name, email);

            var specializations =
                ResolveSpecializations(specializationIds);

            var psychologist = new Psychologist(
                Guid.NewGuid().ToString(),
                name,
                email,
                phoneNumber,
                specializations,
                true);

            _psychologists.Add(psychologist);

            return psychologist;
        }

        public void Update(
            string id,
            string name,
            string email,
            string? phoneNumber,
            IEnumerable<string> specializationIds)
        {
            _session.RequireRole(Role.Admin);

            Validate(name, email);

            var psychologist = GetRequired(id);

            var specializations =
                ResolveSpecializations(specializationIds);

            psychologist.Name = name;
            psychologist.Email = email;
            psychologist.PhoneNumber = phoneNumber;
            psychologist.Specializations = specializations;
        }

        public void Deactivate(string id)
        {
            _session.RequireRole(Role.Admin);

            var psychologist = GetRequired(id);

            psychologist.Active = false;
        }

        private Psychologist GetRequired(string id)
        {
            return _psychologists.GetById(id)
                ?? throw new BusinessException(
                    "A pszichológus nem található.");
        }

        private List<Specialization> ResolveSpecializations(
            IEnumerable<string> ids)
        {
            var result = new List<Specialization>();

            foreach (var id in ids.Distinct())
            {
                var specialization =
                    _specializations.GetById(id)
                    ?? throw new BusinessException(
                        $"Nem található szakterület: {id}");

                if (!specialization.Active)
                {
                    throw new BusinessException(
                        "Inaktív szakterület nem rendelhető hozzá.");
                }

                result.Add(specialization);
            }

            if (result.Count == 0)
            {
                throw new BusinessException(
                    "Legalább egy aktív szakterület szükséges.");
            }

            return result;
        }

        private void Validate(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessException(
                    "A név megadása kötelező.");
            }

            if (!MailAddress.TryCreate(email, out _))
            {
                throw new BusinessException(
                    "Érvénytelen email-cím.");
            }
        }
    }
}