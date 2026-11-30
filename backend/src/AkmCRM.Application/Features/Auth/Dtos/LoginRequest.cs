using NArchitecture.Core.Application.Dtos;

namespace AkmCRM.Application.Features.Auth;

public class LoginRequest : UserForLoginDto
{
    /// <summary>true: oturum 30 gün sürer. false: tarayıcı kapanınca biter.</summary>
    public bool RememberMe { get; set; }
}
