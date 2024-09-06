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
    public class DetalleGenerosController : Controller
    {
        private readonly SuperCineContext _context;

        public DetalleGenerosController(SuperCineContext context)
        {
            _context = context;
        }

        // GET: DetalleGeneros
        public async Task<IActionResult> Index()
        {
            var superCineContext = _context.DetalleGenero.Include(d => d.IdGeneroNavigation).Include(d => d.IdPeliculaNavigation);
            return View(await superCineContext.ToListAsync());
        }

        // GET: DetalleGeneros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleGenero = await _context.DetalleGenero
                .Include(d => d.IdGeneroNavigation)
                .Include(d => d.IdPeliculaNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleGenero == id);
            if (detalleGenero == null)
            {
                return NotFound();
            }

            return View(detalleGenero);
        }

        // GET: DetalleGeneros/Create
        public IActionResult Create()
        {
            ViewData["IdGenero"] = new SelectList(_context.Genero, "IdGenero", "NombreGenero");
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "Titulo");
            return View();
        }

        // POST: DetalleGeneros/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdDetalleGenero,IdPelicula,IdGenero")] DetalleGenero detalleGenero)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detalleGenero);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdGenero"] = new SelectList(_context.Genero, "IdGenero", "NombreGenero", detalleGenero.IdGenero);
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "Titulo", detalleGenero.IdPelicula);
            return View(detalleGenero);
        }

        // GET: DetalleGeneros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleGenero = await _context.DetalleGenero.FindAsync(id);
            if (detalleGenero == null)
            {
                return NotFound();
            }
            ViewData["IdGenero"] = new SelectList(_context.Genero, "IdGenero", "IdGenero", detalleGenero.IdGenero);
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "IdPelicula", detalleGenero.IdPelicula);
            return View(detalleGenero);
        }

        // POST: DetalleGeneros/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdDetalleGenero,IdPelicula,IdGenero")] DetalleGenero detalleGenero)
        {
            if (id != detalleGenero.IdDetalleGenero)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleGenero);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleGeneroExists(detalleGenero.IdDetalleGenero))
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
            ViewData["IdGenero"] = new SelectList(_context.Genero, "IdGenero", "IdGenero", detalleGenero.IdGenero);
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "IdPelicula", detalleGenero.IdPelicula);
            return View(detalleGenero);
        }

        // GET: DetalleGeneros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleGenero = await _context.DetalleGenero
                .Include(d => d.IdGeneroNavigation)
                .Include(d => d.IdPeliculaNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleGenero == id);
            if (detalleGenero == null)
            {
                return NotFound();
            }

            return View(detalleGenero);
        }

        // POST: DetalleGeneros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleGenero = await _context.DetalleGenero.FindAsync(id);
            if (detalleGenero != null)
            {
                _context.DetalleGenero.Remove(detalleGenero);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DetalleGeneroExists(int id)
        {
            return _context.DetalleGenero.Any(e => e.IdDetalleGenero == id);
        }
    }
}
