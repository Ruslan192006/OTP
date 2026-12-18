using FitnessClub.Entities;

namespace FitnessClub.Repositories;

public interface ITrainerRepository
{
    IEnumerable<Trainer> ReadTrainers();
    Trainer? ReadTrainerById(int id);
    void CreateTrainer(Trainer item);
    void UpdateTrainer(Trainer item);
    void DeleteTrainer(int id);
}
