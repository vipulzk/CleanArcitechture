using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Entities;

/// <summary>
/// ProjectMember entity - represents team members in a project
/// </summary>
public class ProjectMember : BaseEntity
{
    public Guid ProjectId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // e.g., "Developer", "Manager", "Tester"
    public DateTime JoinedAt { get; set; }
    
    // Navigation property
    public virtual Project Project { get; set; } = null!;
}
