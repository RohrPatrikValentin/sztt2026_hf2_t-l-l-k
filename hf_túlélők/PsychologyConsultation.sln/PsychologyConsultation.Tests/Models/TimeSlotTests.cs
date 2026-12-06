using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Models;

[TestClass]
public class TimeSlotTests
{
    [TestMethod]
    public void EndTime_IsCalculatedCorrectly()
    {
        var slot = new ConsultationTestContext().NewModelSlot();
        Assert.AreEqual(slot.StartTime.AddMinutes(50), slot.EndTime);
    }

    [TestMethod]
    public void Deactivate_SetsActiveToFalse()
    {
        var slot = new ConsultationTestContext().NewModelSlot();
        slot.Deactivate();
        Assert.IsFalse(slot.Active);
    }

}
