using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.DTOs.Project_DTOs;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.DTOs.TaskItems_DTOs;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Models;
using AutoMapper;

namespace ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Project
        CreateMap<Project, ProjectResponseDto>()
            .ForMember(
            dest => dest.TaskCount,
            opt => opt.MapFrom(
                src => src.Tasks.Count()
            ));

        CreateMap<CreateProjectDto, Project>()
            .ForMember(Dest => Dest.Id, opt => opt.Ignore())
            .ForMember(Dest => Dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(Dest => Dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(Dest => Dest.Tasks, opt => opt.Ignore());

        CreateMap<UpdateProjectDto, Project>()
            .ForMember(Dest => Dest.Id, opt => opt.Ignore())
            .ForMember(Dest => Dest.CreatedAt, opt => opt.Ignore())
            .ForMember(Dest => Dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(Dest => Dest.Tasks, opt => opt.Ignore());

        // TaskItem

        CreateMap<TaskItem, TaskItemResponseDto>()
            .ForMember(
                      dest => dest.Status,
                      opt => opt.MapFrom(src => src.ToString()))
            .ForMember(dest => dest.ProjectName,
            opt => opt.MapFrom(src => src.Project.Name));

        CreateMap<CreateTaskItemDto, TaskItem>()
        .ForMember(Dest => Dest.Id, opt => opt.Ignore())
        .ForMember(Dest => Dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
        .ForMember(Dest => Dest.UpdatedAt, opt => opt.Ignore())
        .ForMember(Dest => Dest.Status, opt => opt.MapFrom(src => Models.TaskStatus.ToDo))
        .ForMember(Dest => Dest.Project, opt => opt.Ignore());

        CreateMap<UpdateTaskItemDto, TaskItem>()
        .ForMember(Dest => Dest.Id, opt => opt.Ignore())
        .ForMember(Dest => Dest.Status, opt => opt.MapFrom(src => src.Status))
        .ForMember(Dest => Dest.CreatedAt, opt => opt.Ignore())
        .ForMember(Dest => Dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
        .ForMember(Dest => Dest.ProjectId, opt => opt.Ignore())
        .ForMember(Dest => Dest.Project, opt => opt.Ignore());
        

    }
}
