using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.DTOs;
using MediatR;

namespace CleanArchitecture.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdQuery : IRequest<Result<ProjectDto>>
{
    public Guid Id { get; set; }

    public GetProjectByIdQuery(Guid id)
    {
        Id = id;
    }
}
