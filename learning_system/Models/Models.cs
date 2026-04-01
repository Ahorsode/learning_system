using System;
using System.Collections.Generic;

namespace LearningEcosystem.Models
{
    public class Person
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public virtual string GetSummary()
        {
            return $"User: {FullName} ({Role})";
        }
    }

    public class Student : Person
    {
        public string EnrolledCourses { get; set; } = string.Empty;

        public Student() => Role = "Student";

        public override string GetSummary()
        {
            return $"Student: {FullName}. Courses: {EnrolledCourses}. Progress: Tracked.";
        }
    }

    public class Instructor : Person
    {
        public string TeachingCredentials { get; set; } = string.Empty;

        public Instructor() => Role = "Instructor";

        public override string GetSummary()
        {
            return $"Instructor: {FullName}. Credentials: {TeachingCredentials}. Analytics: Active.";
        }
    }

    public class Admin : Person
    {
        public Admin() => Role = "Admin";
    }

    public class Course
    {
        public int CourseID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int InstructorID { get; set; }
        public string VideoURL { get; set; } = string.Empty;
        public string ResourcePath { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class Assessment
    {
        public int QuizID { get; set; }
        public int CourseID { get; set; }
        public string Title { get; set; } = "Assessment";
        public string QuestionData { get; set; } = string.Empty; // JSON for MCQs
        public string AssessmentType { get; set; } = "Quiz"; // "Quiz" or "DocSubmission"
        public string Prompt { get; set; } = string.Empty; // For DocSubmissions
        public string AutomaticGradingLogic { get; set; } = string.Empty;
    }

    public class Submission
    {
        public int SubmissionID { get; set; }
        public int QuizID { get; set; }
        public int UserID { get; set; }
        public string SubmittedFilePath { get; set; } = string.Empty; // Path to Word Doc
        public DateTime SubmissionDate { get; set; } = DateTime.Now;
        public string Feedback { get; set; } = string.Empty;
    }

    public class Lesson
    {
        public int LessonID { get; set; }
        public int CourseID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string VideoURL { get; set; } = string.Empty;
        public string ResourcePath { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    public class Enrollment
    {
        public int EnrollmentID { get; set; }
        public int UserID { get; set; }
        public int CourseID { get; set; }
        public string CompletionStatus { get; set; } = string.Empty;
    }

    public class QuizAttempt
    {
        public int AttemptID { get; set; }
        public int UserID { get; set; }
        public int CourseID { get; set; }
        public int Score { get; set; }
        public int Total { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }

    public class CourseReview
    {
        public int ReviewID { get; set; }
        public int CourseID { get; set; }
        public int UserID { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public DateTime PostedAt { get; set; } = DateTime.Now;
    }

    public class ChatMessage
    {
        public int MessageID { get; set; }
        public int InstructorRoomID { get; set; }  // UserID of the Instructor who owns the room
        public string SenderName { get; set; } = string.Empty;
        public string MessageText { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsJitsiLink { get; set; } = false;
    }

    public class LessonCompletion
    {
        public int LessonCompletionID { get; set; }
        public int UserID { get; set; }
        public int CourseID { get; set; }
        public int LessonID { get; set; }
        public DateTime CompletedAt { get; set; } = DateTime.Now;
    }
}
