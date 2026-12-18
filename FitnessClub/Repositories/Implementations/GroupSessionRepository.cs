using FitnessClub.Data;
using FitnessClub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Repositories.Implementations;

public class GroupSessionRepository(DataContext context, ILogger<GroupSessionRepository> logger) : IGroupSessionRepository
{
    public IEnumerable<GroupSession> ReadGroupSessions()
    {
        logger.LogInformation("Чтение групповых занятий");
        var groupSessionRecords = context.GroupSessions.AsNoTracking().OrderBy(entity => entity.Id).ToList();
        logger.LogInformation("Получено занятий: {Count}", groupSessionRecords.Count);
        return groupSessionRecords;
    }

    public void CreateGroupSession(GroupSession item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Создание занятия {Title}", item.Title);
        context.GroupSessions.Add(item);
        context.SaveChanges();
        logger.LogInformation("Занятие создано Id={Id}", item.Id);
    }

    public void UpdateGroupSession(GroupSession item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Обновление занятия {Id}", item.Id);
        var existingGroupSession = context.GroupSessions.Find(item.Id);
        if (existingGroupSession is null)
        {
            throw new InvalidOperationException("Запись для изменения не найдена.");
        }
        context.Entry(existingGroupSession).CurrentValues.SetValues(item);
        context.SaveChanges();
        logger.LogInformation("Запись обновлена. Id={Id}", item.Id);
    }

    public void DeleteGroupSession(int id)
    {
        logger.LogInformation("Удаление занятия {Id}", id);
        var item = context.GroupSessions.Find(id);
        if (item is null)
        {
            logger.LogWarning("Занятие {Id} не найдено", id);
            return;
        }
        context.GroupSessions.Remove(item);
        context.SaveChanges();
    }
}
