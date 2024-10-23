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

namespace ABM_ProyectoMultimedia2024.Controllers
{
    public class DirectorsController : Controller
    {
        
        private readonly IDirector _Director;

        public DirectorsController(IDirector director)
        {
            
            _Director = director;
        }



        // GET: Directors
        public async Task<IActionResult> Index()
        {
            var Director = await _Director.GetDirectorAsync();

            return View(Director);
        }
        public async Task<IActionResult> ListaDirectores()
        {
            var Director = await _Director.GetDirectorAsync();

            return PartialView(Director);
        }

        // GET: Directors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var director = await _Director.GetDirectorDetallsAsync(id.Value);
            if (director == null)
            {
                return NotFound();
            }

            return View(director);
        }

        // GET: Directors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Directors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DirectorDTO director)
        {
            if (ModelState.IsValid)
            {
                var directordto = director.ToOriginal();
                await _Director.createDirector(directordto);
                return RedirectToAction("Index", "Mantenedores");
            }
            return View(director);
        }

        // GET: Directors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var director = await _Director.GetDirectorDetallsAsync(id.Value);
            if (director == null)
            {
                return NotFound();
            }
            var directordto = director.ToDto();
            return View(directordto);
        }

        // POST: Directors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  DirectorDTO director)
        {
            if (id != director.IdDirector)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var directordto = director.ToOriginal();
                var result = await _Director.updateDirector(directordto);

                if (result) // Si la actualización fue exitosa
                {
                    return RedirectToAction("Index", "Mantenedores");
                }
                else
                {
                    return NotFound();
                }
            }
            return View(director);
        }

        // GET: Directors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var director = await _Director.GetDirectorDetallsAsync(id.Value);
            if (director == null)
            {
                return NotFound();
            }

            return View(director);
        }

        // POST: Directors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _Director.DeleteDirectorAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction("Index", "Mantenedores");
        }

        private async Task<bool> DirectorExists(int id)
        {
            return await _Director.DirectorExistsAsync(id);
        }
    }
}
