using System;

namespace Scenario3_Task_ProjectTracker.Models
{
    public class FeatureTask : TaskItem
    {
        public FeatureTask(int id, string title, DateTime dueDate, Priority priority,
                           string assignee, WorkStatus status = WorkStatus.ToDo)
            : base(id, title, dueDate, priority, assignee, status)
        {
        }

        public override string GetSummary()
        {
            return "[Feature] " + base.GetSummary();
        }
    }
}
