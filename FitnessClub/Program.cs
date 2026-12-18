using FitnessClub.Data;
using FitnessClub.Repositories;
using FitnessClub.Repositories.Implementations;
using FitnessClub.Reports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using Unity;
using Unity.Lifetime;

namespace FitnessClub;

internal static class Program
{
    private static ILoggerFactory? _loggerFactory;

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .Build();
        Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "Logs"));
        Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
        _loggerFactory = LoggerFactory.Create(builder => builder.AddSerilog(Log.Logger));
        Log.Information("Запуск приложения учёта фитнес-клуба");

        try
        {
            using var container = CreateContainer(_loggerFactory);
            Log.Information("Проверка миграций PostgreSQL");
            DatabaseUpgrade.Apply(container.Resolve<DataContext>());
            Log.Information("Схема PostgreSQL актуальна");
            Application.Run(container.Resolve<FormFitnessClub>());
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Критическая ошибка приложения");
            MessageBox.Show($"Не удалось запустить приложение: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Log.Information("Завершение работы приложения");
            Log.CloseAndFlush();
            _loggerFactory?.Dispose();
        }
    }

    private static IUnityContainer CreateContainer(ILoggerFactory loggerFactory)
    {
        var container = new UnityContainer();
        container.RegisterType<DataContext>(new ContainerControlledLifetimeManager());
        container.RegisterInstance(loggerFactory.CreateLogger<ClientRepository>());
        container.RegisterInstance(loggerFactory.CreateLogger<TrainerRepository>());
        container.RegisterInstance(loggerFactory.CreateLogger<MembershipPlanRepository>());
        container.RegisterInstance(loggerFactory.CreateLogger<SubscriptionRepository>());
        container.RegisterInstance(loggerFactory.CreateLogger<GroupSessionRepository>());
        container.RegisterInstance(loggerFactory.CreateLogger<AttendanceRepository>());
        container.RegisterType<IClientRepository, ClientRepository>(new TransientLifetimeManager());
        container.RegisterType<ITrainerRepository, TrainerRepository>(new TransientLifetimeManager());
        container.RegisterType<IMembershipPlanRepository, MembershipPlanRepository>(new TransientLifetimeManager());
        container.RegisterType<ISubscriptionRepository, SubscriptionRepository>(new TransientLifetimeManager());
        container.RegisterType<IGroupSessionRepository, GroupSessionRepository>(new TransientLifetimeManager());
        container.RegisterType<IAttendanceRepository, AttendanceRepository>(new TransientLifetimeManager());
        container.RegisterType<CatalogReport>();
        container.RegisterType<ClientOperationsReport>();
        container.RegisterType<AttendanceReport>();

        return container;
    }
}
