using FitnessClub.Entities;

namespace FitnessClub.Repositories.Implementations;

public class TrainerRepository : ITrainerRepository
{
    private static readonly List<Trainer> Trainers = new();

    public IEnumerable<Trainer> ReadTrainers() => Trainers.ToList();

    public Trainer? ReadTrainerById(int id) => Trainers.FirstOrDefault(trainer => trainer.Id == id);

    public void CreateTrainer(Trainer item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Trainers.Add(item);
    }

    public void UpdateTrainer(Trainer item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = Trainers.FindIndex(trainer => trainer.Id == item.Id);

        if (index >= 0)
        {
            Trainers[index] = item;
        }
    }

    public void DeleteTrainer(int id) => Trainers.RemoveAll(trainer => trainer.Id == id);
}
