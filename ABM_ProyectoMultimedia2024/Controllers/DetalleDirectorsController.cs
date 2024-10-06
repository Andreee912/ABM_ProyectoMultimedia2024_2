using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Repository;
using ABM_ProyectoMultimedia2024.Services.Interfaces;

namespace ABM_ProyectoMultimedia2024.Controllers
{
    public class DetalleDirectorsController : Controller
    {
        private readonly SuperCineContext _context;
        private readonly IDetalleDirector _detalleDirector;

        public DetalleDirectorsController(SuperCineContext context, IDetalleDirector detalleDirector)
        {
            _context = context;
            _detalleDirector = detalleDirector;
        }





        // GET: DetalleDirectors
        public async Task<IActionResult> Index()
        {
            var a = await _detalleDirector.GetDetalleDirectorAsync();
            return View(a);
        }

        // GET: DetalleDirectors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDirector = await _detalleDirector.GetDetalleDirectorDetallsAsync(id.Value);
            if (detalleDirector == null)
            {
                return NotFound();
            }

            return View(detalleDirector);
        }

        // GET: DetalleDirectors/Create
        public async Task<IActionResult> Create()
        {
            var directores = await _detalleDirector.GetDirectoresAsync();
            var peliculas = await _detalleDirector.GetPeliculasAsync();

            ViewData["IdDirector"] = new SelectList(directores, "IdDirector", "Nombre");
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo");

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

                await _detalleDirector.createDetalleDirector(detalleDirector);
                return RedirectToAction(nameof(Index));
            }
            var directores = await _detalleDirector.GetDirectoresAsync();
            var peliculas = await _detalleDirector.GetPeliculasAsync();

            ViewData["IdDirector"] = new SelectList(directores, "IdDirector", "Nombre", detalleDirector.IdDirector);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detalleDirector.IdPelicula);

            return View(detalleDirector);
        }

        // GET: DetalleDirectors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDirector = await _detalleDirector.GetDetalleDirectorDetallsAsync(id.Value);
            if (detalleDirector == null)
            {
                return NotFound();
            }
            var directores = await _detalleDirector.GetDirectoresAsync();
            var peliculas = await _detalleDirector.GetPeliculasAsync();

            ViewData["IdDirector"] = new SelectList(directores, "IdDirector", "Nombre", detalleDirector.IdDirector);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detalleDirector.IdPelicula);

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
                var result = await _detalleDirector.updateDetalleDirector(detalleDirector);

                if (result) // Si la actualización fue exitosa
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return NotFound();
                }
            }
            var directores = await _detalleDirector.GetDirectoresAsync();
            var peliculas = await _detalleDirector.GetPeliculasAsync();

            ViewData["IdDirector"] = new SelectList(directores, "IdDirector", "Nombre", detalleDirector.IdDirector);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detalleDirector.IdPelicula);

            return View(detalleDirector);
        }

        // GET: DetalleDirectors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDirector = await _detalleDirector.GetDetalleDirectorDetallsAsync(id.Value);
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
            bool isDeleted = await _detalleDirector.DeleteDetalleDirectorAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> DetalleDirectorExists(int id)
        {
            return await _detalleDirector.DetalleDirectorExistsAsync(id);
        }
    }
}
