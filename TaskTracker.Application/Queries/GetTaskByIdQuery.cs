using TaskTracker.Application.DTOs;
using TaskTracker.Domain.Interfaces;

namespace TaskTracker.Application.Queries;

public record GetTaskByIdQuery(Guid Id);

public class GetTaskByIdQueryHandler(ITaskRepository repository)
{
    public async Task<TaskItemDto?> Handle(GetTaskByIdQuery query, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(query.Id, cancellationToken);
        return task is null ? null : GetAllTasksQueryHandler.ToDto(task);
    }
}
