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
using System.Numerics;
using ABM_ProyectoMultimedia2024.Models.DTOs;
using System.IO;

namespace ABM_ProyectoMultimedia2024.Controllers
{
    public class GeneroesController : Controller
    {

        private readonly IGenero _Genero;

        public GeneroesController(IGenero genero)
        {

            _Genero = genero;
        }


        // GET: Generoes
        public async Task<IActionResult> Index()
        {
            var generos = await _Genero.GetGeneroAsync();
            return View(generos);
        }
        public async Task<IActionResult> ListaGeneros()
        {
            var generos = await _Genero.GetGeneroAsync();
            return PartialView(generos);
        }

        // GET: Generoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genero = await _Genero.GetGeneroDetallsAsync(id.Value);
            if (genero == null)
            {
                return NotFound();
            }

            return PartialView(genero);
        }

        // GET: Generoes/Create
        public IActionResult Create()
        {
            return PartialView();
        }

        // POST: Generoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GeneroDTO genero)
        {
            if (ModelState.IsValid)
            {
                var generodto = genero.ToOriginal();
                await _Genero.createGenero(generodto);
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

        // GET: Generoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {


            var genero = await _Genero.GetGeneroDetallsAsync(id.Value);

            var generodto = genero.ToDto();
            return PartialView(generodto);
        }

        // POST: Generoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GeneroDTO genero)
        {

            if (ModelState.IsValid)
            {
                var generodto = genero.ToOriginal();
                var result = await _Genero.updateGenero(generodto);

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

        // GET: Generoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genero = await _Genero.GetGeneroDetallsAsync(id.Value);
            if (genero == null)
            {
                return NotFound();
            }

            return PartialView(genero);
        }

        // POST: Generoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _Genero.DeleteGeneroAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction("Index", "Mantenedores");
        }

        private async Task<bool> GeneroExists(int id)
        {
            return await _Genero.GeneroExistsAsync(id);
        }
    }
}
