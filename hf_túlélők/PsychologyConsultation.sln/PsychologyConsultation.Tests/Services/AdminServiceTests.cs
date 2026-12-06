using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Services;

[TestClass]
public class AdminServiceTests
{
    [TestMethod]
    public void CreateSpecialization_AsClient_Throws()
    {
        var t = new ConsultationTestContext();
        t.LoginClient();
        TestAssert.ThrowsBusinessException(() => t.Context.Specializations.Create("Új szakterület", "Leírás"));
        Assert.AreEqual(1, t.Context.Repositories.Specializations.GetAll().Count);
    }

    [TestMethod]
    public void CreatePsychologist_NoSpecialization_Throws()
    {
        var t = new ConsultationTestContext();
        t.LoginAdmin();
        TestAssert.ThrowsBusinessException(() => t.Context.Psychologists.Create("Új pszichológus", "new@example.com", null, Array.Empty<string>()));
        Assert.AreEqual(1, t.Context.Psychologists.GetAll().Count);
    }

}
