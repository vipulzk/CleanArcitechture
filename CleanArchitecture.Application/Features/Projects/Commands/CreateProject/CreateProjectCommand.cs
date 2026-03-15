using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.DTOs;
using MediatR;

namespace CleanArchitecture.Application.Features.Projects.Commands.CreateProject;

/// <summary>
/// Command to create a new project
/// Implements IRequest from MediatR for CQRS pattern
/// </summary>
public class CreateProjectCommand : IRequest<Result<ProjectDto>>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string OwnerId { get; set; } = string.Empty;
}
