using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Domain.Interfaces;

public interface ITaskCommentRepository : IRepository<TaskComment>
{
    Task<IEnumerable<TaskComment>> GetCommentsByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskComment>> GetCommentsByUserAsync(string userId, CancellationToken cancellationToken = default);
}
