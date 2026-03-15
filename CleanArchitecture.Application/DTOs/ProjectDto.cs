using CleanArchitecture.Domain.Enums;

namespace CleanArchitecture.Application.DTOs;

/// <summary>
/// Data Transfer Object for Project
/// Used to transfer project data between layers
/// </summary>
public class ProjectDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Statistics
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int TeamMembersCount { get; set; }
}
