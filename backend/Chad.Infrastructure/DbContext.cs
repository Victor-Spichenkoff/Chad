using Chad.Domain.Entities;
using Chad.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Chad.Infrastructure;

public class ChadDbContext : DbContext
{
    public DbSet<Profile> Profiles { get; set; }


    public ChadDbContext(DbContextOptions<ChadDbContext> options) : base(options)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ProfileConfiguration());
    }
}
