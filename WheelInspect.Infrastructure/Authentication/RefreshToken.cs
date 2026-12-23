namespace WheelInspect.Infrastructure.Authentication;

public sealed class RefreshToken
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid FamilyId { get; private set; }

    public string TokenHash { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }

    public Guid? ReplacedByTokenId { get; private set; }
    public string? SecurityStamp { get; private set; }
    public byte[] RowVersion { get; private set; } = null!;

    private RefreshToken()
    {
    }

    public RefreshToken(
        Guid userId,
    Guid familyId,
    string tokenHash,
    DateTimeOffset createdAt,
    DateTimeOffset expiresAt,
    string securityStamp)
    {
        if (userId == Guid.Empty || familyId == Guid.Empty)
            throw new ArgumentException("Invalid session identifiers.");

        if (tokenHash is null || tokenHash.Length != 64 ||
            !tokenHash.All(Uri.IsHexDigit))
            throw new ArgumentException("Invalid token hash.");

        if (expiresAt <= createdAt)
            throw new ArgumentException("Invalid expiration date.");

        Id = Guid.NewGuid();
        UserId = userId;
        FamilyId = familyId;
        TokenHash = tokenHash;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        SecurityStamp = securityStamp;
    }

    public bool IsActive(DateTimeOffset now)
    {
        return RevokedAt is null && ExpiresAt > now;
    }

    public void Revoke(
        DateTimeOffset now,
        Guid? replacedByTokenId = null)
    {
        if (RevokedAt.HasValue)
            return;

        RevokedAt = now;
        ReplacedByTokenId = replacedByTokenId;
    }
}