using AutoMapper;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, Result<ProjectDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProjectByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ProjectDto>> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Projects.GetProjectWithAllDetailsAsync(request.Id, cancellationToken);

        if (project == null)
        {
            return Result<ProjectDto>.Failure($"Project with ID {request.Id} not found.");
        }

        var projectDto = _mapper.Map<ProjectDto>(project);
        
        // Manually map some computed properties if AutoMapper config is complex or for demonstration
        projectDto.TotalTasks = project.Tasks.Count;
        projectDto.CompletedTasks = project.Tasks.Count(t => t.Status == Domain.Enums.TaskStatusEnum.Completed);
        projectDto.TeamMembersCount = project.Members.Count;

        return Result<ProjectDto>.Success(projectDto);
    }
}
