using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Controllers
{
    public class DetalleDirectorsController : Controller
    {
        private readonly SuperCineContext _context;

        public DetalleDirectorsController(SuperCineContext context)
        {
            _context = context;
        }

        // GET: DetalleDirectors
        public async Task<IActionResult> Index()
        {
            var superCineContext = _context.DetalleDirector.Include(d => d.IdDirectorNavigation).Include(d => d.IdPeliculaNavigation);
            return View(await superCineContext.ToListAsync());
        }

        // GET: DetalleDirectors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDirector = await _context.DetalleDirector
                .Include(d => d.IdDirectorNavigation)
                .Include(d => d.IdPeliculaNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleDirector == id);
            if (detalleDirector == null)
            {
                return NotFound();
            }

            return View(detalleDirector);
        }

        // GET: DetalleDirectors/Create
        public IActionResult Create()
        {
            ViewData["IdDirector"] = new SelectList(_context.Director, "IdDirector", "Nombre");
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "Titulo");
            return View();
        }

        // POST: DetalleDirectors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdDetalleDirector,IdDirector,IdPelicula")] DetalleDirector detalleDirector)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detalleDirector);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdDirector"] = new SelectList(_context.Director, "IdDirector", "Nombre", detalleDirector.IdDirector);
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "Titulo", detalleDirector.IdPelicula);
            return View(detalleDirector);
        }

        // GET: DetalleDirectors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDirector = await _context.DetalleDirector.FindAsync(id);
            if (detalleDirector == null)
            {
                return NotFound();
            }
            ViewData["IdDirector"] = new SelectList(_context.Director, "IdDirector", "IdDirector", detalleDirector.IdDirector);
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "IdPelicula", detalleDirector.IdPelicula);
            return View(detalleDirector);
        }

        // POST: DetalleDirectors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdDetalleDirector,IdDirector,IdPelicula")] DetalleDirector detalleDirector)
        {
            if (id != detalleDirector.IdDetalleDirector)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleDirector);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleDirectorExists(detalleDirector.IdDetalleDirector))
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
            ViewData["IdDirector"] = new SelectList(_context.Director, "IdDirector", "IdDirector", detalleDirector.IdDirector);
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "IdPelicula", detalleDirector.IdPelicula);
            return View(detalleDirector);
        }

        // GET: DetalleDirectors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDirector = await _context.DetalleDirector
                .Include(d => d.IdDirectorNavigation)
                .Include(d => d.IdPeliculaNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleDirector == id);
            if (detalleDirector == null)
            {
                return NotFound();
            }

            return View(detalleDirector);
        }

        // POST: DetalleDirectors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleDirector = await _context.DetalleDirector.FindAsync(id);
            if (detalleDirector != null)
            {
                _context.DetalleDirector.Remove(detalleDirector);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DetalleDirectorExists(int id)
        {
            return _context.DetalleDirector.Any(e => e.IdDetalleDirector == id);
        }
    }
}
