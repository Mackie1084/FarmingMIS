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
    public class CropCyclesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CropCyclesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CropCycles
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.CropCycle.Include(c => c.Crop).Include(c => c.FarmField);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: CropCycles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cropCycle = await _context.CropCycle
                .Include(c => c.Crop)
                .Include(c => c.FarmField)
                .FirstOrDefaultAsync(m => m.CycleId == id);
            if (cropCycle == null)
            {
                return NotFound();
            }

            return View(cropCycle);
        }

        // GET: CropCycles/Create
        public IActionResult Create()
        {
            ViewData["CropId"] = new SelectList(_context.Crop, "CropId", "CropId");
            ViewData["FarmFieldId"] = new SelectList(_context.Set<FarmField>(), "FarmFieldId", "FarmFieldId");
            return View();
        }

        // POST: CropCycles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CycleId,PlantingDate,ExpectedHarvestDate,ActualHarvestDate,YieldKg,Remarks,FarmFieldId,CropId")] CropCycle cropCycle)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cropCycle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CropId"] = new SelectList(_context.Crop, "CropId", "CropId", cropCycle.CropId);
            ViewData["FarmFieldId"] = new SelectList(_context.Set<FarmField>(), "FarmFieldId", "FarmFieldId", cropCycle.FarmFieldId);
            return View(cropCycle);
        }

        // GET: CropCycles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cropCycle = await _context.CropCycle.FindAsync(id);
            if (cropCycle == null)
            {
                return NotFound();
            }
            ViewData["CropId"] = new SelectList(_context.Crop, "CropId", "CropId", cropCycle.CropId);
            ViewData["FarmFieldId"] = new SelectList(_context.Set<FarmField>(), "FarmFieldId", "FarmFieldId", cropCycle.FarmFieldId);
            return View(cropCycle);
        }

        // POST: CropCycles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CycleId,PlantingDate,ExpectedHarvestDate,ActualHarvestDate,YieldKg,Remarks,FarmFieldId,CropId")] CropCycle cropCycle)
        {
            if (id != cropCycle.CycleId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cropCycle);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CropCycleExists(cropCycle.CycleId))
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
            ViewData["CropId"] = new SelectList(_context.Crop, "CropId", "CropId", cropCycle.CropId);
            ViewData["FarmFieldId"] = new SelectList(_context.Set<FarmField>(), "FarmFieldId", "FarmFieldId", cropCycle.FarmFieldId);
            return View(cropCycle);
        }

        // GET: CropCycles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cropCycle = await _context.CropCycle
                .Include(c => c.Crop)
                .Include(c => c.FarmField)
                .FirstOrDefaultAsync(m => m.CycleId == id);
            if (cropCycle == null)
            {
                return NotFound();
            }

            return View(cropCycle);
        }

        // POST: CropCycles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cropCycle = await _context.CropCycle.FindAsync(id);
            if (cropCycle != null)
            {
                _context.CropCycle.Remove(cropCycle);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CropCycleExists(int id)
        {
            return _context.CropCycle.Any(e => e.CycleId == id);
        }
    }
}
