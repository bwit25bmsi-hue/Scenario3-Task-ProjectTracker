
namespace Scenario3_Task_ProjectTracker.Models
{
    public abstract class TaskItem
    {
        public int Id { get; }
        public string Title { get; }
        public DateTime DueDate { get; }
        public Priority Priority { get; }
        public string Assignee { get; }
        public WorkStatus Status { get; private set; } //encapsulate the setter
                                                       //to prevent external modification

        protected TaskItem(int id, string title, DateTime dueDate,
                   Priority priority, string assignee, WorkStatus status)
        {
            Id = id;
            Title = title;
            DueDate = dueDate.Date;
            Priority = priority;
            Assignee = assignee;
            Status = status;
        }
    }
}
