using System.ComponentModel.DataAnnotations;
using TaskTracker.Domain.Enums;

namespace TaskTracker.Domain.Entities;

public class TaskItem : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Title { get; private set; } = default!;

    [MaxLength(1000)]
    public string? Description { get; private set; }

    public TaskItemStatus Status { get; private set; } = TaskItemStatus.Todo;

    public DateTime? DueDate { get; private set; }

    private TaskItem() { }

    public static TaskItem Create(string title, string? description, DateTime? dueDate)
    {
        return new TaskItem
        {
            Title = title,
            Description = description,
            DueDate = dueDate
        };
    }

    public void Update(string title, string? description, TaskItemStatus status, DateTime? dueDate)
    {
        Title = title;
        Description = description;
        Status = status;
        DueDate = dueDate;
        SetUpdated();
    }
}
