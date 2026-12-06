using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Services;

[TestClass]
public class BookingServiceTests
{
    [TestMethod]
    public void Book_AvailableSlot_Succeeds()
    {
        var t = new ConsultationTestContext();
        var slot = t.CreateSlot();
        t.LoginClient();
        var b = t.Context.Bookings.Book(slot.IdentificationNumber);
        Assert.AreEqual(BookingStatus.Confirmed, b.Status);
        Assert.AreEqual(t.Client1.IdentificationNumber, b.Client.IdentificationNumber);
        Assert.AreEqual(slot.IdentificationNumber, b.TimeSlot.IdentificationNumber);
        Assert.AreEqual(slot.Price, b.BookedPrice);
        Assert.AreEqual(1, t.Context.Bookings.GetMyBookings().Count);
        Assert.IsFalse(t.Context.TimeSlots.SearchAvailable().Any(s => s.IdentificationNumber == slot.IdentificationNumber));
    }

    [TestMethod]
    public void Book_AlreadyBookedSlot_Throws()
    {
        var t = new ConsultationTestContext();
        var slot = t.CreateSlot();
        t.LoginClient();
        t.Context.Bookings.Book(slot.IdentificationNumber);
        t.LoginClient("CLI02");
        TestAssert.ThrowsBusinessException(() => t.Context.Bookings.Book(slot.IdentificationNumber));
        Assert.AreEqual(1, t.Context.Repositories.Bookings.GetAll().Count);
    }

}
