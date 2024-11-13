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
using System.IO;
using ABM_ProyectoMultimedia2024.Models.DTOs;

namespace ABM_ProyectoMultimedia2024.Controllers
{
    public class ActorsController : Controller
    {
        
        private readonly IActor _Actor;

        public ActorsController(IActor actor)
        {
            
            _Actor = actor;
        }



        // GET: Actors
        public async Task<IActionResult> Index()
        {
            var Actor = await _Actor.GetActorAsync();
            return View(Actor);
        }
        public async Task<IActionResult> ListaActores()
        {
            var Actor = await _Actor.GetActorAsync();
            return PartialView(Actor);
        }

        // GET: Actors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actor = await _Actor.GetActorDetallsAsync(id.Value);
            if (actor == null)
            {
                return NotFound();
            }

            return PartialView(actor);
        }

        // GET: Actors/Create
        public IActionResult Create()
        {
            return PartialView();
        }

        // POST: Actors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ActorDTO actor)
        {
            if (ModelState.IsValid)
            {
                var actordto = actor.ToOriginal();
                await _Actor.createActor(actordto);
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

        // GET: Actors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            

            var actor = await _Actor.GetActorDetallsAsync(id.Value);
            var actordto = actor.ToDto();
            return PartialView(actordto);
        }

        // POST: Actors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ActorDTO actor)
        {
            if (ModelState.IsValid)
            {
                var actordto = actor.ToOriginal();
                var result = await _Actor.updateActor(actordto);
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

        // GET: Actors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actor = await _Actor.GetActorDetallsAsync(id.Value);
            if (actor == null)
            {
                return NotFound();
            }

            return PartialView(actor);
        }

        // POST: Actors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _Actor.DeleteActorAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction("Index", "Mantenedores");
        }

        private async Task<bool> ActorExists(int id)
        {
            return await _Actor.ActorExistsAsync(id);
        }
    }
}
