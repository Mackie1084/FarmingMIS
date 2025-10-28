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
    public class FarmFieldsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FarmFieldsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FarmFields
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.FarmField.Include(f => f.Farm);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: FarmFields/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var farmField = await _context.FarmField
                .Include(f => f.Farm)
                .FirstOrDefaultAsync(m => m.FarmFieldId == id);
            if (farmField == null)
            {
                return NotFound();
            }

            return View(farmField);
        }

        // GET: FarmFields/Create
        public IActionResult Create()
        {
            ViewData["FarmId"] = new SelectList(_context.Farm, "FarmId", "FarmId");
            return View();
        }

        // POST: FarmFields/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FarmFieldId,FarmFieldName,AreaHectares,SoilType,IrrigationType,Status,FarmId")] FarmField farmField)
        {
            if (ModelState.IsValid)
            {
                _context.Add(farmField);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FarmId"] = new SelectList(_context.Farm, "FarmId", "FarmId", farmField.FarmId);
            return View(farmField);
        }

        // GET: FarmFields/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var farmField = await _context.FarmField.FindAsync(id);
            if (farmField == null)
            {
                return NotFound();
            }
            ViewData["FarmId"] = new SelectList(_context.Farm, "FarmId", "FarmId", farmField.FarmId);
            return View(farmField);
        }

        // POST: FarmFields/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FarmFieldId,FarmFieldName,AreaHectares,SoilType,IrrigationType,Status,FarmId")] FarmField farmField)
        {
            if (id != farmField.FarmFieldId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(farmField);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FarmFieldExists(farmField.FarmFieldId))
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
            ViewData["FarmId"] = new SelectList(_context.Farm, "FarmId", "FarmId", farmField.FarmId);
            return View(farmField);
        }

        // GET: FarmFields/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var farmField = await _context.FarmField
                .Include(f => f.Farm)
                .FirstOrDefaultAsync(m => m.FarmFieldId == id);
            if (farmField == null)
            {
                return NotFound();
            }

            return View(farmField);
        }

        // POST: FarmFields/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var farmField = await _context.FarmField.FindAsync(id);
            if (farmField != null)
            {
                _context.FarmField.Remove(farmField);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FarmFieldExists(int id)
        {
            return _context.FarmField.Any(e => e.FarmFieldId == id);
        }
    }
}
