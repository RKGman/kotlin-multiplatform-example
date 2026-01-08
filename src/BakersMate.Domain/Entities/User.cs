namespace BakersMate.Domain.Entities;

public class User
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public bool IsEmailConfirmed { get; set; }
    public string? EmailConfirmationToken { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiry { get; set; }
    public int FailedLoginAttempts { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public bool IsActive { get; set; }

    // User Profile Fields (from REQ-PROFILE requirements)
    public string? BakeryName { get; set; }
    public string? FermentationSpeed { get; set; } // Fast, Normal, Slow
    public int? MaxLoavesPerDay { get; set; }
}
