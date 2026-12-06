using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Tests.TestHelpers;

namespace PsychologyConsultation.Tests.Data;

[TestClass]
public class JsonDataLoaderTests
{
    private const string ValidJson = """
        {
          "specializations": [{"specId":"SPEC01","name":"Teszt terápia","description":"Leírás","active":true}],
          "psychologists": [{"psychologistId":"PSY01","name":"Teszt pszichológus","email":"psy@example.com","phone":"+36301234567","specializationIds":["SPEC01"],"active":true}],
          "clients": [{"clientId":"CLI01","name":"Teszt kliens","email":"client@example.com","phone":"+36307654321"}],
          "timeSlots": [{"slotId":"SLOT01","psychologistId":"PSY01","specializationId":"SPEC01","startTime":"2030-01-04T10:00:00","durationMinutes":50,"type":"personal","price":18000,"active":true}],
          "bookings": [{"bookingId":"BOOK01","slotId":"SLOT01","clientId":"CLI01","bookedAt":"2030-01-01T10:00:00","bookedPrice":18000,"status":"confirmed","cancelledAt":null,"cancelledWithinFreeWindow":null}],
          "waitingList": []
        }
        """;

    private static void WithJson(string json, Action<string> action)
    {
        string path = Path.Combine(Path.GetTempPath(), $"psychology-test-{Guid.NewGuid():N}.json");
        try { File.WriteAllText(path, json); action(path); }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void Load_ValidJson_ResolvesObjectReferences()
    {
        WithJson(ValidJson, path =>
        {
            var data = new JsonDataLoader(new DataValidator()).Load(path);
            Assert.AreEqual(1, data.Bookings.Count);
            Assert.AreSame(data.Clients.Single(), data.Bookings.Single().Client);
            Assert.AreSame(data.TimeSlots.Single(), data.Bookings.Single().TimeSlot);
            Assert.AreSame(data.Psychologists.Single(), data.TimeSlots.Single().Psychologist);
            Assert.AreSame(data.Specializations.Single(), data.TimeSlots.Single().Specialization);
        });
    }

    [TestMethod]
    public void Load_MalformedJson_Throws()
    {
        WithJson("{ invalid json", path => TestAssert.ThrowsDataLoadException(() => new JsonDataLoader(new DataValidator()).Load(path)));
    }

    [TestMethod]
    public void Load_UnknownReference_Throws()
    {
        WithJson(ValidJson.Replace("\"slotId\":\"SLOT01\",\"clientId\"", "\"slotId\":\"MISSING\",\"clientId\""), path =>
            TestAssert.ThrowsDataLoadException(() => new JsonDataLoader(new DataValidator()).Load(path)));
    }
}
