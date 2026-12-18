namespace FitnessClub.Entities;

public class Trainer
{
    public int Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Specialization { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;

    public static Trainer CreateEntity(
        int id,
        string fullName,
        string specialization,
        string phone) =>
        new()
        {
            Id = id,
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName)),
            Specialization = specialization ?? throw new ArgumentNullException(nameof(specialization)),
            Phone = phone ?? throw new ArgumentNullException(nameof(phone))
        };
}
