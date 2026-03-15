using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Enums;

namespace CleanArchitecture.Domain.Entities;

/// <summary>
/// ProjectTask entity - represents a task within a project
/// Named ProjectTask to avoid conflict with System.Threading.Tasks.Task
/// </summary>
public class ProjectTask : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Enums.TaskStatusEnum Status { get; set; } = Enums.TaskStatusEnum.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int EstimatedHours { get; set; }
    public int ActualHours { get; set; }
    
    // Foreign keys
    public Guid ProjectId { get; set; }
    public string? AssignedToUserId { get; set; }
    
    // Navigation properties
    public virtual Project Project { get; set; } = null!;
    public virtual ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
    public virtual ICollection<TaskAttachment> Attachments { get; set; } = new List<TaskAttachment>();
}
