using System;
using Microsoft.EntityFrameworkCore;

namespace Registration.Models
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for your tables
        public virtual DbSet<Course> Courses { get; set; }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<StudentCourseMapping> StudentCourseMappings { get; set; }
        public virtual DbSet<User> Users { get; set; } // Your custom User table

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
#warning Move connection string out of source code for security
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Registration;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Courses table
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Courses__3214EC07F1EAAD81");
                entity.Property(e => e.Title).HasMaxLength(150);
                entity.Property(e => e.Description).HasMaxLength(300);
                entity.Property(e => e.Fee).HasColumnType("decimal(18, 2)");
            });

            // Students table
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__student__3214EC07B7C7A2E2");
                entity.Property(e => e.Name).HasMaxLength(100).HasColumnName("name");
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.PhoneNo).HasMaxLength(50).HasColumnName("phone_no");
                entity.Property(e => e.Address).HasMaxLength(255);
                entity.Property(e => e.Gender).HasMaxLength(20);
                entity.Property(e => e.Course).HasMaxLength(100);
                entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
                entity.Property(e => e.PhotoPath).HasMaxLength(255);
            });

            // StudentCourseMapping table
            modelBuilder.Entity<StudentCourseMapping>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__StudentC__3214EC078CD27EE0");
                entity.ToTable("StudentCourseMapping");

                entity.HasOne(d => d.Course).WithMany(p => p.StudentCourseMappings)
                      .HasForeignKey(d => d.CourseId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK__StudentCo__Cours__03F0984C");

                entity.HasOne(d => d.Student).WithMany(p => p.StudentCourseMappings)
                      .HasForeignKey(d => d.StudentId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK__StudentCo__Stude__02FC7413");
            });

            // Users table
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07D9FD1ED4");
                entity.Property(e => e.Username).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.Password).HasMaxLength(200);
                entity.Property(e => e.Role)
                      .HasMaxLength(50)
                      .HasDefaultValue("User"); // default role is User
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
