using FitnessClub.Entities.Enums;

namespace FitnessClub.Entities;

public class MembershipPlan
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public MembershipDuration Duration { get; private set; }
    public decimal Price { get; private set; }

    public static MembershipPlan CreateEntity(
        int id,
        string name,
        MembershipDuration duration,
        decimal price) =>
        new()
        {
            Id = id,
            Name = name ?? throw new ArgumentNullException(nameof(name)),
            Duration = duration,
            Price = price
        };
}
