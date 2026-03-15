using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Enums;

namespace CleanArchitecture.Domain.Interfaces;

/// <summary>
/// Task-specific repository interface
/// </summary>
public interface IProjectTaskRepository : IRepository<ProjectTask>
{
    Task<IEnumerable<ProjectTask>> GetTasksByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectTask>> GetTasksByStatusAsync(TaskStatusEnum status, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectTask>> GetTasksByAssigneeAsync(string userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync(CancellationToken cancellationToken = default);
    Task<ProjectTask?> GetTaskWithCommentsAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<ProjectTask?> GetTaskWithAttachmentsAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectTask>> GetTasksByPriorityAsync(TaskPriority priority, CancellationToken cancellationToken = default);
}
