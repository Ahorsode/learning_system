using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;
using DotNetEnv;

namespace LearningEcosystem
{
    static class Program
    {
        /// <summary>
        /// Track background DB initialization so Forms can await it before critical data access.
        /// </summary>
        public static System.Threading.Tasks.Task DatabaseInitialization { get; private set; }

        [STAThread]
        static void Main(string[] args)
        {
            // Load environment variables from .env file
            try { DotNetEnv.Env.Load(); } catch { }

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start DB Init in Background to ensure Login Form shows up instantly
            DatabaseInitialization = System.Threading.Tasks.Task.Run(async () => {
                var initTask = System.Threading.Tasks.Task.Run(() => {
                    try 
                    {
                        using (var context = new AppDbContext())
                        {
                            context.Database.EnsureCreated();
                            if (!context.Users.Any(u => u.EmailAddress == "admin@gmail.com"))
                            {
                                context.Users.Add(new Admin
                                {
                                    FullName = "System Administrator",
                                    EmailAddress = "admin@gmail.com",
                                    PasswordHash = AuthHelper.HashPassword("password")
                                });
                                context.SaveChanges();
                            }
                        }
                    }
                    catch { /* Errors should be handled during login attempt if needed */ }
                });

                // Wait at most 15 seconds for DB initialization to complete
                await System.Threading.Tasks.Task.WhenAny(initTask, System.Threading.Tasks.Task.Delay(15000));
            });

            // Parse maintenance args before showing UI if needed
            if (args.Length > 0 && (args[0] == "--clear-db" || args[0] == "--recreate-db"))
            {
                RunMaintenance(args[0]);
                return;
            }
            
            Application.Run(new LoginForm());
        }

        private static void RunMaintenance(string mode)
        {
            using (var context = new AppDbContext())
            {
                if (mode == "--clear-db")
                {
                    try {
                        using(var transaction = context.Database.BeginTransaction()) {
                            context.Database.ExecuteSqlRaw("DELETE FROM Submissions");
                            context.Database.ExecuteSqlRaw("DELETE FROM Enrollments");
                            context.Database.ExecuteSqlRaw("DELETE FROM Lessons");
                            context.Database.ExecuteSqlRaw("DELETE FROM Assessments");
                            context.Database.ExecuteSqlRaw("DELETE FROM Courses");
                            context.Database.ExecuteSqlRaw("DELETE FROM Users");
                            transaction.Commit();
                        }
                        MessageBox.Show("Database successfully cleared!", "Maintenance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    } catch (Exception ex) {
                        MessageBox.Show("Error clearing database: " + ex.Message);
                    }
                }
                else if (mode == "--recreate-db")
                {
                    try {
                        context.Database.EnsureDeleted();
                        context.Database.EnsureCreated();
                        MessageBox.Show("Database successfully RECREATED with new schema!", "Maintenance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    } catch (Exception ex) {
                        MessageBox.Show("Error recreating database: " + ex.Message);
                    }
                }
            }
        }
    }
}