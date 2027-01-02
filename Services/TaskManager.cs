using System;
using System.Collections.Generic;
using System.Text;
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
    }
}
