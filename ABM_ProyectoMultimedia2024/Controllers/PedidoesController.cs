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
    public class PedidoesController : Controller
    {
        
        private readonly IPedido _pedido;

        public PedidoesController(IPedido pedido)
        {
            
            _pedido = pedido;
        }


        // GET: Pedidoes
        public async Task<IActionResult> Index()
        {
            var pedido = await _pedido.GetPedidoAsync();
            return View(pedido);
        }
        public async Task<IActionResult> ListaPedidos()
        {
            var pedido = await _pedido.GetPedidoAsync();
            return PartialView(pedido);
        }

        // GET: Pedidoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _pedido.GetPedidoDetallsAsync(id.Value);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // GET: Pedidoes/Create
        public async Task<IActionResult> Create()
        {
            var clientes = await _pedido.GetClientesAsync();
            ViewData["IdCliente"] = new SelectList(clientes, "IdCliente", "Nombre");
            return View();
        }

        // POST: Pedidoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PedidoDTO pedido)
        {
            if (ModelState.IsValid)
            {
               var pedidodto = pedido.ToOriginal();
                await _pedido.createPedido(pedidodto);
                return RedirectToAction("Index", "Mantenedores");
            }
            var clientes = await _pedido.GetClientesAsync();
            ViewData["IdCliente"] = new SelectList(clientes, "IdCliente", "Nombre", pedido.IdCliente);
            return View(pedido);
        }

        // GET: Pedidoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _pedido.GetPedidoDetallsAsync(id.Value);
            if (pedido == null)
            {
                return NotFound();
            }

            var clientes = await _pedido.GetClientesAsync();
            ViewData["IdCliente"] = new SelectList(clientes, "IdCliente", "Nombre", pedido.IdCliente);

            var pedidodto= pedido.ToDto();
            return View(pedidodto);
        }

        // POST: Pedidoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PedidoDTO pedido)
        {
            if (id != pedido.IdPedido)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var pedidodto = pedido.ToOriginal();
                var result = await _pedido.updatePedido(pedidodto);

                if (result) // Si la actualización fue exitosa
                {
                    return RedirectToAction("Index", "Mantenedores");
                }
                else
                {
                    return NotFound();
                }
            }

            var clientes = await _pedido.GetClientesAsync();
            ViewData["IdCliente"] = new SelectList(clientes, "IdCliente", "Nombre", pedido.IdCliente);
            return View(pedido);
        }

        // GET: Pedidoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _pedido.GetPedidoDetallsAsync(id.Value);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // POST: Pedidoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _pedido.DeletePedidoAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction("Index", "Mantenedores");
        }

        private async Task<bool> PedidoExists(int id)
        {
            return await _pedido.PedidoExistsAsync(id);
        }
    }
}
