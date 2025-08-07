using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCgrocerylist.Data;
using MVCgrocerylist.Models;

namespace MVCgrocerylist.Controllers
{
    public class groceriesController : Controller
    {
        private readonly MVCgrocerylistContext _context;

        public groceriesController(MVCgrocerylistContext context)
        {
            _context = context;
        }

        // GET: groceries

        public IActionResult Create()
        {
            ViewData["Status"] = new SelectList(Enum.GetValues(typeof(GroceryStatus)));
            return View();
        }

        public async Task<IActionResult> Index(string searchString)
         {
            if (_context.grocery == null)
            {
                return Problem("Entity set 'MvcgroceryContext.grocery'  is null.");
            }
            var groceries = from g in _context.grocery 
                            select g;

            if (!String.IsNullOrEmpty(searchString))
            {
                groceries = groceries.Where(g => g.Name!.ToUpper().Contains(searchString.ToUpper()));
            }

            // Use full context for totals (not filtered list)
            ViewBag.TotalCount = await _context.grocery.CountAsync();
            ViewBag.PendingCount = await _context.grocery.CountAsync(g => g.Status == GroceryStatus.Pending);

            ViewBag.TotalItemPrice = await _context.grocery
                .Where(g => g.Price.HasValue)
                .SumAsync(g => g.Price.Value);

            ViewBag.PurchasedCount = await groceries.CountAsync(g => g.Status == GroceryStatus.Purchased);


            return View(await groceries.ToListAsync());
        }

        // GET: groceries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grocery = await _context.grocery
                .FirstOrDefaultAsync(g => g.Id == id);
            if (grocery == null)
            {
                return NotFound();
            }

            return View(grocery);
        }


        // POST: groceries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,buyingDate,Note,Price,Status")] grocery grocery)
        {
            if (ModelState.IsValid)
            {
                _context.Add(grocery);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(grocery);
        }

        // GET: groceries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grocery = await _context.grocery.FindAsync(id);
            if (grocery == null)
            {
                return NotFound();
            }
            ViewData["Status"] = new SelectList(Enum.GetValues(typeof(GroceryStatus)), grocery.Status);
            return View(grocery);
        }

        // POST: groceries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,buyingDate,Note,Price,Status")] grocery grocery)
        {
            if (id != grocery.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(grocery);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!groceryExists(grocery.Id))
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
            return View(grocery);
        }

        // GET: groceries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grocery = await _context.grocery
                .FirstOrDefaultAsync(m => m.Id == id);
            if (grocery == null)
            {
                return NotFound();
            }

            return View(grocery);
        }

        // POST: groceries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grocery = await _context.grocery.FindAsync(id);
            if (grocery != null)
            {
                _context.grocery.Remove(grocery);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool groceryExists(int id)
        {
            return _context.grocery.Any(e => e.Id == id);
        }
    }
}
