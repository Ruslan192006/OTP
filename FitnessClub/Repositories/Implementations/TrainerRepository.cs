using FitnessClub.Data;
using FitnessClub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Repositories.Implementations;

public class TrainerRepository(DataContext context, ILogger<TrainerRepository> logger) : ITrainerRepository
{
    public IEnumerable<Trainer> ReadTrainers()
    {
        logger.LogInformation("Чтение тренеров");
        var trainerRecords = context.Trainers.AsNoTracking().OrderBy(entity => entity.Id).ToList();
        logger.LogInformation("Получено тренеров: {Count}", trainerRecords.Count);
        return trainerRecords;
    }

    public Trainer? ReadTrainerById(int id) => context.Trainers.AsNoTracking().FirstOrDefault(entity => entity.Id == id);

    public void CreateTrainer(Trainer item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Создание тренера {Name}", item.FullName);
        context.Trainers.Add(item);
        context.SaveChanges();
        logger.LogInformation("Тренер создан Id={Id}", item.Id);
    }

    public void UpdateTrainer(Trainer item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Обновление тренера {Id}", item.Id);
        var existingTrainer = context.Trainers.Find(item.Id);
        if (existingTrainer is null)
        {
            throw new InvalidOperationException("Запись для изменения не найдена.");
        }
        context.Entry(existingTrainer).CurrentValues.SetValues(item);
        context.SaveChanges();
        logger.LogInformation("Запись обновлена. Id={Id}", item.Id);
    }

    public void DeleteTrainer(int id)
    {
        logger.LogInformation("Удаление тренера {Id}", id);
        var item = context.Trainers.Find(id);
        if (item is null)
        {
            logger.LogWarning("Тренер {Id} не найден", id);
            return;
        }
        context.Trainers.Remove(item);
        context.SaveChanges();
    }
}
