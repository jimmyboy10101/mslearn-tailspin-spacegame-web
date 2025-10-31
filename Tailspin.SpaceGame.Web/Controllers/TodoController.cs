using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TailSpin.SpaceGame.Web.Models;

namespace TailSpin.SpaceGame.Web.Controllers
{
    public class TodoController : Controller
    {
        private readonly IDocumentDBRepository<TodoItem> _todoRepository;

        public TodoController(IDocumentDBRepository<TodoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }

        // GET: /Todo
        public async Task<IActionResult> Index(string filter = "all")
        {
            try
            {
                // Define query predicate based on filter
                Func<TodoItem, bool> queryPredicate = filter switch
                {
                    "active" => todo => !todo.IsCompleted,
                    "completed" => todo => todo.IsCompleted,
                    _ => todo => true // "all"
                };

                // Fetch all todos that match the filter
                var todos = await _todoRepository.GetItemsAsync(
                    queryPredicate,
                    todo => (int)todo.CreatedAt.Ticks, // Sort by creation date descending
                    page: 0,
                    pageSize: 1000 // Show all items for now
                );

                ViewBag.Filter = filter;
                return View(todos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<TodoItem>());
            }
        }

        // GET: /Todo/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Todo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TodoItem todo)
        {
            if (ModelState.IsValid)
            {
                todo.CreatedAt = DateTime.UtcNow;
                todo.IsCompleted = false;
                await _todoRepository.CreateItemAsync(todo);
                return RedirectToAction(nameof(Index));
            }
            return View(todo);
        }

        // GET: /Todo/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var todo = await _todoRepository.GetItemAsync(id);
                return View(todo);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Todo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, TodoItem todo)
        {
            if (id != todo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _todoRepository.UpdateItemAsync(id, todo);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    return NotFound();
                }
            }
            return View(todo);
        }

        // POST: /Todo/ToggleComplete/5
        [HttpPost]
        public async Task<IActionResult> ToggleComplete(string id)
        {
            try
            {
                var todo = await _todoRepository.GetItemAsync(id);
                todo.IsCompleted = !todo.IsCompleted;
                todo.CompletedAt = todo.IsCompleted ? DateTime.UtcNow : (DateTime?)null;
                await _todoRepository.UpdateItemAsync(id, todo);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Todo/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _todoRepository.DeleteItemAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
