using AutoMapper;
using TodoAPITest.DTOs;
using TodoAPITest.Entities; // 1. Updated from .Model to .Entities

namespace TodoAPITest.Profiles
{
    public class TodoProfile : Profile
    {
        public TodoProfile()
        {
            // 2. Updated the mapping to use the new namespace location
            // From Database (Entities) to User (DTO)
            CreateMap<TodoAPITest.Entities.TodoAPITest, TodoDTO>()
                .MaxDepth(2)
                .PreserveReferences(); // Good for circular subtask references

            // From User (DTO) to Database (Entities)
            CreateMap<TodoDTO, TodoAPITest.Entities.TodoAPITest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsCompleted, opt => opt.Ignore());
        }
    }
}