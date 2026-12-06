using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Exceptions;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Performance;

[TestClass]
public class PerformanceTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    [TestCategory("Performance")]
    public void SearchAndStatistics_LargeDataset_ReturnCorrectResults()
    {
        const int psychologistCount = 100;
        const int clientCount = 1000;
        const int slotsPerPsychologist = 100;
        const int bookedPerPsychologist = 10;
        const int repetitions = 20;
        var clock = new FixedTimeProvider(new DateTimeOffset(2030, 1, 1, 10, 0, 0, TimeSpan.Zero));
        var data = new ApplicationData();
        var spec = new Specialization("SPEC01", "Teszt terápia", "Leírás");
        data.Specializations.Add(spec);
        for (int c = 0; c < clientCount; c++)
            data.Clients.Add(new Client($"CLI{c}", $"Kliens {c}", $"c{c}@example.com", "+36301234567"));
        var firstStart = clock.Now.AddDays(3);
        for (int p = 0; p < psychologistCount; p++)
        {
            var psy = new Psychologist($"PSY{p}", $"Pszichológus {p}", $"p{p}@example.com", "+36301234567", new List<Specialization> { spec });
            data.Psychologists.Add(psy);
            for (int s = 0; s < slotsPerPsychologist; s++)
            {
                var slot = new TimeSlot($"SLOT{p}-{s}", psy, spec, firstStart.AddDays(s), 50, Consultation.Personal, 18000m);
                data.TimeSlots.Add(slot);
                if (s < bookedPerPsychologist)
                    data.Bookings.Add(new Booking($"BOOK{p}-{s}", data.Clients[(p * bookedPerPsychologist + s) % clientCount], slot, BookingStatus.Confirmed, clock.Now, slot.Price));
            }
        }
        var sw = Stopwatch.StartNew();
        var context = new ApplicationContext(data, clock);
        sw.Stop();
        TestContext.WriteLine($"Inicializálás: {sw.Elapsed.TotalMilliseconds:F2} ms");
        context.Session.LoginAsClient(data.Clients[0].IdentificationNumber);
        int expectedFree = psychologistCount * (slotsPerPsychologist - bookedPerPsychologist);
        Assert.AreEqual(expectedFree, context.TimeSlots.SearchAvailable().Count);
        sw.Restart();
        for (int i = 0; i < repetitions; i++)
            Assert.AreEqual(expectedFree, context.TimeSlots.SearchAvailable().Count);
        sw.Stop();
        TestContext.WriteLine($"{repetitions} keresés: {sw.Elapsed.TotalMilliseconds:F2} ms; átlag: {sw.Elapsed.TotalMilliseconds / repetitions:F2} ms");
        context.Session.Logout();
        context.Session.LoginAsAdmin();
        var from = DateOnly.FromDateTime(firstStart);
        var to = from.AddDays(slotsPerPsychologist - 1);
        sw.Restart();
        var utilization = context.Statistics.GetUtilization(from, to);
        var popularity = context.Statistics.GetPopularity(from, to);
        sw.Stop();
        Assert.AreEqual(psychologistCount, utilization.Count);
        Assert.IsTrue(utilization.All(x => x.TotalMinutes == slotsPerPsychologist * 50L && x.BookedMinutes == bookedPerPsychologist * 50L));
        Assert.AreEqual(psychologistCount * bookedPerPsychologist, popularity.Single(x => x.SpecializationName == spec.Name).BookingCount);
        TestContext.WriteLine($"Statisztikák: {sw.Elapsed.TotalMilliseconds:F2} ms");
        TestContext.WriteLine($"Adatméret: {psychologistCount} pszichológus, {clientCount} kliens, {data.TimeSlots.Count} idősáv, {data.Bookings.Count} foglalás; {expectedFree} szabad idősáv.");
    }

 
}
