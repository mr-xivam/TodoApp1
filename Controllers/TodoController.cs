using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers;

public class TodoController : Controller
{
    private readonly AppDbContext _db;
    public TodoController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var todos = await _db.Todos.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return View(todos);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string title)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            _db.Todos.Add(new TodoItem { Title = title });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Toggle(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo != null) { todo.IsCompleted = !todo.IsCompleted; await _db.SaveChangesAsync(); }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo != null) { _db.Todos.Remove(todo); await _db.SaveChangesAsync(); }
        return RedirectToAction("Index");
    }
}
