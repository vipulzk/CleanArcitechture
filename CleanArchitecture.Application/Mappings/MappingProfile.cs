using AutoMapper;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Features.Projects.Commands.CreateProject;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Project mappings
        CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.TotalTasks, opt => opt.MapFrom(src => src.Tasks.Count))
            .ForMember(dest => dest.CompletedTasks, opt => opt.MapFrom(src => src.Tasks.Count(t => t.Status == Domain.Enums.TaskStatusEnum.Completed)))
            .ForMember(dest => dest.TeamMembersCount, opt => opt.MapFrom(src => src.Members.Count));
            
        CreateMap<CreateProjectCommand, Project>();

        // Task mappings
        CreateMap<ProjectTask, ProjectTaskDto>()
            .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project.Name))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.PriorityName, opt => opt.MapFrom(src => src.Priority.ToString()))
            .ForMember(dest => dest.CommentsCount, opt => opt.MapFrom(src => src.Comments.Count))
            .ForMember(dest => dest.AttachmentsCount, opt => opt.MapFrom(src => src.Attachments.Count));

        // Other mappings
        CreateMap<TaskComment, TaskCommentDto>();
    }
}
