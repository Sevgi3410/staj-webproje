using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Eticaret.Core.Entities;
using Eticaret.Data;
using Eticaret.WebUI.Utils;

namespace Eticaret.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UrunResimsController : Controller
    {
        private readonly DatebaseContext _context;

        public UrunResimsController(DatebaseContext context)
        {
            _context = context;
        }

        // GET: Admin/UrunResims
        public async Task<IActionResult> Index()
        {
            var datebaseContext = _context.ProductImages.Include(u => u.Product);
            return View(await datebaseContext.ToListAsync());
        }

        // GET: Admin/UrunResims/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var urunResim = await _context.ProductImages
                .Include(u => u.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (urunResim == null)
            {
                return NotFound();
            }

            return View(urunResim);
        }

        // GET: Admin/UrunResims/Create
        public IActionResult Create(string productId)
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", productId);
            return View();
        }

        // POST: Admin/UrunResims/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UrunResim urunResim, IFormFile? Name)
        {
            ModelState.Remove("Product");
            if (ModelState.IsValid)
            {
                urunResim.Name = await FileHelper.FileLoaderAsync(Name, "/Img/Products");
                _context.Add(urunResim);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", urunResim.ProductId);
            return View(urunResim);
        }

        // GET: Admin/UrunResims/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var urunResim = await _context.ProductImages.FindAsync(id);
            if (urunResim == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", urunResim.ProductId);
            return View(urunResim);
        }

        // POST: Admin/UrunResims/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UrunResim urunResim,IFormFile? Name, bool cbResmiSil = false)
        {
            if (id != urunResim.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (cbResmiSil)
                        urunResim.Name = string.Empty;

                    if (Name is not null)
                    {
                        urunResim.Name = await FileHelper.FileLoaderAsync(Name, "/Img/Products/");
                    }
                    _context.Update(urunResim);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UrunResimExists(urunResim.Id))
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
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", urunResim.ProductId);
            return View(urunResim);
        }

        // GET: Admin/UrunResims/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var urunResim = await _context.ProductImages
                .Include(u => u.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (urunResim == null)
            {
                return NotFound();
            }

            return View(urunResim);
        }

        // POST: Admin/UrunResims/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var urunResim = await _context.ProductImages.FindAsync(id);
            if (urunResim != null)
            {
                _context.ProductImages.Remove(urunResim);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UrunResimExists(int id)
        {
            return _context.ProductImages.Any(e => e.Id == id);
        }
    }
}
