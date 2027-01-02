using System;
using System.Collections.Generic;
using System.Text;

namespace Scenario3_Task_ProjectTracker.Services
{// Singleton pattern: one Logger class writes to a log file for the entire application
    public class Logger
    {
        public static Logger Instance { get; } = new Logger();
        private readonly string filePath = "log.txt";
        private Logger() { }

        public void Write(string message)
        {
            try
            {
                File.AppendAllText(
                    filePath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}"
                );
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Could not write log: {ex.Message}");
            }
        }
    }
}
