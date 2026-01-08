using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TodoAPITest.Data;
using TodoAPITest.DTOs;
using TodoAPITest.Entities;
using TodoAPITest.Model;
 

namespace TodoAPITest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TodoAPITestsController : ControllerBase
    {
        private readonly UserDbContext _context;
        private readonly IMapper _mapper;

        public TodoAPITestsController(UserDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<ActionResult<object>> GetTodoAPITests(
            [FromQuery] string? search,
            [FromQuery] int? priority,
            [FromQuery] TodoQueryParameters queryParameters) // New: Injected Paging Params
        {
            // 1. Build the base query (Only top-level tasks for current user)
            var query = _context.TodoAPITests
                .Include(t => t.Subtasks)
                .Where(t => t.ParentId == null && t.UserId == CurrentUserId)
                .AsQueryable();

            // 2. Apply your existing Filters
            if (!string.IsNullOrEmpty(search))
                query = query.Where(t => t.Title.Contains(search));

            if (priority.HasValue)
                query = query.Where(t => t.Priority == priority.Value);

            // 3. Get total count BEFORE paging (required for metadata)
            var totalItems = await query.CountAsync();

            // 4. Apply Paging (Skip and Take)
            var tasksFromDb = await query
                .OrderByDescending(t => t.Priority)
                .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
                .Take(queryParameters.PageSize)
                .ToListAsync();

            // 5. Map results to DTOs
            var mappedData = _mapper.Map<IEnumerable<TodoDTO>>(tasksFromDb);

            // 6. Return the "Professional" wrapped response
            return Ok(new
            {
                TotalCount = totalItems,
                PageSize = queryParameters.PageSize,
                CurrentPage = queryParameters.PageNumber,
                TotalPages = (int)Math.Ceiling(totalItems / (double)queryParameters.PageSize),
                HasNextPage = queryParameters.PageNumber < (int)Math.Ceiling(totalItems / (double)queryParameters.PageSize),
                HasPreviousPage = queryParameters.PageNumber > 1,
                Data = mappedData
            });
        }

        // --- REST OF YOUR ORIGINAL METHODS REMAIN THE SAME ---

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoDTO>> GetTodoById(int id)
        {
            var todo = await _context.TodoAPITests
                .Include(t => t.Subtasks)
                .Include(t => t.Dependencies)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);

            if (todo == null) return NotFound();
            return Ok(_mapper.Map<TodoDTO>(todo));
        }

        [HttpPost]
        public async Task<ActionResult<TodoDTO>> AddTodo([FromBody] TodoDTO todoDto)
        {
            var taskModel = _mapper.Map<TodoAPITest.Entities.TodoAPITest>(todoDto);
            taskModel.UserId = CurrentUserId;

            _context.TodoAPITests.Add(taskModel);
            await _context.SaveChangesAsync();

            var readDto = _mapper.Map<TodoDTO>(taskModel);
            return CreatedAtAction(nameof(GetTodoById), new { id = readDto.Id }, readDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id, [FromBody] TodoDTO updatedTodoDto)
        {
            var todo = await _context.TodoAPITests.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (todo == null) return NotFound();

            _mapper.Map(updatedTodoDto, todo);
            todo.UserId = CurrentUserId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var todo = await _context.TodoAPITests.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
            if (todo == null) return NotFound();

            _context.TodoAPITests.Remove(todo);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{taskId}/subtasks")]
        public async Task<ActionResult<TodoDTO>> CreateSubtask(int taskId, [FromBody] TodoDTO subtaskDto)
        {
            var parentExists = await _context.TodoAPITests.AnyAsync(t => t.Id == taskId && t.UserId == CurrentUserId);
            if (!parentExists) return NotFound("Parent task not found.");

            var subtask = _mapper.Map<TodoAPITest.Entities.TodoAPITest>(subtaskDto);
            subtask.ParentId = taskId;
            subtask.UserId = CurrentUserId;

            _context.TodoAPITests.Add(subtask);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodoById), new { id = subtask.Id }, _mapper.Map<TodoDTO>(subtask));
        }

        [HttpPut("{taskId}/mark-as-done")]
        public async Task<IActionResult> MarkAsDone(int taskId)
        {
            var todo = await _context.TodoAPITests
                .Include(t => t.Dependencies)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == CurrentUserId);

            if (todo == null) return NotFound();

            if (todo.Dependencies.Any(d => !d.IsCompleted))
                return BadRequest("Cannot complete task: Blockers are incomplete.");

            todo.IsCompleted = true;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}