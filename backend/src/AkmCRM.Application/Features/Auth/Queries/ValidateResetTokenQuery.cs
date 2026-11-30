namespace AkmCRM.Application.Features.Auth.Queries;

public class ValidateResetTokenQuery : IRequest<bool>
{
    public string Token { get; set; } = string.Empty;

    public class Handler(PasswordResetService reset) : IRequestHandler<ValidateResetTokenQuery, bool>
    {
        public async Task<bool> Handle(ValidateResetTokenQuery request, CancellationToken cancellationToken) =>
            await reset.FindValidAsync(request.Token, cancellationToken) is not null;
    }
}
