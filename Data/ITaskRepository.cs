using System.Collections.Generic;
using Scenario3_Task_ProjectTracker.Models;

namespace Scenario3_Task_ProjectTracker.Data
{
    // Repository pattern: separates task management from data storage.
    public interface ITaskRepository
    {
        List<TaskItem> Load();

        void Save(List<TaskItem> tasks);
    }
}
