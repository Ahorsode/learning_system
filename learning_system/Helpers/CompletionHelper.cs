using System;
using System.Linq;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using System.Windows.Forms;

namespace LearningEcosystem.Helpers
{
    public static class CompletionHelper
    {
        public static bool CheckAndAwardCertificate(int userId, int courseId)
        {
            using (var db = new AppDbContext())
            {
                var enrollment = db.Enrollments.FirstOrDefault(e => e.UserID == userId && e.CourseID == courseId);
                if (enrollment == null) return false;

                // Already completed
                if (enrollment.CompletionStatus == "Completed") return true;

                // 1. Check if all lessons are completed
                var totalLessons = db.Lessons.Count(l => l.CourseID == courseId);
                var completedLessonsCount = db.LessonCompletions
                    .Where(lc => lc.UserID == userId && lc.CourseID == courseId)
                    .Select(lc => lc.LessonID)
                    .Distinct()
                    .Count();

                bool allLessonsDone = (totalLessons > 0 && completedLessonsCount >= totalLessons);

                // 2. Check if assessment is completed (at least one attempted quiz)
                bool assessmentDone = db.QuizAttempts.Any(qa => qa.UserID == userId && qa.CourseID == courseId);

                if (allLessonsDone && assessmentDone)
                {
                    enrollment.CompletionStatus = "Completed";
                    db.SaveChanges();
                    
                    MessageBox.Show("Congratulations! You have completed all requirements for this course.\n\nYour certificate is now available in the Achievement Hub!", 
                                    "Course Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            return false;
        }
    }
}
