using TaskTracker.Application.DTOs;
using TaskTracker.Domain.Interfaces;

namespace TaskTracker.Application.Queries;

public record GetAllTasksQuery;

public class GetAllTasksQueryHandler(ITaskRepository repository)
{
    public async Task<IEnumerable<TaskItemDto>> Handle(GetAllTasksQuery query, CancellationToken cancellationToken)
    {
        var tasks = await repository.GetAllAsync(cancellationToken);
        return tasks.Select(ToDto);
    }

    internal static TaskItemDto ToDto(Domain.Entities.TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.Status, t.DueDate, t.CreatedAt, t.UpdatedAt);
}
