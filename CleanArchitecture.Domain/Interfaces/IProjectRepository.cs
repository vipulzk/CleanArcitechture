using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Domain.Interfaces;

/// <summary>
/// Project-specific repository interface
/// Extends generic repository with project-specific operations
/// </summary>
public interface IProjectRepository : IRepository<Project>
{
    Task<IEnumerable<Project>> GetActiveProjectsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Project>> GetProjectsByOwnerAsync(string ownerId, CancellationToken cancellationToken = default);
    Task<Project?> GetProjectWithTasksAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<Project?> GetProjectWithMembersAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<Project?> GetProjectWithAllDetailsAsync(Guid projectId, CancellationToken cancellationToken = default);
}
