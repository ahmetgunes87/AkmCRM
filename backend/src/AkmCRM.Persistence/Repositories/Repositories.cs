using AkmCRM.Application.Common;
using AkmCRM.Domain;
using AkmCRM.Domain.Entities;
using AkmCRM.Persistence.Contexts;
using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Persistence.Repositories;

/// <summary>nArchitecture deposu; zaman damgalarını UTC yerine veritabanının kullandığı Türkiye saatiyle yazar.</summary>
public abstract class AkmRepository<TEntity, TId>(AkmCrmDbContext context)
    : EfRepositoryBase<TEntity, TId, AkmCrmDbContext>(context)
    where TEntity : Entity<TId>
{
    protected override void EditEntityPropertiesToAdd(TEntity entity) => entity.CreatedDate = Clock.Now;

    protected override void EditEntityPropertiesToUpdate(TEntity entity) => entity.UpdatedDate = Clock.Now;

    protected override void EditEntityPropertiesToDelete(TEntity entity) => entity.DeletedDate = Clock.Now;

    protected override void EditRelationEntityPropertiesToCascadeSoftDelete(IEntityTimestamps entity) => entity.DeletedDate = Clock.Now;
}

public class AdvanceRepository(AkmCrmDbContext c) : AkmRepository<Advance, int>(c), IAdvanceRepository;
public class AdvanceSettingRepository(AkmCrmDbContext c) : AkmRepository<AdvanceSetting, int>(c), IAdvanceSettingRepository;
public class AnnouncementRepository(AkmCrmDbContext c) : AkmRepository<Announcement, int>(c), IAnnouncementRepository;
public class CityRepository(AkmCrmDbContext c) : AkmRepository<City, int>(c), ICityRepository;
public class CollectionDataRepository(AkmCrmDbContext c) : AkmRepository<CollectionData, int>(c), ICollectionDataRepository;
public class CostRepository(AkmCrmDbContext c) : AkmRepository<Cost, int>(c), ICostRepository;
public class DemandRepository(AkmCrmDbContext c) : AkmRepository<Demand, int>(c), IDemandRepository;
public class DistrictRepository(AkmCrmDbContext c) : AkmRepository<District, int>(c), IDistrictRepository;
public class EmployeeOfTheMonthRepository(AkmCrmDbContext c) : AkmRepository<EmployeeOfTheMonth, int>(c), IEmployeeOfTheMonthRepository;
public class LogRepository(AkmCrmDbContext c) : AkmRepository<Log, long>(c), ILogRepository;
public class MunicipalityRepository(AkmCrmDbContext c) : AkmRepository<Municipality, int>(c), IMunicipalityRepository;
public class PersonnelDocumentRepository(AkmCrmDbContext c) : AkmRepository<PersonnelDocument, int>(c), IPersonnelDocumentRepository;
public class PollRepository(AkmCrmDbContext c) : AkmRepository<Poll, int>(c), IPollRepository;
public class PollOptionRepository(AkmCrmDbContext c) : AkmRepository<PollOption, int>(c), IPollOptionRepository;
public class PollVoteRepository(AkmCrmDbContext c) : AkmRepository<PollVote, int>(c), IPollVoteRepository;
public class NotificationRepository(AkmCrmDbContext c) : AkmRepository<Notification, int>(c), INotificationRepository;
public class OperationClaimRepository(AkmCrmDbContext c) : AkmRepository<OperationClaim, int>(c), IOperationClaimRepository;
public class OtpAuthenticatorRepository(AkmCrmDbContext c) : AkmRepository<OtpAuthenticator, int>(c), IOtpAuthenticatorRepository;
public class PasswordResetTokenRepository(AkmCrmDbContext c) : AkmRepository<PasswordResetToken, Guid>(c), IPasswordResetTokenRepository;
public class PermitRepository(AkmCrmDbContext c) : AkmRepository<Permit, int>(c), IPermitRepository;
public class ProductRepository(AkmCrmDbContext c) : AkmRepository<Product, int>(c), IProductRepository;
public class RefreshTokenRepository(AkmCrmDbContext c) : AkmRepository<RefreshToken, Guid>(c), IRefreshTokenRepository;
public class RoleRepository(AkmCrmDbContext c) : AkmRepository<Role, int>(c), IRoleRepository;
public class RoleOperationClaimRepository(AkmCrmDbContext c) : AkmRepository<RoleOperationClaim, int>(c), IRoleOperationClaimRepository;
public class ScanDataRepository(AkmCrmDbContext c) : AkmRepository<ScanData, long>(c), IScanDataRepository;
public class TicketRepository(AkmCrmDbContext c) : AkmRepository<Ticket, int>(c), ITicketRepository;
public class TicketMessageRepository(AkmCrmDbContext c) : AkmRepository<TicketMessage, long>(c), ITicketMessageRepository;
public class TownRepository(AkmCrmDbContext c) : AkmRepository<Town, int>(c), ITownRepository;
public class UserDetailRepository(AkmCrmDbContext c) : AkmRepository<UserDetail, int>(c), IUserDetailRepository;
public class UserRepository(AkmCrmDbContext c) : AkmRepository<User, int>(c), IUserRepository;
public class UserOperationClaimRepository(AkmCrmDbContext c) : AkmRepository<UserOperationClaim, int>(c), IUserOperationClaimRepository;
public class UserRoleRepository(AkmCrmDbContext c) : AkmRepository<UserRole, int>(c), IUserRoleRepository;
