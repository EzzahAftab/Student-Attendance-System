using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace StudentAttendanceSystem.Models
{
	public class AppDbContext: DbContext
	{
        public AppDbContext() : base("DefaultConnection") { }
        public DbSet<Student> Students { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<StudentClass> StudentClasses { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Prevent pluralizing table names
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Composite key for join table
            modelBuilder.Entity<StudentClass>()
                .HasKey(sc => new { sc.StudentId, sc.ClassId });

            // Relationships
            modelBuilder.Entity<StudentClass>()
                .HasRequired(sc => sc.Student)
                .WithMany(s => s.StudentClasses)
                .HasForeignKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentClass>()
                .HasRequired(sc => sc.Class)
                .WithMany(c => c.StudentClasses)
                .HasForeignKey(sc => sc.ClassId);

            // Unique index on RegistrationNumber
            modelBuilder.Entity<Student>()
                .Property(s => s.RegistrationNumber)
                .HasMaxLength(100)
                .IsRequired();

            

            base.OnModelCreating(modelBuilder);
        }

    }
}