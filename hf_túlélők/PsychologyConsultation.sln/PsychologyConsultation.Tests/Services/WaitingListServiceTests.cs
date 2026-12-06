using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Services;

[TestClass]
public class WaitingListServiceTests
{
    [TestMethod]
    public void Join_WhenAvailableSlotExists_Throws()
    {
        var t = new ConsultationTestContext();
        var slot = t.CreateSlot();
        t.LoginClient();
        var date = DateOnly.FromDateTime(slot.StartTime);
        TestAssert.ThrowsBusinessException(() => t.Context.WaitingList.Join(t.Psychologist.IdentificationNumber, t.Specialization.IdentificationNumber, date, date));
        Assert.AreEqual(0, t.Context.WaitingList.GetMyEntries().Count);
    }

    [TestMethod]
    public void Join_DuplicateActiveEntry_Throws()
    {
        var t = new ConsultationTestContext();
        t.LoginClient();
        var date = DateOnly.FromDateTime(t.Clock.Now.AddDays(3));
        t.Context.WaitingList.Join(t.Psychologist.IdentificationNumber, t.Specialization.IdentificationNumber, date, date);
        TestAssert.ThrowsBusinessException(() => t.Context.WaitingList.Join(t.Psychologist.IdentificationNumber, t.Specialization.IdentificationNumber, date, date));
        Assert.AreEqual(1, t.Context.WaitingList.GetMyEntries().Count);
    }

}
