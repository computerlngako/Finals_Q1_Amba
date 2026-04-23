using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private static readonly List<Todo> Todos = new();

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Todos);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Todo todo)
    {
        if (todo is null || string.IsNullOrWhiteSpace(todo.Title))
        {
            return BadRequest("Title cannot be empty.");
        }

        var newTodo = new Todo
        {
            Id = Guid.NewGuid(),
            Title = todo.Title.Trim(),
            Completed = todo.Completed
        };

        Todos.Add(newTodo);
        return CreatedAtAction(nameof(Get), new { id = newTodo.Id }, newTodo);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Put(Guid id, [FromBody] Todo updatedTodo)
    {
        if (updatedTodo is null || string.IsNullOrWhiteSpace(updatedTodo.Title))
        {
            return BadRequest("Title cannot be empty.");
        }

        var existingTodo = Todos.FirstOrDefault(t => t.Id == id);
        if (existingTodo is null)
        {
            return NotFound();
        }

        existingTodo.Title = updatedTodo.Title.Trim();
        existingTodo.Completed = updatedTodo.Completed;

        return Ok(existingTodo);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var existingTodo = Todos.FirstOrDefault(t => t.Id == id);
        if (existingTodo is null)
        {
            return NotFound();
        }

        Todos.Remove(existingTodo);
        return NoContent();
    }
}
