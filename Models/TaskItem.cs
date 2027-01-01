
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

            if (id <= 0)
                throw new ArgumentException("ID must be a positive number.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be blank.");

            if (string.IsNullOrWhiteSpace(assignee))
                throw new ArgumentException("Assignee cannot be blank.");

            if (!Enum.IsDefined(priority))
                throw new ArgumentException("Invalid priority.");

            Id = id;
            Title = title.Trim();
            DueDate = dueDate.Date;
            Priority = priority;
            Assignee = assignee.Trim();
            ChangeStatus(status);

        public void ChangeStatus(WorkStatus status)
        {
            if (!Enum.IsDefined(status)) throw new ArgumentException("Invalid status.");
            Status = status;
        }
    }
    }
}
