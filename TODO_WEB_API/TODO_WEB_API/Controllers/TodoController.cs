using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TODO_WEB_API.Data;
using TODO_WEB_API.Models;

namespace TODO_WEB_API.Controllers
{

    [ApiController]

    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TodoController(AppDbContext context)
        {
            _context = context;
        }

        //[HttpGet]
        //public IActionResult Index()
        //{
        //    var users = new List<string> { "sachin", "Jack", "John" };
        //    return Ok(users);
        //}

        [HttpGet]
        public async Task<IActionResult> TodoDetails()
        {
            try
            {
                var todos = await _context.Todo.ToListAsync();

                if (todos == null || todos.Count == 0)
                {
                    return NotFound("No todo items found.");
                }

                return Ok(todos);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while retrieving todo items: {ex.Message}");
            }
        }



        [HttpPost]
        
        public async Task<IActionResult> CreateTodo([FromBody] TodoModels todo)
        {
            try
            {
                var newTodo = new Models.TodoModels
                {
                    Title = todo.Title,
                    Description = todo.Description,
                    IsCompleted = todo.IsCompleted
                };
                await _context.Todo.AddAsync(newTodo);
                await _context.SaveChangesAsync();
                return Ok("Todo Created");
            }
            catch (Exception ex)
            {
                var innerException = ex.InnerException?.Message ?? "No inner exception";
                return StatusCode(500, $"An error occurred while creating a todo item: {ex.Message}. Inner error: {innerException}");
            }
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePost(int id, [FromBody] Models.TodoModels updateTodo)
        {
            try
            {
                if (updateTodo == null)
                {
                    return BadRequest("Todo item data is required.");
                }

                var existing = await _context.Todo.FirstOrDefaultAsync(t => t.Id == id);

                if (existing == null)
                {
                    return NotFound($"Todo item with id {id} not found.");
                }

                existing.Title = updateTodo.Title ?? existing.Title;
                existing.Description = updateTodo.Description ?? existing.Description;
                existing.IsCompleted = updateTodo.IsCompleted;

                _context.Todo.Update(existing);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Todo updated successfully", todo = existing });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while updating the todo item: {ex.Message}");
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            try
            {
                var existing = await _context.Todo.FirstOrDefaultAsync(t => t.Id == id);

                if (existing == null)
                {
                    return NotFound($"Todo item with id {id} not found.");
                }

                _context.Todo.Remove(existing);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Todo deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while deleting the todo item: {ex.Message}");
            }
        }
    }
}
