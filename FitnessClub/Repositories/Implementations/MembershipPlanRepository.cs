using FitnessClub.Data;
using FitnessClub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Repositories.Implementations;

public class MembershipPlanRepository(DataContext context, ILogger<MembershipPlanRepository> logger) : IMembershipPlanRepository
{
    public IEnumerable<MembershipPlan> ReadMembershipPlans()
    {
        logger.LogInformation("Чтение тарифов");
        var membershipPlanRecords = context.MembershipPlans.AsNoTracking().OrderBy(entity => entity.Id).ToList();
        logger.LogInformation("Получено тарифов: {Count}", membershipPlanRecords.Count);
        return membershipPlanRecords;
    }

    public MembershipPlan? ReadMembershipPlanById(int id) => context.MembershipPlans.AsNoTracking().FirstOrDefault(entity => entity.Id == id);

    public void CreateMembershipPlan(MembershipPlan item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Создание тарифа {Name}", item.Name);
        context.MembershipPlans.Add(item);
        context.SaveChanges();
        logger.LogInformation("Тариф создан Id={Id}", item.Id);
    }

    public void UpdateMembershipPlan(MembershipPlan item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Обновление тарифа {Id}", item.Id);
        var existingMembershipPlan = context.MembershipPlans.Find(item.Id);
        if (existingMembershipPlan is null)
        {
            throw new InvalidOperationException("Запись для изменения не найдена.");
        }
        context.Entry(existingMembershipPlan).CurrentValues.SetValues(item);
        context.SaveChanges();
        logger.LogInformation("Запись обновлена. Id={Id}", item.Id);
    }

    public void DeleteMembershipPlan(int id)
    {
        logger.LogInformation("Удаление тарифа {Id}", id);
        var item = context.MembershipPlans.Find(id);
        if (item is null)
        {
            logger.LogWarning("Тариф {Id} не найден", id);
            return;
        }
        context.MembershipPlans.Remove(item);
        context.SaveChanges();
    }
}
