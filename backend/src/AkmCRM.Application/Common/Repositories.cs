using AkmCRM.Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Application.Common;

public interface IAdvanceRepository : IAsyncRepository<Advance, int>;
public interface IAnnouncementRepository : IAsyncRepository<Announcement, int>;
public interface ICityRepository : IAsyncRepository<City, int>;
public interface ICollectionDataRepository : IAsyncRepository<CollectionData, int>;
public interface ICostRepository : IAsyncRepository<Cost, int>;
public interface IDemandRepository : IAsyncRepository<Demand, int>;
public interface IDistrictRepository : IAsyncRepository<District, int>;
public interface IEmployeeOfTheMonthRepository : IAsyncRepository<EmployeeOfTheMonth, int>;
public interface ILogRepository : IAsyncRepository<Log, long>;
public interface IOperationClaimRepository : IAsyncRepository<OperationClaim, int>;
public interface IOtpAuthenticatorRepository : IAsyncRepository<OtpAuthenticator, int>;
public interface IPermitRepository : IAsyncRepository<Permit, int>;
public interface IProductRepository : IAsyncRepository<Product, int>;
public interface IRefreshTokenRepository : IAsyncRepository<RefreshToken, Guid>;
public interface IRoleRepository : IAsyncRepository<Role, int>;
public interface IRoleOperationClaimRepository : IAsyncRepository<RoleOperationClaim, int>;
public interface IScanDataRepository : IAsyncRepository<ScanData, long>;
public interface ITicketRepository : IAsyncRepository<Ticket, int>;
public interface ITicketMessageRepository : IAsyncRepository<TicketMessage, long>;
public interface ITownRepository : IAsyncRepository<Town, int>;
public interface IUserDetailRepository : IAsyncRepository<UserDetail, int>;
public interface IUserRepository : IAsyncRepository<User, int>;
public interface IUserOperationClaimRepository : IAsyncRepository<UserOperationClaim, int>;
public interface IUserRoleRepository : IAsyncRepository<UserRole, int>;
