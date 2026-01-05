using System.ComponentModel.DataAnnotations;

namespace TodoAPI_Test.DTOs
{
    public class TodoDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Priority { get; set; }

        public DateTime DueDate { get; set; }

        public int? ParentId { get; set; }

        public List<TodoDTO> Subtasks { get; set; } = new List<TodoDTO>();

        // This links the DTO to the specific User
        public Guid UserId { get; set; }
    }
}