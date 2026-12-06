using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Services;

[TestClass]
public class TimeSlotServiceTests
{
    [TestMethod]
    public void Create_PastTime_Throws()
    {
        var t = new ConsultationTestContext();
        TestAssert.ThrowsBusinessException(() => t.CreateSlot(t.Clock.Now.AddHours(-1)));
        Assert.AreEqual(0, t.Context.Repositories.TimeSlots.GetAll().Count);
    }

    [TestMethod]
    public void Create_OverlappingSlot_Throws()
    {
        var t = new ConsultationTestContext();
        var first = t.CreateSlot();
        TestAssert.ThrowsBusinessException(() => t.CreateSlot(first.StartTime.AddMinutes(30)));
        Assert.AreEqual(1, t.Context.TimeSlots.GetMyTimeSlots().Count);
    }

    [TestMethod]
    public void Create_AdjacentSlot_Succeeds()
    {
        var t = new ConsultationTestContext();
        var first = t.CreateSlot();
        var second = t.CreateSlot(first.EndTime);
        Assert.AreEqual(first.EndTime, second.StartTime);
        Assert.AreEqual(2, t.Context.TimeSlots.GetMyTimeSlots().Count);
    }

}
