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
    public class DireccionController : Controller
    {
        
        private readonly IDireccion _direccion;

        public DireccionController( IDireccion direccion)
        {
            
            _direccion = direccion;
        }



        // GET: Direccion
        public async Task<IActionResult> Index()
        {
            var Direccion = await _direccion.GetDireccionAsync();
            return View(Direccion);
        }

        public async Task<IActionResult> ListaDireccion()
        {
            var Direccion = await _direccion.GetDireccionAsync();
            return PartialView(Direccion);
        }
        // GET: Direccion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var direccion = await _direccion.GetDireccionDetallsAsync(id.Value);
            if (direccion == null)
            {
                return NotFound();
            }

            return PartialView(direccion);
        }

        // GET: Direccion/Create
        public IActionResult Create()
        {
            return PartialView();
        }

        // POST: Direccion/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DireccionDTO direccion)
        {
            if (ModelState.IsValid)
            {
                var direcciondto = direccion.ToOriginal();
                await _direccion.createDireccion(direcciondto);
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

        // GET: Direccion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            

            var direccion = await _direccion.GetDireccionDetallsAsync(id.Value);
            var direcciondto = direccion.ToDto();
            return PartialView(direcciondto);
        }

        // POST: Direccion/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DireccionDTO direccion)
        {

            if (ModelState.IsValid)
            {
                var direcciondto = direccion.ToOriginal();
                var result = await _direccion.updateDireccion(direcciondto);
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

        // GET: Direccion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var direccion = await _direccion.GetDireccionDetallsAsync(id.Value);
            if (direccion == null)
            {
                return NotFound();
            }

            return PartialView(direccion);
        }

        // POST: Direccion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _direccion.DeleteDireccionAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction("Index", "Mantenedores");
        }

        private async Task<bool> DireccionExists(int id)
        {
            return await _direccion.DireccionExistsAsync(id);
        }
    }
}
