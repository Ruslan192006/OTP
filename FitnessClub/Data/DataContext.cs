using FitnessClub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FitnessClub.Data;

public class DataContext : DbContext
{
    public DataContext() { }
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<MembershipPlan> MembershipPlans => Set<MembershipPlan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<GroupSession> GroupSessions => Set<GroupSession>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables().Build();
        var connectionString = Environment.GetEnvironmentVariable("FITNESSCLUB_CONNECTION")
            ?? configuration.GetConnectionString("FitnessClub")
            ?? "Host=localhost;Port=5432;Database=fitnessclub;Username=postgres;Password=CHANGE_ME";
        optionsBuilder.UseNpgsql(connectionString);
    }

    // Для расписания и дат посещений храним локальные значения без преобразования в UTC.
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>()
            .HaveColumnType("timestamp without time zone");
        configurationBuilder.Properties<DateTime?>()
            .HaveColumnType("timestamp without time zone");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(e =>
        {
            e.ToTable("clients");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(25).IsRequired();
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(120).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });
        modelBuilder.Entity<Trainer>(e =>
        {
            e.ToTable("trainers");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            e.Property(x => x.Specialization).HasColumnName("specialization").HasMaxLength(100).IsRequired();
            e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(25).IsRequired();
        });
        modelBuilder.Entity<MembershipPlan>(e =>
        {
            e.ToTable("membership_plans");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            e.Property(x => x.Duration).HasColumnName("duration").HasConversion<int>().IsRequired();
            e.Property(x => x.Price).HasColumnName("price").HasPrecision(12, 2).IsRequired();
        });
        modelBuilder.Entity<Subscription>(e =>
        {
            e.ToTable("subscriptions");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(x => x.ClientId).HasColumnName("client_id").IsRequired();
            e.Property(x => x.MembershipPlanId).HasColumnName("membership_plan_id").IsRequired();
            e.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date").IsRequired();
            e.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date").IsRequired();
            e.Property(x => x.PaidAmount).HasColumnName("paid_amount").HasPrecision(12, 2).IsRequired();
            e.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<MembershipPlan>().WithMany().HasForeignKey(x => x.MembershipPlanId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<GroupSession>(e =>
        {
            e.ToTable("group_sessions");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(100).IsRequired();
            e.Property(x => x.Direction).HasColumnName("direction").HasConversion<int>().IsRequired();
            e.Property(x => x.TrainerId).HasColumnName("trainer_id").IsRequired();
            e.Property(x => x.StartsAt).HasColumnName("starts_at").IsRequired();
            e.Property(x => x.Capacity).HasColumnName("capacity").IsRequired();
            e.HasOne<Trainer>().WithMany().HasForeignKey(x => x.TrainerId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Attendance>(e =>
        {
            e.ToTable("attendances");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(x => x.ClientId).HasColumnName("client_id").IsRequired();
            e.Property(x => x.GroupSessionId).HasColumnName("group_session_id").IsRequired();
            e.Property(x => x.VisitDate).HasColumnName("visit_date").IsRequired();
            e.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<GroupSession>().WithMany().HasForeignKey(x => x.GroupSessionId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.ClientId, x.GroupSessionId }).IsUnique();
        });
    }
}
