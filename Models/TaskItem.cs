
namespace Scenario3_Task_ProjectTracker.Models
{
    public abstract class TaskItem
    {
        public int Id { get; }
        public string Title { get; }
        public DateTime DueDate { get; }
        public Priority Priority { get; }
        public string Assignee { get; }
        public WorkStatus Status { get; private set; }
    }
}
