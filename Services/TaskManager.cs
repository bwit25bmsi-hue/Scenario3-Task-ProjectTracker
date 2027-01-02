using System;
using System.Collections.Generic;
using System.Linq;
using Scenario3_Task_ProjectTracker.Models;
using Scenario3_Task_ProjectTracker.Algorithms;
using Scenario3_Task_ProjectTracker.Data;

namespace Scenario3_Task_ProjectTracker.Services
{
    public class TaskManager
    {
        private readonly ITaskRepository repository;
        private readonly List<TaskItem> tasks;

        public TaskManager(ITaskRepository repository)
        {
            this.repository = repository;
            tasks = repository.Load();
        }

        public IReadOnlyList<TaskItem> Tasks => tasks.AsReadOnly();
        // Add a new task to the list
        public void AddTask(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            if (tasks.Any(t => t.Id == task.Id))
                throw new InvalidOperationException($"ID {task.Id} already exists.");

            tasks.Add(task);
            Save();

            Logger.Instance.Write($"Created task {task.Id}: {task.Title}");
        }

        public void UpdateStatus(int id, WorkStatus status)
        {
            TaskItem task = FindById(id)
                ?? throw new KeyNotFoundException($"No task with ID {id}.");

            task.ChangeStatus(status);
            Save();

            Logger.Instance.Write($"Task {id} status changed to {status}");
        }

        public void DeleteTask(int id)
        {
            TaskItem task = FindById(id)
                ?? throw new KeyNotFoundException($"No task with ID {id}.");

            tasks.Remove(task);
            Save();

            Logger.Instance.Write($"Deleted task {id}");
        }

        public TaskItem? FindById(int id)
        {
            // Create a sorted copy of the tasks list for binary search
            var sorted = new List<TaskItem>(tasks);

            InsertionSort.Sort(sorted, (a, b) => a.Id.CompareTo(b.Id));

            return BinarySearch.FindById(sorted, id);
        }
        // Sort tasks using a specified  (Strategy pattern)
        public List<TaskItem> SortTasks(ISortStrategy strategy)
        {
            if (strategy == null)
                throw new ArgumentNullException(nameof(strategy));

            var copy = new List<TaskItem>(tasks);
            strategy.Sort(copy);

            return copy;
        }

        public void Save()
        {
            repository.Save(tasks);
        }
    }
}
