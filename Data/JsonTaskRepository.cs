using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Scenario3_Task_ProjectTracker.Models;
using Scenario3_Task_ProjectTracker.Services;

namespace Scenario3_Task_ProjectTracker.Data
{
    // Repository pattern: separates task management from data storage.
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string filePath;

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true
        };

        // Constructor method to initialize the repository with a file path
        public JsonTaskRepository(string filePath)
        {
            this.filePath = filePath;
        }

        // Load tasks from JSON file
        public List<TaskItem> Load()
        {
            if (!File.Exists(filePath))
                return new List<TaskItem>();

            try
            {
                var tasks = JsonSerializer.Deserialize<List<TaskItem>>(
                    File.ReadAllText(filePath), Options);

                if (tasks == null ||
                    tasks.Any(t => t == null) ||
                    tasks.Select(t => t.Id).Distinct().Count() != tasks.Count)
                {
                    throw new JsonException("Invalid or duplicate task entries.");
                }

                return tasks;
            }
            catch (Exception ex) when (
                ex is JsonException or ArgumentException or NotSupportedException)
            {
                string backup = $"{filePath}.{DateTime.Now:yyyyMMddHHmmss}.bad";

                File.Copy(filePath, backup, true);

                Logger.Instance.Write(
                    $"ERROR: Damaged JSON file. Backup created: {backup}. {ex.Message}");

                Console.WriteLine("Warning: JSON file is damaged. Backup created.");

                return new List<TaskItem>();
            }
        }

        // Save tasks into JSON file
        public void Save(List<TaskItem> tasks)
        {
            File.WriteAllText(
                filePath,
                JsonSerializer.Serialize(tasks, Options));
        }
    }
}