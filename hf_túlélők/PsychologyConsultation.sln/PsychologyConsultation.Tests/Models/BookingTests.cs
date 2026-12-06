using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Models;

[TestClass]
public class BookingTests
{
    [TestMethod]
    public void Cancel_Exactly24HoursBefore_Succeeds()
    {
        var b = new ConsultationTestContext().NewModelBooking();
        b.Cancel(b.TimeSlot.StartTime.AddHours(-24));
        Assert.AreEqual(BookingStatus.Cancelled, b.Status);
    }

    [TestMethod]
    public void Cancel_LessThan24HoursBefore_Throws()
    {
        var b = new ConsultationTestContext().NewModelBooking();
        TestAssert.ThrowsBusinessException(() => b.Cancel(b.TimeSlot.StartTime.AddHours(-24).AddSeconds(1)));
        Assert.AreEqual(BookingStatus.Confirmed, b.Status);
    }

    [TestMethod]
    public void Complete_AfterConsultation_Succeeds()
    {
        var b = new ConsultationTestContext().NewModelBooking();
        b.Complete(b.TimeSlot.EndTime.AddMinutes(1));
        Assert.AreEqual(BookingStatus.Completed, b.Status);
    }

    [TestMethod]
    public void MarkAsNoShow_CompletedBooking_Throws()
    {
        var b = new ConsultationTestContext().NewModelBooking();
        b.Complete(b.TimeSlot.EndTime.AddMinutes(1));
        TestAssert.ThrowsBusinessException(() => b.MarkAsNoShow(b.TimeSlot.EndTime.AddMinutes(2)));
        Assert.AreEqual(BookingStatus.Completed, b.Status);
    }

}
