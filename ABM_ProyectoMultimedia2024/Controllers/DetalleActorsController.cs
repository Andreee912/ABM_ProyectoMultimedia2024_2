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
    public class DetalleActorsController : Controller
    {
        private readonly SuperCineContext _context;
        private readonly IDetalleActor _DetalleActor;

        public DetalleActorsController(SuperCineContext context, IDetalleActor detalleActor)
        {
            _context = context;
            _DetalleActor = detalleActor;
        }


        // GET: DetalleActors
        public async Task<IActionResult> Index()
        {
            var a = await _DetalleActor.GetDetalleActorAsync();
            return View(a);
        }

        // GET: DetalleActors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleActor = await _DetalleActor.GetDetalleActorDetallsAsync(id.Value);
            if (detalleActor == null)
            {
                return NotFound();
            }

            return View(detalleActor);
        }

        // GET: DetalleActors/Create
        public async Task<IActionResult> Create()
        {
            var actores = await _DetalleActor.GetActoresAsync();
            var peliculas = await _DetalleActor.GetPeliculasAsync();

            ViewData["IdActor"] = new SelectList(actores, "IdActor", "Nombre");
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo");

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
                await _DetalleActor.createDetalleActor(detalleActor);
                return RedirectToAction(nameof(Index));
            }
            var actores = await _DetalleActor.GetActoresAsync();
            var peliculas = await _DetalleActor.GetPeliculasAsync();

            ViewData["IdActor"] = new SelectList(actores, "IdActor", "Nombre", detalleActor.IdActor);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detalleActor.IdPelicula);

            return View(detalleActor);
        }

        // GET: DetalleActors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleActor = await _DetalleActor.GetDetalleActorDetallsAsync(id.Value);
            if (detalleActor == null)
            {
                return NotFound();
            }
            var actores = await _DetalleActor.GetActoresAsync();
            var peliculas = await _DetalleActor.GetPeliculasAsync();

            ViewData["IdActor"] = new SelectList(actores, "IdActor", "Nombre", detalleActor.IdActor);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detalleActor.IdPelicula);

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
                var result = await _DetalleActor.updateDetalleActor(detalleActor);

                if (result) // Si la actualización fue exitosa
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return NotFound();
                }
                
            }
            var actores = await _DetalleActor.GetActoresAsync();
            var peliculas = await _DetalleActor.GetPeliculasAsync();

            ViewData["IdActor"] = new SelectList(actores, "IdActor", "Nombre", detalleActor.IdActor);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detalleActor.IdPelicula);

            return View(detalleActor);
        }

        // GET: DetalleActors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleActor = await _DetalleActor.GetDetalleActorDetallsAsync(id.Value);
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
            bool isDeleted = await _DetalleActor.DeleteDetalleActorAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> DetalleActorExists(int id)
        {
            return await _DetalleActor.DetalleActorExistsAsync(id);
        }
    }
}
