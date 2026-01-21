using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace starwireAuth.Entities;
public class AuthDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants { get; set; }
   protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Set default schema
        builder.HasDefaultSchema("identity");
        
        builder.Entity<ApplicationUser>().ToTable("users", "identity");
        builder.Entity<IdentityRole>().ToTable("roles", "identity");
        builder.Entity<IdentityUserRole<string>>().ToTable("user_roles", "identity");
        builder.Entity<IdentityUserClaim<string>>().ToTable("user_claims", "identity");
        builder.Entity<IdentityUserLogin<string>>().ToTable("user_logins", "identity");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("role_claims", "identity");
        builder.Entity<IdentityUserToken<string>>().ToTable("user_tokens", "identity");
    }
}