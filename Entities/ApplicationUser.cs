using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace starwireAuth.Entities
{
  [Table("users", Schema = "identity")]
public class ApplicationUser : IdentityUser
{
    // Custom properties
    [MaxLength(100)]
    public string? FirstName { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    // Tenant relationship - one user belongs to one tenant
    [Required]
    public Guid? TenantId { get; set; }

    // Navigation property to tenant
    [ForeignKey(nameof(TenantId))]
    public  Tenant Tenant { get; set; } = null!;
    [NotMapped]
    public string FullName => $"{FirstName} {LastName}".Trim();
}
}