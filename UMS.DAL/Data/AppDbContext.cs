using Microsoft.EntityFrameworkCore;
using UMS.DAL.Models;
using UMS.DAL.Models.UMS.DAL.Models;

namespace UMS.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options
        ) : base(options) { }

        public DbSet<Student> students { get; set; }
        public DbSet<Course> courses { get; set; }
        public DbSet<Semester> semesters { get; set; }
        public DbSet<Registration> registrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Registration>()
                .HasIndex(r => new
                {
                    r.StudentId,
                    r.CourseId,
                    r.SemesterId
                })
                .IsUnique();
        }
    }
}