namespace FitnessClub.Entities;

public class Client
{
    public int Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    public static Client CreateEntity(
        int id,
        string fullName,
        string phone,
        string email) =>
        new()
        {
            Id = id,
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName)),
            Phone = phone ?? throw new ArgumentNullException(nameof(phone)),
            Email = email ?? throw new ArgumentNullException(nameof(email))
        };
}
