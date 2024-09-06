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
    public class DetalleActorsController : Controller
    {
        private readonly SuperCineContext _context;

        public DetalleActorsController(SuperCineContext context)
        {
            _context = context;
        }

        // GET: DetalleActors
        public async Task<IActionResult> Index()
        {
            var superCineContext = _context.DetalleActor.Include(d => d.IdActorNavigation).Include(d => d.IdPeliculaNavigation);
            return View(await superCineContext.ToListAsync());
        }

        // GET: DetalleActors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleActor = await _context.DetalleActor
                .Include(d => d.IdActorNavigation)
                .Include(d => d.IdPeliculaNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleActor == id);
            if (detalleActor == null)
            {
                return NotFound();
            }

            return View(detalleActor);
        }

        // GET: DetalleActors/Create
        public IActionResult Create()
        {
            ViewData["IdActor"] = new SelectList(_context.Actor, "IdActor", "Nombre");
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "Titulo");
            return View();
        }

        // POST: DetalleActors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdDetalleActor,IdPelicula,IdActor")] DetalleActor detalleActor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detalleActor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdActor"] = new SelectList(_context.Actor, "IdActor", "Nombre", detalleActor.IdActor);
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "Titulo", detalleActor.IdPelicula);
            return View(detalleActor);
        }

        // GET: DetalleActors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleActor = await _context.DetalleActor.FindAsync(id);
            if (detalleActor == null)
            {
                return NotFound();
            }
            ViewData["IdActor"] = new SelectList(_context.Actor, "IdActor", "IdActor", detalleActor.IdActor);
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "IdPelicula", detalleActor.IdPelicula);
            return View(detalleActor);
        }

        // POST: DetalleActors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdDetalleActor,IdPelicula,IdActor")] DetalleActor detalleActor)
        {
            if (id != detalleActor.IdDetalleActor)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleActor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleActorExists(detalleActor.IdDetalleActor))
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
            ViewData["IdActor"] = new SelectList(_context.Actor, "IdActor", "IdActor", detalleActor.IdActor);
            ViewData["IdPelicula"] = new SelectList(_context.Pelicula, "IdPelicula", "IdPelicula", detalleActor.IdPelicula);
            return View(detalleActor);
        }

        // GET: DetalleActors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleActor = await _context.DetalleActor
                .Include(d => d.IdActorNavigation)
                .Include(d => d.IdPeliculaNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleActor == id);
            if (detalleActor == null)
            {
                return NotFound();
            }

            return View(detalleActor);
        }

        // POST: DetalleActors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleActor = await _context.DetalleActor.FindAsync(id);
            if (detalleActor != null)
            {
                _context.DetalleActor.Remove(detalleActor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DetalleActorExists(int id)
        {
            return _context.DetalleActor.Any(e => e.IdDetalleActor == id);
        }
    }
}
