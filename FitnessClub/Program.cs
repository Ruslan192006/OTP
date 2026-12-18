using FitnessClub.Repositories;
using FitnessClub.Repositories.Implementations;
using Unity;
using Unity.Lifetime;

namespace FitnessClub;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(CreateContainer().Resolve<FormFitnessClub>());
    }

    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();

        container.RegisterType<IClientRepository, ClientRepository>(new TransientLifetimeManager());
        container.RegisterType<ITrainerRepository, TrainerRepository>(new TransientLifetimeManager());
        container.RegisterType<IMembershipPlanRepository, MembershipPlanRepository>(new TransientLifetimeManager());
        container.RegisterType<ISubscriptionRepository, SubscriptionRepository>(new TransientLifetimeManager());
        container.RegisterType<IGroupSessionRepository, GroupSessionRepository>(new TransientLifetimeManager());
        container.RegisterType<IAttendanceRepository, AttendanceRepository>(new TransientLifetimeManager());

        return container;
    }
}
