using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoMvc.Data;
using TodoMvc.Models;

namespace TodoMvc.Controllers
{
    public class TodoController : Controller
    {
        private readonly AppDbContext _context;

        public TodoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Todo
        public async Task<IActionResult> Index()
        {
            var items = await _context.TodoItems.OrderByDescending(t => t.Id).ToListAsync();
            return View(items);
        }

        // POST: /Todo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title")] TodoItem model)
        {
            if (!ModelState.IsValid)
            {
                // If invalid, re-fetch list and show form with errors
                var items = await _context.TodoItems.OrderByDescending(t => t.Id).ToListAsync();
                return View("Index", items);
            }

            var item = new TodoItem { Title = model.Title, IsCompleted = false };
            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Todo/Complete/5
        public async Task<IActionResult> Complete(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return NotFound();

            item.IsCompleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Todo/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return NotFound();

            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
