using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interfaces;
using CleanArchitecture.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Repositories;

public class TaskAttachmentRepository : Repository<TaskAttachment>, ITaskAttachmentRepository
{
    public TaskAttachmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<TaskAttachment>> GetAttachmentsByTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.TaskId == taskId)
            .ToListAsync(cancellationToken);
    }

    public async Task<long> GetTotalSizeByTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.TaskId == taskId)
            .SumAsync(a => a.FileSize, cancellationToken);
    }
}
