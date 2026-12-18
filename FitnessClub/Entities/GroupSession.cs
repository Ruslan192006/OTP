using FitnessClub.Entities.Enums;

namespace FitnessClub.Entities;

public class GroupSession
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public FitnessDirection Direction { get; private set; }
    public int TrainerId { get; private set; }
    public DateTime StartsAt { get; private set; }
    public int Capacity { get; private set; }

    public static GroupSession CreateOperation(
        int id,
        string title,
        FitnessDirection direction,
        int trainerId,
        DateTime startsAt,
        int capacity) =>
        new()
        {
            Id = id,
            Title = title ?? throw new ArgumentNullException(nameof(title)),
            Direction = direction,
            TrainerId = trainerId,
            StartsAt = startsAt,
            Capacity = capacity
        };
}
