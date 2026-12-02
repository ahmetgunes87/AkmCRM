using AkmCRM.Application.Features.Auth;
using NArchitecture.Core.Security.Enums;

namespace AkmCRM.Application.Features.Account;

public record OtpSetupDto(string Secret, string Uri);

public class StartOtpCommand : IRequest<OtpSetupDto>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(IUserRepository users, OtpService otp, ICurrentUser currentUser) : IRequestHandler<StartOtpCommand, OtpSetupDto>
    {
        public async Task<OtpSetupDto> Handle(StartOtpCommand request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == currentUser.Id, enableTracking: false, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            if (OtpService.IsEnabled(user))
                throw new BusinessException("İki aşamalı doğrulama zaten açık.");
            (string secret, string uri) = await otp.StartAsync(user, cancellationToken);
            return new OtpSetupDto(secret, uri);
        }
    }
}

public class VerifyOtpCommand : IRequest, ISecuredRequest
{
    public string Code { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [];

    public class Handler(IUserRepository users, IOtpAuthenticatorRepository otps, OtpService otp, ICurrentUser currentUser, IAuditLogger audit)
        : IRequestHandler<VerifyOtpCommand>
    {
        public async Task Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == currentUser.Id, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            OtpAuthenticator authenticator = (await otp.FindAsync(user.Id, cancellationToken)).EnsureFound("Doğrulama kurulumu");
            if (OtpService.IsEnabled(user) || !await otp.VerifyAsync(authenticator, request.Code, cancellationToken))
                throw new BusinessException("Doğrulama kodu hatalı.");
            authenticator.IsVerified = true;
            await otps.UpdateAsync(authenticator, cancellationToken);
            user.AuthenticatorType = AuthenticatorType.Otp;
            await users.UpdateAsync(user, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Account, "adlı kullanıcı iki aşamalı doğrulamayı açtı.", cancellationToken: cancellationToken);
        }
    }
}

public class DisableOtpCommand : IRequest, ISecuredRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [];

    public class Handler(IUserRepository users, OtpService otp, ICurrentUser currentUser, IAuditLogger audit) : IRequestHandler<DisableOtpCommand>
    {
        public async Task Handle(DisableOtpCommand request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == currentUser.Id, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            if (!PasswordService.Verify(user, request.CurrentPassword))
                throw new BusinessException("Mevcut parolanızı hatalı girdiniz.");
            user.AuthenticatorType = AuthenticatorType.None;
            await users.UpdateAsync(user, cancellationToken);
            await otp.RemoveAsync(user.Id, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Account, "adlı kullanıcı iki aşamalı doğrulamayı kapattı.", cancellationToken: cancellationToken);
        }
    }
}

/// <summary>Telefonunu kaybeden kullanıcı için; yalnızca Admin.</summary>
public class ResetUserOtpCommand : IRequest, ISecuredRequest
{
    public int UserId { get; set; }
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Handler(IUserRepository users, OtpService otp, AuthTokenService tokens, IAuditLogger audit) : IRequestHandler<ResetUserOtpCommand>
    {
        public async Task Handle(ResetUserOtpCommand request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == request.UserId && x.DeletedDate == null, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            user.AuthenticatorType = AuthenticatorType.None;
            await users.UpdateAsync(user, cancellationToken);
            await otp.RemoveAsync(user.Id, cancellationToken);
            await tokens.RevokeAllAsync(user.Id, "İki aşamalı doğrulama sıfırlandı", cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Users, $"adlı kullanıcı tarafından #{user.Id} {user.FullName} iki aşamalı doğrulaması sıfırlandı.", cancellationToken: cancellationToken);
        }
    }
}
