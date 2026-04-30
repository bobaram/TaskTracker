using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs;

public record CreateTaskRequest(
    [Required][MaxLength(200)] string Title,
    [MaxLength(1000)] string? Description,
    DateTime? DueDate
);
