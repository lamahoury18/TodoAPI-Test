using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TodoAPI_Test.Data;
using TodoAPI_Test.DTOs;
using TodoAPI_Test.Entities;

namespace TodoAPI_Test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TodoAPI_TestsController : ControllerBase
    {
        private readonly UserDbContext _context; // Private field correctly named
        private readonly IMapper _mapper;

        public TodoAPI_TestsController(UserDbContext context, IMapper mapper)
        {
            _context = context; // Dependency injection assignment
            _mapper = mapper;
        }

        private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoDTO>>> GetTodoAPI_Tests([FromQuery] string? search, [FromQuery] int? priority)
        {
            var query = _context.TodoAPI_Tests // Updated to _context
                .Include(t => t.Subtasks)
                .Where(t => t.ParentId == null && t.UserId == CurrentUserId);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(t => t.Title.Contains(search));

            if (priority.HasValue)
                query = query.Where(t => t.Priority == priority.Value);

            var tasksFromDb = await query.OrderByDescending(t => t.Priority).ToListAsync();
            return Ok(_mapper.Map<IEnumerable<TodoDTO>>(tasksFromDb));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoDTO>> GetTodoById(int id)
        {
            var todo = await _context.TodoAPI_Tests // Updated to _context
                .Include(t => t.Subtasks)
                .Include(t => t.Dependencies)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);

            if (todo == null) return NotFound();
            return Ok(_mapper.Map<TodoDTO>(todo));
        }

        [HttpPost]
        public async Task<ActionResult<TodoDTO>> AddTodo([FromBody] TodoDTO todoDto)
        {
            var taskModel = _mapper.Map<TodoAPI_Test.Entities.TodoAPI_Test>(todoDto);
            taskModel.UserId = CurrentUserId;

            _context.TodoAPI_Tests.Add(taskModel); // Updated to _context
            await _context.SaveChangesAsync();      // Updated to _context

            var readDto = _mapper.Map<TodoDTO>(taskModel);
            return CreatedAtAction(nameof(GetTodoById), new { id = readDto.Id }, readDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id, [FromBody] TodoDTO updatedTodoDto)
        {
            var todo = await _context.TodoAPI_Tests.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (todo == null) return NotFound();

            // Fix: Map the updates BUT then force the UserId to stay as the current user
            _mapper.Map(updatedTodoDto, todo);
            todo.UserId = CurrentUserId; // This prevents the Foreign Key crash!

            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var todo = await _context.TodoAPI_Tests.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId); // Updated to _context
            if (todo == null) return NotFound();

            _context.TodoAPI_Tests.Remove(todo); // Updated to _context
            await _context.SaveChangesAsync();    // Updated to _context
            return NoContent();
        }

        [HttpPost("{taskId}/subtasks")]
        public async Task<ActionResult<TodoDTO>> CreateSubtask(int taskId, [FromBody] TodoDTO subtaskDto)
        {
            var parentExists = await _context.TodoAPI_Tests.AnyAsync(t => t.Id == taskId && t.UserId == CurrentUserId); // Updated to _context
            if (!parentExists) return NotFound("Parent task not found.");

            var subtask = _mapper.Map<TodoAPI_Test.Entities.TodoAPI_Test>(subtaskDto);
            subtask.ParentId = taskId;
            subtask.UserId = CurrentUserId;

            _context.TodoAPI_Tests.Add(subtask); // Updated to _context
            await _context.SaveChangesAsync();    // Updated to _context

            return CreatedAtAction(nameof(GetTodoById), new { id = subtask.Id }, _mapper.Map<TodoDTO>(subtask));
        }

        [HttpPut("{taskId}/mark-as-done")]
        public async Task<IActionResult> MarkAsDone(int taskId)
        {
            var todo = await _context.TodoAPI_Tests // Updated to _context
                .Include(t => t.Dependencies)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == CurrentUserId);

            if (todo == null) return NotFound();

            if (todo.Dependencies.Any(d => !d.IsCompleted))
                return BadRequest("Cannot complete task: Blockers are incomplete.");

            todo.IsCompleted = true;
            await _context.SaveChangesAsync(); // Updated to _context
            return NoContent();
        }
    }
}