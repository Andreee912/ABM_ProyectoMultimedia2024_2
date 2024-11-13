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
using ABM_ProyectoMultimedia2024.Models.DTOs;
using ABM_ProyectoMultimedia2024.Helpers;

namespace ABM_ProyectoMultimedia2024.Controllers
{
    public class PeliculasController : Controller
    {

        private readonly IPelicula _Pelicula;

        public PeliculasController(IPelicula pelicula)
        {

            _Pelicula = pelicula;
        }


        // GET: Peliculas
        public async Task<IActionResult> Index()
        {
            var Peli = await _Pelicula.GetPeliculaAsync();

            return View(Peli);
            //await _context.Pelicula.ToListAsync()
        }

        public async Task<IActionResult> ListaPeliculas()
        {
            var Peli = await _Pelicula.GetPeliculaAsync();

            return PartialView(Peli);
            //await _context.Pelicula.ToListAsync()
        }



        // GET: Peliculas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pelicula = await _Pelicula.GetPeliculaDetallsAsync(id.Value);
            if (pelicula == null)
            {
                return NotFound();
            }

            return PartialView(pelicula);
        }

        // GET: Peliculas/Create
        public IActionResult Create()
        {

            return PartialView();
        }

        // POST: Peliculas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PeliculaDTO pelicula)
        {
            if (ModelState.IsValid)
            {
                var peliculadto = pelicula.ToOriginal();
                await _Pelicula.createPelicula(peliculadto);
                return Json(new { success = true });
            }
            else
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Any())
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.First().ErrorMessage
                    );

                return Json(new
                {
                    success = false,
                    errors = errors
                });
            }
        }



        // GET: Peliculas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {


            var pelicula = await _Pelicula.GetPeliculaDetallsAsync(id.Value);

            var peliculadto = pelicula.ToDto();
            return PartialView(peliculadto);
        }

        // POST: Peliculas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PeliculaDTO pelicula)
        {
            if (ModelState.IsValid)
            {
                var peliculadto = pelicula.ToOriginal();
                await _Pelicula.updatePelicula(peliculadto);
                return Json(new { success = true });
            }
            else
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Any())
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.First().ErrorMessage
                    );

                return Json(new
                {
                    success = false,
                    errors = errors
                });
            }
        }


        // GET: Peliculas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pelicula = await _Pelicula.GetPeliculaDetallsAsync(id.Value);
            if (pelicula == null)
            {
                return NotFound();
            }

            return PartialView(pelicula);
        }

        // POST: Peliculas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _Pelicula.DeletePeliculaAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction("Index", "Mantenedores");
        }

        private async Task<bool> PeliculaExists(int id)
        {
            return await _Pelicula.PeliculaExistsAsync(id);
        }
    }
}
