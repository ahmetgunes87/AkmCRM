namespace AkmCRM.Application.Features.Auth.Commands;

public class LogoutCommand : IRequest
{
    public string? Token { get; set; }

    public class Handler(IRefreshTokenRepository refreshTokenRepository, AuthTokenService tokens, IAuditLogger audit)
        : IRequestHandler<LogoutCommand>
    {
        public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.Token))
                return;
            string hash = AuthTokenService.HashToken(request.Token);
            RefreshToken? current = await refreshTokenRepository.GetAsync(
                x => x.Token == hash && x.RevokedDate == null, cancellationToken: cancellationToken);
            if (current is null)
                return;
            current.RevokedDate = DateTime.UtcNow;
            current.RevokedByIp = tokens.IpAddress;
            current.ReasonRevoked = "Çıkış yapıldı";
            await refreshTokenRepository.UpdateAsync(current, cancellationToken);
            tokens.MarkRevoked(current.SessionId);
            await audit.AddAsync(LogOperations.Logout, LogModules.Session, "adlı kullanıcı sistemden çıkış yaptı.", current.UserId, cancellationToken);
        }
    }
}
