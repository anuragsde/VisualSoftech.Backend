using Microsoft.EntityFrameworkCore;

namespace VisualSoftech.Backend.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ✅ DbSets
        public DbSet<State> States { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<StudentMaster> StudentMasters { get; set; }
        public DbSet<StudentDetail> StudentDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ Correct table name mapping for "User" (SQL table is singular)
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<State>().ToTable("State");
            modelBuilder.Entity<StudentMaster>().ToTable("Student_Master");
            modelBuilder.Entity<StudentDetail>().ToTable("Student_Detail");


            // ✅ Explicitly set Primary Keys for all entities
            modelBuilder.Entity<User>().HasKey(u => u.UserId);
            modelBuilder.Entity<State>().HasKey(s => s.Id);
            modelBuilder.Entity<StudentMaster>().HasKey(s => s.StudentId);
            modelBuilder.Entity<StudentDetail>().HasKey(d => d.DetailId);

            // ✅ Relationships
            modelBuilder.Entity<StudentDetail>()
                .HasOne(d => d.Student)
                .WithMany(s => s.Subjects)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentMaster>()
                .HasOne(s => s.State)
                .WithMany(st => st.Students)
                .HasForeignKey(s => s.StateId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
