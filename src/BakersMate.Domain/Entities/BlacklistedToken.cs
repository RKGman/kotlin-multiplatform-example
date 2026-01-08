namespace BakersMate.Domain.Entities;

public class BlacklistedToken
{
    public Guid Id { get; set; }
    public string TokenJti { get; set; } = string.Empty; // JWT ID (jti claim)
    public Guid UserId { get; set; }
    public DateTime BlacklistedAt { get; set; }
    public DateTime ExpiresAt { get; set; } // Token's original expiration time
}
