using TaskTracker.Application.DTOs;
using TaskTracker.Application.Queries;
using TaskTracker.Domain.Enums;
using TaskTracker.Domain.Interfaces;

namespace TaskTracker.Application.Commands;

public record UpdateTaskCommand(Guid Id, string Title, string? Description, TaskItemStatus Status, DateTime? DueDate);

public class UpdateTaskCommandHandler(ITaskRepository repository)
{
    public async Task<TaskItemDto?> Handle(UpdateTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (task is null) return null;

        task.Update(command.Title, command.Description, command.Status, command.DueDate);
        await repository.UpdateAsync(task, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return GetAllTasksQueryHandler.ToDto(task);
    }
}
