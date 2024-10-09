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
    public class DetallePedidosController : Controller
    {
        private readonly SuperCineContext _context;
        private readonly IDetallePedidos _detallePedidos;

        public DetallePedidosController(SuperCineContext context, IDetallePedidos detallePedidos)
        {
            _context = context;
            _detallePedidos = detallePedidos;
        }


        // GET: DetallePedidos
        public async Task<IActionResult> Index()
        {
            var a = await _detallePedidos.GetDetallePedidoAsync();
            return View(a);
        }

        // GET: DetallePedidos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detallePedido = await _detallePedidos.GetDetallePedidoDetallsAsync(id.Value);
            if (detallePedido == null)
            {
                return NotFound();
            }

            return View(detallePedido);
        }

        // GET: DetallePedidos/Create
        public async Task<IActionResult> Create()
        {
            var pedidos = await _detallePedidos.GetPedidosAsync();
            var peliculas = await _detallePedidos.GetPeliculasAsync();

            ViewData["IdPedido"] = new SelectList(pedidos, "IdPedido", "IdPedido");
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo");

            return View();
        }

        // POST: DetallePedidos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdDetallePedido,IdPelicula,IdPedido")] DetallePedido detallePedido)
        {
            if (ModelState.IsValid)
            {
                
                await _detallePedidos.createDetallePedido(detallePedido);
                return RedirectToAction(nameof(Index));
            }
            var pedidos = await _detallePedidos.GetPedidosAsync();
            var peliculas = await _detallePedidos.GetPeliculasAsync();

            ViewData["IdPedido"] = new SelectList(pedidos, "IdPedido", "IdPedido", detallePedido.IdPedido);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detallePedido.IdPelicula);

            return View(detallePedido);
        }

        // GET: DetallePedidos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detallePedido = await _detallePedidos.GetDetallePedidoDetallsAsync(id.Value);
            if (detallePedido == null)
            {
                return NotFound();
            }
            var pedidos = await _detallePedidos.GetPedidosAsync();
            var peliculas = await _detallePedidos.GetPeliculasAsync();

            ViewData["IdPedido"] = new SelectList(pedidos, "IdPedido", "IdPedido", detallePedido.IdPedido);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detallePedido.IdPelicula);

            return View(detallePedido);
        }

        // POST: DetallePedidos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdDetallePedido,IdPelicula,IdPedido")] DetallePedido detallePedido)
        {
            if (id != detallePedido.IdDetallePedido)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await _detallePedidos.updateDetallePedido(detallePedido);

                if (result) // Si la actualización fue exitosa
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return NotFound();
                }
            }
            var pedidos = await _detallePedidos.GetPedidosAsync();
            var peliculas = await _detallePedidos.GetPeliculasAsync();

            ViewData["IdPedido"] = new SelectList(pedidos, "IdPedido", "IdPedido", detallePedido.IdPedido);
            ViewData["IdPelicula"] = new SelectList(peliculas, "IdPelicula", "Titulo", detallePedido.IdPelicula);

            return View(detallePedido);
        }

        // GET: DetallePedidos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detallePedido = await _detallePedidos.GetDetallePedidoDetallsAsync(id.Value);
            if (detallePedido == null)
            {
                return NotFound();
            }

            return View(detallePedido);
        }

        // POST: DetallePedidos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _detallePedidos.DeleteDetallePedidoAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> DetallePedidoExists(int id)
        {
            return await _detallePedidos.DetallePedidoExistsAsync(id);
        }
    }
}
