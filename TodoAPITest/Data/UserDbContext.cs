using Microsoft.EntityFrameworkCore;
using TodoAPITest.Entities;

namespace TodoAPITest.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<TodoAPITest.Entities.TodoAPITest> TodoAPITests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TodoAPITest.Entities.TodoAPITest>(entity =>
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