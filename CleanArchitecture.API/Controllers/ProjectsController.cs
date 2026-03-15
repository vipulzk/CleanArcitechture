using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Features.Projects.Commands.CreateProject;
using CleanArchitecture.Application.Features.Projects.Queries.GetProjectById;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.API.Controllers;

public class ProjectsController : ApiControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(Result<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<ProjectDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<ProjectDto>>> Create(CreateProjectCommand command)
    {
        return HandleResult(await Mediator.Send(command));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Result<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<ProjectDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<ProjectDto>>> GetById(Guid id)
    {
        return HandleResult(await Mediator.Send(new GetProjectByIdQuery(id)));
    }
}
