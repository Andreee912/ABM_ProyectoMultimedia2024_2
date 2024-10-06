using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;

namespace ABM_ProyectoMultimedia2024.Controllers
{
    public class DetalleGenerosController : Controller
    {
        private readonly SuperCineContext _context;
        private readonly IDetalleGenero _detalleGenero;

        public DetalleGenerosController(SuperCineContext context, IDetalleGenero detalleGenero)
        {
            _context = context;
            _detalleGenero = detalleGenero;
        }



        // GET: DetalleGeneros
        public async Task<IActionResult> Index()
        {
            var a = await _detalleGenero.GetDetalleGeneroAsync();
            return View(a);
        }

        // GET: DetalleGeneros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleGenero = await _detalleGenero.GetDetalleGeneroDetallsAsync(id.Value);
            if (detalleGenero == null)
            {
                return NotFound();
            }

            return View(detalleGenero);
        }

        // GET: DetalleGeneros/Create
        public async Task<IActionResult> Create()
        {
            var generos = await _detalleGenero.GetGenerosAsync();
            var peliculas = await _detalleGenero.GetPeliculasAsync();

            ViewData["IdGenero"] = new SelectList(generos, "IdGenero", "NombreGenero");
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo");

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
                await _detalleGenero.createDetalleGenero(detalleGenero);
                return RedirectToAction(nameof(Index));
            }
            var generos = await _detalleGenero.GetGenerosAsync();
            var peliculas = await _detalleGenero.GetPeliculasAsync();

            ViewData["IdGenero"] = new SelectList(generos, "IdGenero", "NombreGenero", detalleGenero.IdGenero);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detalleGenero.IdPelicula);

            return View(detalleGenero);
        }

        // GET: DetalleGeneros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleGenero = await _detalleGenero.GetDetalleGeneroDetallsAsync(id.Value);
            if (detalleGenero == null)
            {
                return NotFound();
            }
            var generos = await _detalleGenero.GetGenerosAsync();
            var peliculas = await _detalleGenero.GetPeliculasAsync();

            ViewData["IdGenero"] = new SelectList(generos, "IdGenero", "NombreGenero", detalleGenero.IdGenero);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detalleGenero.IdPelicula);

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
                var result = await _detalleGenero.updateDetalleGenero(detalleGenero);

                if (result) // Si la actualización fue exitosa
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return NotFound();
                }
            }
            var generos = await _detalleGenero.GetGenerosAsync();
            var peliculas = await _detalleGenero.GetPeliculasAsync();

            ViewData["IdGenero"] = new SelectList(generos, "IdGenero", "NombreGenero", detalleGenero.IdGenero);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detalleGenero.IdPelicula);

            return View(detalleGenero);
        }

        // GET: DetalleGeneros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleGenero = await _detalleGenero.GetDetalleGeneroDetallsAsync(id.Value);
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
            bool isDeleted = await _detalleGenero.DeleteDetalleGeneroAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> DetalleGeneroExists(int id)
        {
            return await _detalleGenero.DetalleGeneroExistsAsync(id);
        }
    }
}
