namespace FitnessClub.Entities;

// Связующая сущность для связи многие-ко-многим между Client и GroupSession.
public class Attendance
{
    public int Id { get; private set; }
    public int ClientId { get; private set; }
    public int GroupSessionId { get; private set; }
    public DateTime VisitDate { get; private set; }

    public static Attendance CreateLink(
        int id,
        int clientId,
        int groupSessionId,
        DateTime visitDate) =>
        new()
        {
            Id = id,
            ClientId = clientId,
            GroupSessionId = groupSessionId,
            VisitDate = visitDate
        };
}
