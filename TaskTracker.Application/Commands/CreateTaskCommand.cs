using TaskTracker.Application.DTOs;
using TaskTracker.Application.Queries;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Interfaces;

namespace TaskTracker.Application.Commands;

public record CreateTaskCommand(string Title, string? Description, DateTime? DueDate);

public class CreateTaskCommandHandler(ITaskRepository repository)
{
    public async Task<TaskItemDto> Handle(CreateTaskCommand command, CancellationToken cancellationToken)
    {
        var task = TaskItem.Create(command.Title, command.Description, command.DueDate);
        await repository.AddAsync(task, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return GetAllTasksQueryHandler.ToDto(task);
    }
}
