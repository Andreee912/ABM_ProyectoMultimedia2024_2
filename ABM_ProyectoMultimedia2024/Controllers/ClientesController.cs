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
    public class ClientesController : Controller
    {
        
        private readonly ICliente _cliente;

        public ClientesController(ICliente cliente)
        {
            
            _cliente = cliente;
        }



        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            var Cliente = await _cliente.GetClienteAsync();
            return View(Cliente);
        }
        public async Task<IActionResult> ListaClientes()
        {
            var Cliente = await _cliente.GetClienteAsync();
            return PartialView(Cliente);
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _cliente.GetClienteDetallsAsync(id.Value);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteDTO cliente)
        {
            if (ModelState.IsValid)
            {
                var clientedto = cliente.ToOriginal();
                await _cliente.createCliente(clientedto);
                return RedirectToAction("Index", "Mantenedores");
            }
            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _cliente.GetClienteDetallsAsync(id.Value);
            if (cliente == null)
            {
                return NotFound();
            }
            var clientedto = cliente.ToDto();
            return View(clientedto);
        }

        // POST: Clientes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,ClienteDTO cliente)
        {
            if (id != cliente.IdCliente)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var clientedto = cliente.ToOriginal();
                var result = await _cliente.updateCliente(clientedto);

                if (result) // Si la actualización fue exitosa
                {
                    return RedirectToAction("Index", "Mantenedores");
                }
                else
                {
                    return NotFound();
                }
            }
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _cliente.GetClienteDetallsAsync(id.Value);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _cliente.DeleteClienteAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction("Index", "Mantenedores");
        }

        private async Task<bool> ClienteExists(int id)
        {
            return await _cliente.ClienteExistsAsync(id);
        }
    }
}
