using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Entities;

/// <summary>
/// TaskComment entity - represents comments on tasks
/// </summary>
public class TaskComment : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    
    // Foreign key
    public Guid TaskId { get; set; }
    
    // Navigation property
    public virtual ProjectTask Task { get; set; } = null!;
}
