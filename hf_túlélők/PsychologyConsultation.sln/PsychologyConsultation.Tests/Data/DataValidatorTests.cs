using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Tests.TestHelpers;
using PsychologyConsultation.Core.Data;

namespace PsychologyConsultation.Tests.Data;

[TestClass]
public class DataValidatorTests
{
    [TestMethod]
    public void Validate_DuplicateClientId_Throws()
    {
        var t = new ConsultationTestContext();
        t.Data.Clients.Add(t.Client1);
        TestAssert.ThrowsDataLoadException(() => new DataValidator().Validate(t.Data));
    }

    [TestMethod]
    public void Validate_PsychologistWithoutSpecialization_Throws()
    {
        var t = new ConsultationTestContext();
        t.Psychologist.Specializations.Clear();
        TestAssert.ThrowsDataLoadException(() => new DataValidator().Validate(t.Data));
    }

}
