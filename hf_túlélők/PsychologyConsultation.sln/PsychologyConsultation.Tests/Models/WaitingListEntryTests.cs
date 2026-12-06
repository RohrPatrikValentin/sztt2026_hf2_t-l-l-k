using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Models;

[TestClass]
public class WaitingListEntryTests
{
    [TestMethod]
    public void Cancel_ActiveEntry_Succeeds()
    {
        var entry = new ConsultationTestContext().NewModelEntry();
        entry.Cancel();
        Assert.AreEqual(WaitingListStatus.Cancelled, entry.Status);
    }

    [TestMethod]
    public void Fulfill_ActiveEntry_Succeeds()
    {
        var entry = new ConsultationTestContext().NewModelEntry();
        entry.Fulfill();
        Assert.AreEqual(WaitingListStatus.Fulfilled, entry.Status);
    }

}
