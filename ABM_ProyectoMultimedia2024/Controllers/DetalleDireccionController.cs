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
    public class DetalleDireccionController : Controller
    {
        private readonly SuperCineContext _context;

        public DetalleDireccionController(SuperCineContext context)
        {
            _context = context;
        }

        // GET: DetalleDireccion
        public async Task<IActionResult> Index()
        {
            var superCineContext = _context.DetalleDireccion.Include(d => d.IdClienteNavigation).Include(d => d.IdDireccionNavigation);
            return View(await superCineContext.ToListAsync());
        }

        // GET: DetalleDireccion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDireccion = await _context.DetalleDireccion
                .Include(d => d.IdClienteNavigation)
                .Include(d => d.IdDireccionNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleDireccion == id);
            if (detalleDireccion == null)
            {
                return NotFound();
            }

            return View(detalleDireccion);
        }

        // GET: DetalleDireccion/Create
        public IActionResult Create()
        {
            ViewData["IdCliente"] = new SelectList(_context.Cliente, "IdCliente", "Apellido1");
            ViewData["IdDireccion"] = new SelectList(_context.Direccion, "IdDireccion", "Ciudad");
            return View();
        }

        // POST: DetalleDireccion/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdDetalleDireccion,IdDireccion,IdCliente")] DetalleDireccion detalleDireccion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detalleDireccion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCliente"] = new SelectList(_context.Cliente, "IdCliente", "Apellido1", detalleDireccion.IdCliente);
            ViewData["IdDireccion"] = new SelectList(_context.Direccion, "IdDireccion", "Ciudad", detalleDireccion.IdDireccion);
            return View(detalleDireccion);
        }

        // GET: DetalleDireccion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDireccion = await _context.DetalleDireccion.FindAsync(id);
            if (detalleDireccion == null)
            {
                return NotFound();
            }
            ViewData["IdCliente"] = new SelectList(_context.Cliente, "IdCliente", "Apellido1", detalleDireccion.IdCliente);
            ViewData["IdDireccion"] = new SelectList(_context.Direccion, "IdDireccion", "Ciudad", detalleDireccion.IdDireccion);
            return View(detalleDireccion);
        }

        // POST: DetalleDireccion/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdDetalleDireccion,IdDireccion,IdCliente")] DetalleDireccion detalleDireccion)
        {
            if (id != detalleDireccion.IdDetalleDireccion)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleDireccion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleDireccionExists(detalleDireccion.IdDetalleDireccion))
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
            ViewData["IdCliente"] = new SelectList(_context.Cliente, "IdCliente", "Apellido1", detalleDireccion.IdCliente);
            ViewData["IdDireccion"] = new SelectList(_context.Direccion, "IdDireccion", "Ciudad", detalleDireccion.IdDireccion);
            return View(detalleDireccion);
        }

        // GET: DetalleDireccion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDireccion = await _context.DetalleDireccion
                .Include(d => d.IdClienteNavigation)
                .Include(d => d.IdDireccionNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleDireccion == id);
            if (detalleDireccion == null)
            {
                return NotFound();
            }

            return View(detalleDireccion);
        }

        // POST: DetalleDireccion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleDireccion = await _context.DetalleDireccion.FindAsync(id);
            if (detalleDireccion != null)
            {
                _context.DetalleDireccion.Remove(detalleDireccion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DetalleDireccionExists(int id)
        {
            return _context.DetalleDireccion.Any(e => e.IdDetalleDireccion == id);
        }
    }
}
