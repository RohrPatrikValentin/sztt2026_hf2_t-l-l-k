using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Models;

namespace PsychologyConsultation.Tests.TestHelpers;

public sealed class FixedTimeProvider : TimeProvider
{
    private DateTimeOffset _now;
    public FixedTimeProvider(DateTimeOffset now) => _now = now.ToUniversalTime();
    public override DateTimeOffset GetUtcNow() => _now;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    public DateTime Now => GetLocalNow().DateTime;
    public void Advance(TimeSpan duration) => _now = _now.Add(duration);
    public void Set(DateTime time) => _now = new DateTimeOffset(DateTime.SpecifyKind(time, DateTimeKind.Utc));
}

public sealed class ConsultationTestContext
{
    public ApplicationContext Context { get; }
    public ApplicationData Data { get; } = new();
    public FixedTimeProvider Clock { get; } = new(new DateTimeOffset(2030, 1, 1, 10, 0, 0, TimeSpan.Zero));
    public Specialization Specialization { get; } = new("SPEC01", "Kognitív terápia", "Teszt szakterület");
    public Psychologist Psychologist { get; }
    public Client Client1 { get; } = new("CLI01", "Teszt kliens 1", "client1@example.com", "+36301111111");
    public Client Client2 { get; } = new("CLI02", "Teszt kliens 2", "client2@example.com", "+36302222222");
    public Client Client3 { get; } = new("CLI03", "Teszt kliens 3", "client3@example.com", "+36303333333");

    public ConsultationTestContext()
    {
        Psychologist = new Psychologist("PSY01", "Teszt pszichológus", "psy@example.com", "+36301234567", new List<Specialization> { Specialization });
        Data.Specializations.Add(Specialization);
        Data.Psychologists.Add(Psychologist);
        Data.Clients.AddRange(new[] { Client1, Client2, Client3 });
        Context = new ApplicationContext(Data, Clock);
    }

    public void LoginClient(string id = "CLI01") { Context.Session.Logout(); Context.Session.LoginAsClient(id); }
    public void LoginPsychologist() { Context.Session.Logout(); Context.Session.LoginAsPsychologist(Psychologist.IdentificationNumber); }
    public void LoginAdmin() { Context.Session.Logout(); Context.Session.LoginAsAdmin(); }

    public TimeSlot CreateSlot(DateTime? startTime = null, int durationMinutes = 50, decimal price = 18000m)
    {
        LoginPsychologist();
        return Context.TimeSlots.Create(Specialization.IdentificationNumber, startTime ?? Clock.Now.AddDays(3), durationMinutes, Consultation.Personal, price);
    }

    // Közvetlen modelltesztekhez: Service-hívás nélkül készül az objektum.
    public TimeSlot NewModelSlot() => new("SLOT01", Psychologist, Specialization, Clock.Now.AddDays(3), 50, Consultation.Personal, 18000m);
    public Booking NewModelBooking() => new("BOOK01", Client1, NewModelSlot(), BookingStatus.Confirmed, Clock.Now, 18000m);
    public WaitingListEntry NewModelEntry() => new("WAIT01", Client1, Psychologist, Specialization, DateOnly.FromDateTime(Clock.Now.AddDays(3)), DateOnly.FromDateTime(Clock.Now.AddDays(4)), Clock.Now, WaitingListStatus.Active);
}
