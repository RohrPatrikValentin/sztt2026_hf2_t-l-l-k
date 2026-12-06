using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Services;

[TestClass]
public class StatisticsServiceTests
{
    [TestMethod]
    public void GetUtilization_UsesMinutesAndInclusiveDates()
    {
        var t = new ConsultationTestContext();
        var slot = t.CreateSlot(durationMinutes: 30);
        t.CreateSlot(slot.EndTime, durationMinutes: 90);
        t.LoginClient();
        t.Context.Bookings.Book(slot.IdentificationNumber);
        t.LoginAdmin();
        var date = DateOnly.FromDateTime(slot.StartTime);
        var row = t.Context.Statistics.GetUtilization(date, date).Single(x => x.PsychologistId == t.Psychologist.IdentificationNumber);
        Assert.AreEqual(120L, row.TotalMinutes);
        Assert.AreEqual(30L, row.BookedMinutes);
        Assert.IsTrue(row.UtilizationPercentage.HasValue);
        Assert.AreEqual(25.0, row.UtilizationPercentage.Value, 0.0001);
    }

}
