namespace CleanArchitecture.Domain.Interfaces;

/// <summary>
/// Unit of Work pattern interface
/// Manages transactions and coordinates multiple repository operations
/// Ensures all changes are committed or rolled back together
/// </summary>
public interface IUnitOfWork : IDisposable
{
    // Repository properties
    IProjectRepository Projects { get; }
    IProjectTaskRepository Tasks { get; }
    ITaskCommentRepository Comments { get; }
    ITaskAttachmentRepository Attachments { get; }
    IProjectMemberRepository ProjectMembers { get; }
    
    // Transaction operations
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
