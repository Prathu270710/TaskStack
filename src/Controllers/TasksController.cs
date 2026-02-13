using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskMaster.Data;
using TaskMaster.Models;
using System.Security.Claims;

namespace TaskMaster.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tasks
        public async Task<IActionResult> Index()
        {
            var tasks = await _context.Tasks.ToListAsync();
            return View(tasks);
        }

        // GET: Tasks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tasks/Create
        // POST: Tasks/Create
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("Title,Description,DueDate,Priority,Status,Category,IsCompleted")] TaskItem taskItem)
{
    // Get the logged-in user's ID
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    
    // SET UserId BEFORE validation check
    taskItem.UserId = userId ?? string.Empty;
    taskItem.CreatedDate = DateTime.Now;
    
    // Remove UserId from ModelState errors (since we're setting it manually)
    ModelState.Remove("UserId");
    
    Console.WriteLine($"DEBUG - User ID: {userId}");
    Console.WriteLine($"DEBUG - ModelState valid: {ModelState.IsValid}");
    
    if (ModelState.IsValid)
    {
        Console.WriteLine($"DEBUG - Saving task with UserId: {taskItem.UserId}");
        
        _context.Add(taskItem);
        await _context.SaveChangesAsync();
        
        Console.WriteLine("DEBUG - Task saved successfully!");
        return RedirectToAction(nameof(Index));
    }
    
    Console.WriteLine("DEBUG - Validation failed!");
    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
    {
        Console.WriteLine($"  - {error.ErrorMessage}");
    }
    
    return View(taskItem);
}

        // GET: Tasks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = await _context.Tasks.FindAsync(id);
            if (taskItem == null)
            {
                return NotFound();
            }
            return View(taskItem);
        }

        // POST: Tasks/Edit/5
        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,DueDate,Priority,Status,Category,CreatedDate,IsCompleted")] TaskItem taskItem)
{
    if (id != taskItem.Id)
    {
        return NotFound();
    }

    // Get the original task from database to preserve UserId
    var originalTask = await _context.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
    if (originalTask == null)
    {
        return NotFound();
    }

    // Preserve the UserId from the original task
    taskItem.UserId = originalTask.UserId;
    
    // Remove UserId from ModelState validation
    ModelState.Remove("UserId");

    if (ModelState.IsValid)
    {
        try
        {
            _context.Update(taskItem);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TaskItemExists(taskItem.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        return RedirectToAction(nameof(Index));
    }
    return View(taskItem);
}

        // GET: Tasks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = await _context.Tasks
                .FirstOrDefaultAsync(m => m.Id == id);
            if (taskItem == null)
            {
                return NotFound();
            }

            return View(taskItem);
        }

        // POST: Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var taskItem = await _context.Tasks.FindAsync(id);
            if (taskItem != null)
            {
                _context.Tasks.Remove(taskItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TaskItemExists(int id)
        {
            return _context.Tasks.Any(e => e.Id == id);
        }
    }
}