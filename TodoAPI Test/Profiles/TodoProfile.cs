using AutoMapper;
using TodoAPI_Test.DTOs;
using TodoAPI_Test.Entities; // 1. Updated from .Model to .Entities

namespace TodoAPI_Test.Profiles
{
    public class TodoProfile : Profile
    {
        public TodoProfile()
        {
            // 2. Updated the mapping to use the new namespace location
            // From Database (Entities) to User (DTO)
            CreateMap<TodoAPI_Test.Entities.TodoAPI_Test, TodoDTO>()
                .MaxDepth(2)
                .PreserveReferences(); // Good for circular subtask references

            // From User (DTO) to Database (Entities)
            CreateMap<TodoDTO, TodoAPI_Test.Entities.TodoAPI_Test>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsCompleted, opt => opt.Ignore());
        }
    }
}