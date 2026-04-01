using System;
using Microsoft.EntityFrameworkCore;
using LearningEcosystem.Models;

namespace LearningEcosystem.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Person> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<QuizAttempt> QuizAttempts { get; set; }
        public DbSet<CourseReview> CourseReviews { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<LessonCompletion> LessonCompletions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Use environment variable for database connection string (defined in .env)
            string connString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
            
            // Fallback for development if .env is missing or variable is empty
            if (string.IsNullOrEmpty(connString)) 
            {
                connString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=LearningEcosystemDB;Integrated Security=True;Pooling=True;Connect Timeout=10;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=True;Application Name=LearningEcosystemApp";
            }

            optionsBuilder.UseSqlServer(
                connString,
                sqlOptions => sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: System.TimeSpan.FromSeconds(3),
                    errorNumbersToAdd: null));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Users table
            modelBuilder.Entity<Person>()
                .ToTable("Users")
                .HasKey(p => p.UserID);

            modelBuilder.Entity<Person>()
                .Property(p => p.FullName)
                .HasColumnName("Name");

            modelBuilder.Entity<Person>()
                .Property(p => p.EmailAddress)
                .HasColumnName("Email");

            // Configure Courses table
            modelBuilder.Entity<Course>()
                .ToTable("Courses")
                .HasKey(c => c.CourseID);

            // Configure Assessments table
            modelBuilder.Entity<Assessment>()
                .ToTable("Assessments")
                .HasKey(a => a.QuizID);

            // Configure Enrollment table
            modelBuilder.Entity<Enrollment>()
                .ToTable("Enrollments")
                .HasKey(e => e.EnrollmentID);

            // Configure Lessons table
            modelBuilder.Entity<Lesson>()
                .ToTable("Lessons")
                .HasKey(l => l.LessonID);

            // Configure QuizAttempts table
            modelBuilder.Entity<QuizAttempt>()
                .ToTable("QuizAttempts")
                .HasKey(q => q.AttemptID);

            // Configure CourseReviews table
            modelBuilder.Entity<CourseReview>()
                .ToTable("CourseReviews")
                .HasKey(r => r.ReviewID);

            modelBuilder.Entity<ChatMessage>()
                .ToTable("ChatMessages")
                .HasKey(m => m.MessageID);

            modelBuilder.Entity<LessonCompletion>()
                .ToTable("LessonCompletions")
                .HasKey(lc => lc.LessonCompletionID);
        }
    }
}
