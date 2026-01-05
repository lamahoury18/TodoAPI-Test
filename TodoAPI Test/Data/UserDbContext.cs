using Microsoft.EntityFrameworkCore;
using TodoAPI_Test.Entities;

namespace TodoAPI_Test.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<TodoAPI_Test.Entities.TodoAPI_Test> TodoAPI_Tests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TodoAPI_Test.Entities.TodoAPI_Test>(entity =>
            {
                // FIX: Changed Cascade to Restrict to avoid circular delete paths
                entity.HasMany(t => t.Subtasks)
                      .WithOne(t => t.Parent)
                      .HasForeignKey(t => t.ParentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(t => t.Dependencies)
                      .WithMany();

                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(t => t.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade); // Keep this as cascade
            });
        }
    }
}