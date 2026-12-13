using GestionTH.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionTH.Infrastructure.Persistence;

public class GestionThDbContext : IdentityDbContext<ApplicationUser>
{
    public GestionThDbContext(DbContextOptions<GestionThDbContext> options)
        : base(options) { }
}