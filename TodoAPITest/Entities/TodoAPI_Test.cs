namespace TodoAPITest.Entities
{
    public class TodoAPITest
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public int Priority { get; set; }
        public DateTime DueDate { get; set; }

        // REQUIRED: Links the task to the logged-in user
        public Guid UserId { get; set; }

        // SELF-REFERENCING (Subtasks)
        public int? ParentId { get; set; }
        public TodoAPITest? Parent { get; set; }
        public List<TodoAPITest> Subtasks { get; set; } = new();

        // DEPENDENCIES (Blockers)
        public List<TodoAPITest> Dependencies { get; set; } = new();
    }
}