using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FarminMIS.Data;
using FarminMIS.Models;

namespace FarminMIS.Controllers
{
    public class LivestocksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LivestocksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Livestocks
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Livestock.Include(l => l.Farm);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Livestocks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var livestock = await _context.Livestock
                .Include(l => l.Farm)
                .FirstOrDefaultAsync(m => m.LivestockId == id);
            if (livestock == null)
            {
                return NotFound();
            }

            return View(livestock);
        }

        // GET: Livestocks/Create
        public IActionResult Create()
        {
            ViewData["FarmId"] = new SelectList(_context.Farm, "FarmId", "FarmId");
            return View();
        }

        // POST: Livestocks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LivestockId,Type,Breed,Quantity,HealthStatus,LastVetCheck,FarmId")] Livestock livestock)
        {
            if (ModelState.IsValid)
            {
                _context.Add(livestock);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FarmId"] = new SelectList(_context.Farm, "FarmId", "FarmId", livestock.FarmId);
            return View(livestock);
        }

        // GET: Livestocks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var livestock = await _context.Livestock.FindAsync(id);
            if (livestock == null)
            {
                return NotFound();
            }
            ViewData["FarmId"] = new SelectList(_context.Farm, "FarmId", "FarmId", livestock.FarmId);
            return View(livestock);
        }

        // POST: Livestocks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LivestockId,Type,Breed,Quantity,HealthStatus,LastVetCheck,FarmId")] Livestock livestock)
        {
            if (id != livestock.LivestockId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(livestock);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LivestockExists(livestock.LivestockId))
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
            ViewData["FarmId"] = new SelectList(_context.Farm, "FarmId", "FarmId", livestock.FarmId);
            return View(livestock);
        }

        // GET: Livestocks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var livestock = await _context.Livestock
                .Include(l => l.Farm)
                .FirstOrDefaultAsync(m => m.LivestockId == id);
            if (livestock == null)
            {
                return NotFound();
            }

            return View(livestock);
        }

        // POST: Livestocks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var livestock = await _context.Livestock.FindAsync(id);
            if (livestock != null)
            {
                _context.Livestock.Remove(livestock);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LivestockExists(int id)
        {
            return _context.Livestock.Any(e => e.LivestockId == id);
        }
    }
}
