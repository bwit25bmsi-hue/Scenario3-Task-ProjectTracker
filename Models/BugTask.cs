using System;

namespace Scenario3_Task_ProjectTracker.Models
{
    public class BugTask : TaskItem
    {
        public BugTask(int id, string title, DateTime dueDate, Priority priority,
                       string assignee, WorkStatus status = WorkStatus.ToDo)
            : base(id, title, dueDate, priority, assignee, status)
        {
        }

        public override string GetSummary()
        {
            return "[Bug]     " + base.GetSummary();
        }
    }
}
