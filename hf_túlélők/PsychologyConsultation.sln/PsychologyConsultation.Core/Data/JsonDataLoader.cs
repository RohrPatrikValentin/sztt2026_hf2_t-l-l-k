using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using PsychologyConsultation.Core.Data.DTOs;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.Core.Interfaces;
using PsychologyConsultation.Core.Exceptions;
using PsychologyConsultation.Core.Enums;

namespace PsychologyConsultation.Core.Data
{
    public class JsonDataLoader : IDataLoader
    {
        private readonly IDataValidator _validator;

        public JsonDataLoader(IDataValidator validator)
        {
            _validator = validator;
        }
        public ApplicationData Load(string filePath)
        {
            try
            {
                string json = File.ReadAllText(filePath);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                options.Converters.Add(
                    new JsonStringEnumConverter(
                        JsonNamingPolicy.SnakeCaseLower,
                        allowIntegerValues: false));

                ApplicationDataDto dto =
                    JsonSerializer.Deserialize<ApplicationDataDto>(
                        json, options)
                    ?? throw new DataLoadException(
                        "A JSON nem tartalmaz érvényes adatokat.");

                var applicationData = MapToModels(dto);
                _validator.Validate(applicationData);
                return applicationData;
            }
            catch (DataLoadException)
            {
                throw;
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException ||
                ex is JsonException ||
                ex is ArgumentException)
            {
                throw new DataLoadException(
                    "Hiba történt az adatbetöltés során.", ex);
            }
        }

        private ApplicationData MapToModels(ApplicationDataDto dto)
        {
            var data = new ApplicationData();

            // 1. Specializations
            foreach (var item in dto.Specializations)
            {
                data.Specializations.Add(
                    new Specialization(
                        item.SpecId,
                        item.Name,
                        item.Description,
                        item.Active));
            }

            var specializations = data.Specializations.ToDictionary(x => x.IdentificationNumber);

            // 2. Psychologists
            foreach (var item in dto.Psychologists)
            {
                var psychologistSpecializations =
                    item.SpecializationIds
                        .Select(id => Resolve(specializations, id))
                        .ToList();

                data.Psychologists.Add(
                    new Psychologist(
                        item.PsychologistId,
                        item.Name,
                        item.Email,
                        item.PhoneNumber,
                        psychologistSpecializations,
                        item.Active));
            }

            var psychologists = data.Psychologists.ToDictionary(x => x.IdentificationNumber);

            // 3. Clients
            foreach (var item in dto.Clients)
            {
                data.Clients.Add(
                    new Client(
                        item.ClientId,
                        item.Name,
                        item.Email,
                        item.Phone));
            }

            var clients = data.Clients.ToDictionary(x => x.IdentificationNumber);

            // 4. TimeSlots
            foreach (var item in dto.TimeSlots)
            {
                data.TimeSlots.Add(
                    new TimeSlot(
                        item.SlotId,
                        Resolve(psychologists, item.PsychologistId),
                        Resolve(specializations, item.SpecializationId),
                        item.StartTime,
                        item.DurationMinutes,
                        item.Type,
                        item.Price));
            }

            var timeSlots = data.TimeSlots
                .ToDictionary(x => x.IdentificationNumber);

            // 5. Bookings
            foreach (var item in dto.Bookings)
            {
                data.Bookings.Add(
                    new Booking(
                        item.BookingId,
                        Resolve(clients, item.ClientId),
                        Resolve(timeSlots, item.SlotId),
                        item.Status,
                        item.BookedAt,
                        item.BookedPrice,
                        item.CancelledAt,
                        item.CancelledWithinFreeWindow));
            }

            // 6. WaitingList
            foreach (var item in dto.WaitingList)
            {
                Psychologist? psychologist =
                    item.PsychologistId == null
                        ? null
                        : Resolve(psychologists, item.PsychologistId);

                Specialization? specialization =
                    item.SpecializationId == null
                        ? null
                        : Resolve(specializations, item.SpecializationId);

                data.WaitingList.Add(
                    new WaitingListEntry(
                        item.WaitId,
                        Resolve(clients, item.ClientId),
                        psychologist,
                        specialization,
                        item.PreferredStartDate,
                        item.PreferredEndDate,
                        item.CreatedAt,
                        item.Status));
            }

            return data;
        }

        private static T Resolve<T>(
            Dictionary<string, T> dictionary,
            string id) where T : class
        {
            if (dictionary.TryGetValue(id, out var value))
            {
                return value;
            }

            throw new DataLoadException(
                $"Nem található a hivatkozott azonosító: {id}");
        }
    }
}