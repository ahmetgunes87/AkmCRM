namespace AkmCRM.Application.Features.Auth.Commands;

public class RefreshCommand : IRequest<AuthResult>
{
    public string? Token { get; set; }

    public class Handler(IRefreshTokenRepository refreshTokenRepository, IUserRepository userRepository, AuthTokenService tokens)
        : IRequestHandler<RefreshCommand, AuthResult>
    {
        public async Task<AuthResult> Handle(RefreshCommand request, CancellationToken cancellationToken)
        {
            AuthorizationException expired = new("Oturumunuz sona erdi. Lütfen tekrar giriş yapın.");
            if (string.IsNullOrEmpty(request.Token))
                throw expired;

            string hash = AuthTokenService.HashToken(request.Token);
            RefreshToken? current = await refreshTokenRepository.GetAsync(x => x.Token == hash, enableTracking: false, cancellationToken: cancellationToken);
            if (current is null)
                throw expired;
            if (current.RevokedDate is { } revoked)
            {
                // Döndürülmüş bir token'ın sonradan kullanılması çalınma belirtisidir; eşzamanlı sekmeler için kısa tolerans.
                if (current.ReplacedByToken is not null && revoked < DateTime.UtcNow.AddMinutes(-1))
                    await tokens.RevokeAllAsync(current.UserId, "Token yeniden kullanıldı", cancellationToken);
                throw expired;
            }
            if (current.ExpirationDate <= DateTime.UtcNow)
                throw expired;

            User? user = await userRepository.GetAsync(x => x.Id == current.UserId, enableTracking: false, cancellationToken: cancellationToken);
            if (user is not { IsActive: true })
                throw expired;

            int rotated = await refreshTokenRepository
                .Query()
                .Where(x => x.Id == current.Id && x.RevokedDate == null)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(x => x.RevokedDate, DateTime.UtcNow)
                        .SetProperty(x => x.RevokedByIp, tokens.IpAddress)
                        .SetProperty(x => x.ReasonRevoked, "Yenilendi"),
                    cancellationToken
                );
            if (rotated == 0)
                throw expired;

            AuthResult result = await tokens.CreateAsync(user, current.IsPersistent, cancellationToken, current);
            string newHash = AuthTokenService.HashToken(result.RefreshToken);
            await refreshTokenRepository
                .Query()
                .Where(x => x.Id == current.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ReplacedByToken, newHash), cancellationToken);
            return result;
        }
    }
}
