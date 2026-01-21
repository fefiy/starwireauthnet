using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace starwireAuth.Entities
{
  [Table("tenants", Schema = "identity")]
public class Tenant
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public string Code { get; set; } = null!;

    [Required]
    public string SchemaName { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
}