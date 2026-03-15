using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interfaces;
using CleanArchitecture.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Repositories;

public class ProjectMemberRepository : Repository<ProjectMember>, IProjectMemberRepository
{
    public ProjectMemberRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ProjectMember>> GetMembersByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(m => m.ProjectId == projectId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ProjectMember>> GetProjectsByUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(m => m.Project)
            .Where(m => m.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsUserMemberOfProjectAsync(Guid projectId, string userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(m => m.ProjectId == projectId && m.UserId == userId, cancellationToken);
    }
}
