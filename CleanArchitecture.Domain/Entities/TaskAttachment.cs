using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Entities;

/// <summary>
/// TaskAttachment entity - represents file attachments on tasks
/// </summary>
public class TaskAttachment : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string UploadedByUserId { get; set; } = string.Empty;
    
    // Foreign key
    public Guid TaskId { get; set; }
    
    // Navigation property
    public virtual ProjectTask Task { get; set; } = null!;
}
