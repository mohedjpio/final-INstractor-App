using InstructorApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InstructorApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course>     Courses     { get; set; }
        public DbSet<Trainee>    Trainees    { get; set; }
        public DbSet<CrsResult>  CrsResults  { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Many-to-Many: Instructor ↔ Course ────────────────────────────
            modelBuilder.Entity<Instructor>()
                .HasMany(i => i.TaughtCourses)
                .WithMany(c => c.Instructors)
                .UsingEntity(j => j.ToTable("CourseInstructor"));

            // ── Many-to-Many: Instructor ↔ Department ────────────────────────
            modelBuilder.Entity<Instructor>()
                .HasMany(i => i.Departments)
                .WithMany(d => d.Instructors)
                .UsingEntity(j => j.ToTable("DepartmentInstructor"));

            // ── Restrict deletes to avoid cascade cycles ──────────────────────
            modelBuilder.Entity<CrsResult>()
                .HasOne(r => r.Course)
                .WithMany(c => c.CrsResults)
                .HasForeignKey(r => r.CrsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CrsResult>()
                .HasOne(r => r.Trainee)
                .WithMany(t => t.CrsResults)
                .HasForeignKey(r => r.TraineeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Seed: Departments ─────────────────────────────────────────────
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Information Technology", Manager = "Dr. Ahmed" },
                new Department { Id = 2, Name = "Computer Science",       Manager = "Dr. Sara"  }
            );

            // ── Seed: Courses ─────────────────────────────────────────────────
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "Windows Programming", Degree = "A", MinDegree = 60, Hrs = 3, DeptId = 1 },
                new Course { Id = 2, Name = "Database Systems",    Degree = "B", MinDegree = 55, Hrs = 3, DeptId = 1 },
                new Course { Id = 3, Name = "Web Development",     Degree = "A", MinDegree = 60, Hrs = 3, DeptId = 2 }
            );

            // ── Seed: Instructors ─────────────────────────────────────────────
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { Id = 1, Name = "Dr. Radwa Rady",   Salary = 12000, Address = "Cairo"      },
                new Instructor { Id = 2, Name = "Eng. Mohamed Ali", Salary = 8000,  Address = "Alexandria" },
                new Instructor { Id = 3, Name = "Eng. Nour Hassan", Salary = 7500,  Address = "Giza"       }
            );

            // ── Seed: Trainees ────────────────────────────────────────────────
            modelBuilder.Entity<Trainee>().HasData(
                new Trainee { Id = 1, Name = "Ahmed Sayed",    Address = "Cairo",      Grade = "A", DeptId = 1 },
                new Trainee { Id = 2, Name = "Mona Tarek",     Address = "Alexandria", Grade = "B", DeptId = 1 },
                new Trainee { Id = 3, Name = "Khaled Ibrahim", Address = "Giza",       Grade = "A", DeptId = 2 }
            );

            // ── Seed: CrsResults ──────────────────────────────────────────────
            modelBuilder.Entity<CrsResult>().HasData(
                new CrsResult { Id = 1, Degree = "A",  CrsId = 1, TraineeId = 1 },
                new CrsResult { Id = 2, Degree = "B+", CrsId = 2, TraineeId = 2 },
                new CrsResult { Id = 3, Degree = "A-", CrsId = 3, TraineeId = 3 }
            );
        }
    }
}
