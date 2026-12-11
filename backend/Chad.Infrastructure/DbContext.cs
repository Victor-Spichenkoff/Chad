using Chad.Domain.Entities;
using Chad.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Chad.Infrastructure;

public class ChadDbContext : DbContext
{
    public DbSet<Profile> Profiles { get; set; }
    // public DbSet<User> Users { get; set; }
    public DbSet<Model> Models { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Message> Messages { get; set; }


    public ChadDbContext(DbContextOptions<ChadDbContext> options) : base(options)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ProfileConfiguration());
        // modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new ModelConfiguration());
        modelBuilder.ApplyConfiguration(new ConversationConfiguration());
        modelBuilder.ApplyConfiguration(new MessageConfiguration());
    }
}
