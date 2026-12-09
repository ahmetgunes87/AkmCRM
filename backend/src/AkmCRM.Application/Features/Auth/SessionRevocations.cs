using System.Collections.Concurrent;

namespace AkmCRM.Application.Features.Auth;

/// <summary>
/// Kapatılan oturumların kimlikleri. Erişim jetonu kısa ömürlü (dakikalar) olsa da kapatılan oturumun jetonu
/// bir sonraki istekte geçersiz sayılır (PermissionClaimsTransformation). Kayıtlar jeton ömrü kadar tutulur.
/// </summary>
public class SessionRevocations
{
    /// <summary>Erişim jetonu ömründen (15 dk) uzun olmalı.</summary>
    private static readonly TimeSpan Keep = TimeSpan.FromHours(1);

    private readonly ConcurrentDictionary<Guid, DateTime> _revoked = new();

    // "sid" yerine özel ad: JWT okuyucusu standart adları başka claim türlerine eşleyebiliyor.
    public const string ClaimType = "akm_sid";

    public void Revoke(IEnumerable<Guid> sessionIds)
    {
        DateTime now = DateTime.UtcNow;
        foreach (Guid id in sessionIds)
            _revoked[id] = now + Keep;
        foreach ((Guid id, DateTime until) in _revoked)
            if (until < now)
                _revoked.TryRemove(id, out _);
    }

    public bool IsRevoked(Guid sessionId) => _revoked.TryGetValue(sessionId, out DateTime until) && until > DateTime.UtcNow;
}
