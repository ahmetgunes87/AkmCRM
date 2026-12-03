using System.Linq.Expressions;
using System.Reflection;
using AkmCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;
using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Persistence.Contexts;

public class AkmCrmDbContext(DbContextOptions<AkmCrmDbContext> options) : DbContext(options)
{
    public DbSet<Advance> Advances => Set<Advance>();
    public DbSet<AdvanceSetting> AdvanceSettings => Set<AdvanceSetting>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<CollectionData> CollectionDatas => Set<CollectionData>();
    public DbSet<Cost> Costs => Set<Cost>();
    public DbSet<Demand> Demands => Set<Demand>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<EmployeeOfTheMonth> EmployeeOfTheMonths => Set<EmployeeOfTheMonth>();
    public DbSet<Log> Logs => Set<Log>();
    public DbSet<Municipality> Municipalities => Set<Municipality>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<PersonnelDocument> PersonnelDocuments => Set<PersonnelDocument>();
    public DbSet<Poll> Polls => Set<Poll>();
    public DbSet<PollOption> PollOptions => Set<PollOption>();
    public DbSet<PollVote> PollVotes => Set<PollVote>();
    public DbSet<OperationClaim> OperationClaims => Set<OperationClaim>();
    public DbSet<LogArchive> LogArchives => Set<LogArchive>();
    public DbSet<OtpAuthenticator> OtpAuthenticators => Set<OtpAuthenticator>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<Permit> Permits => Set<Permit>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<RoleOperationClaim> RoleOperationClaims => Set<RoleOperationClaim>();
    public DbSet<ScanData> ScanDatas => Set<ScanData>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketMessage> TicketMessages => Set<TicketMessage>();
    public DbSet<Town> Towns => Set<Town>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserDetail> UserDetails => Set<UserDetail>();
    public DbSet<UserOperationClaim> UserOperationClaims => Set<UserOperationClaim>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        // Zorunlu ilişkilerin hedefi olan konum ve rol kayıtları kullanımdayken silinmez; kullanıcı ve üründe filtre yoktur.
        optionsBuilder.ConfigureWarnings(x => x.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));

    protected override void ConfigureConventions(ModelConfigurationBuilder builder) => builder.Properties<decimal>().HavePrecision(18, 2);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        foreach (IMutableEntityType type in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(IEntityTimestamps).IsAssignableFrom(type.ClrType))
                continue;
            foreach (IMutableForeignKey key in type.GetForeignKeys())
                key.DeleteBehavior = DeleteBehavior.NoAction;
            // Silinen kullanıcı ve ürünün adı geçmiş kayıtlarda görünmeye devam eder. Filtre olsaydı o kayıtlar da listeden düşerdi;
            // bu nedenle bu iki tabloda silinmişler sorgularda açıkça elenir (DeletedDate == null).
            if (type.ClrType == typeof(User) || type.ClrType == typeof(Product))
                continue;
            // nArchitecture soft delete filtresi: !x.DeletedDate.HasValue
            ParameterExpression x = Expression.Parameter(type.ClrType);
            Expression deleted = Expression.Property(x, nameof(IEntityTimestamps.DeletedDate));
            modelBuilder.Entity(type.ClrType).HasQueryFilter(
                Expression.Lambda(Expression.Not(Expression.Property(deleted, nameof(Nullable<DateTime>.HasValue))), x));
        }
    }
}
