using FitnessClub.Data;
using FitnessClub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Repositories.Implementations;

public class AttendanceRepository(DataContext context, ILogger<AttendanceRepository> logger) : IAttendanceRepository
{
    public IEnumerable<Attendance> ReadAttendances()
    {
        logger.LogInformation("Чтение посещений");
        var attendanceRecords = context.Attendances.AsNoTracking().OrderBy(entity => entity.Id).ToList();
        logger.LogInformation("Получено посещений: {Count}", attendanceRecords.Count);
        return attendanceRecords;
    }

    public void CreateAttendance(Attendance item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Регистрация посещения: клиент {ClientId}, занятие {SessionId}", item.ClientId, item.GroupSessionId);
        using var transaction = context.Database.BeginTransaction();
        try
        {
            var session = context.GroupSessions.SingleOrDefault(entity => entity.Id == item.GroupSessionId)
                ?? throw new InvalidOperationException("Групповое занятие не найдено.");
            if (!context.Clients.Any(entity => entity.Id == item.ClientId))
            {
                throw new InvalidOperationException("Клиент не найден.");
            }
            if (context.Attendances.Any(entity => entity.ClientId == item.ClientId && entity.GroupSessionId == item.GroupSessionId))
            {
                throw new InvalidOperationException("Посещение этого занятия уже зарегистрировано для клиента.");
            }
            var count = context.Attendances.Count(entity => entity.GroupSessionId == item.GroupSessionId);
            if (count >= session.Capacity)
            {
                throw new InvalidOperationException("На занятии закончились свободные места.");
            }
            context.Attendances.Add(item);
            context.SaveChanges();
            transaction.Commit();
            logger.LogInformation("Посещение зарегистрировано Id={Id}", item.Id);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            logger.LogError(ex, "Ошибка регистрации посещения клиента {ClientId} на занятие {SessionId}", item.ClientId, item.GroupSessionId);
            throw;
        }
    }

    public void UpdateAttendance(Attendance item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Обновление посещения {Id}", item.Id);
        using var transaction = context.Database.BeginTransaction();
        try
        {
            var existingAttendance = context.Attendances.Find(item.Id)
                ?? throw new InvalidOperationException("Посещение для изменения не найдено.");
            var session = context.GroupSessions.SingleOrDefault(entity => entity.Id == item.GroupSessionId)
                ?? throw new InvalidOperationException("Групповое занятие не найдено.");
            if (!context.Clients.Any(entity => entity.Id == item.ClientId))
            {
                throw new InvalidOperationException("Клиент не найден.");
            }
            if (context.Attendances.Any(entity => entity.Id != item.Id && entity.ClientId == item.ClientId && entity.GroupSessionId == item.GroupSessionId))
            {
                throw new InvalidOperationException("Это посещение уже зарегистрировано для клиента.");
            }
            var registeredCount = context.Attendances.Count(entity => entity.Id != item.Id && entity.GroupSessionId == item.GroupSessionId);
            if (registeredCount >= session.Capacity)
            {
                throw new InvalidOperationException("На занятии закончились свободные места.");
            }
            context.Entry(existingAttendance).CurrentValues.SetValues(item);
            context.SaveChanges();
            transaction.Commit();
            logger.LogInformation("Посещение обновлено. Id={Id}", item.Id);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            logger.LogError(ex, "Ошибка изменения посещения {Id}", item.Id);
            throw;
        }
    }

    public void DeleteAttendance(int id)
    {
        logger.LogInformation("Удаление посещения {Id}", id);
        var item = context.Attendances.Find(id);
        if (item is null)
        {
            logger.LogWarning("Посещение {Id} не найдено", id);
            return;
        }
        context.Attendances.Remove(item);
        context.SaveChanges();
        logger.LogInformation("Посещение удалено {Id}", id);
    }
}
