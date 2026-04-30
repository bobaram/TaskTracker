using System.ComponentModel.DataAnnotations;
using TaskTracker.Domain.Enums;

namespace TaskTracker.Application.DTOs;

public record UpdateTaskRequest(
    [Required][MaxLength(200)] string Title,
    [MaxLength(1000)] string? Description,
    [Required] TaskItemStatus Status,
    DateTime? DueDate
);
