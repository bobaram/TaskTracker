using TaskTracker.Domain.Interfaces;

namespace TaskTracker.Application.Commands;

public record DeleteTaskCommand(Guid Id);

public class DeleteTaskCommandHandler(ITaskRepository repository)
{
    public async Task<bool> Handle(DeleteTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (task is null) return false;

        await repository.DeleteAsync(command.Id, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
