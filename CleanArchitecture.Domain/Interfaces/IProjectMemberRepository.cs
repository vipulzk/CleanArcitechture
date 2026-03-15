using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Domain.Interfaces;

public interface IProjectMemberRepository : IRepository<ProjectMember>
{
    Task<IEnumerable<ProjectMember>> GetMembersByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectMember>> GetProjectsByUserAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> IsUserMemberOfProjectAsync(Guid projectId, string userId, CancellationToken cancellationToken = default);
}
