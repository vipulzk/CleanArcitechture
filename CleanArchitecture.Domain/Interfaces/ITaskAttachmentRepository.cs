using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Domain.Interfaces;

public interface ITaskAttachmentRepository : IRepository<TaskAttachment>
{
    Task<IEnumerable<TaskAttachment>> GetAttachmentsByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<long> GetTotalSizeByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
}
