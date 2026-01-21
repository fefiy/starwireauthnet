using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace starwireAuth.Entities
{
  [Table("roles", Schema = "identity")]
public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    
    public bool IsSystemRole { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
}