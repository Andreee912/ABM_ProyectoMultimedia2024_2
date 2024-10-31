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
using ABM_ProyectoMultimedia2024.Services.Repository;

namespace ABM_ProyectoMultimedia2024.Controllers
{
    public class FormularioController : Controller
    {

        private readonly ICliente _cliente;
        private readonly IDireccion _direccion;
        private readonly IPelicula _pelicula;

        public FormularioController(ICliente cliente, IDireccion direccion, IPelicula pelicula)
        {
            _cliente = cliente;
            _direccion = direccion;
            _pelicula = pelicula;
        }





        // GET: FORMULARIOOOOOOOO
        public async Task<IActionResult> Index()
        {
            var clientes = await _cliente.GetClienteAsync();

            ViewData["IdCliente"] = new SelectList(clientes, "IdCliente", "Nombre");
            ViewBag.IdDireccion = await _direccion.GetFormattedDireccionesAsync();
            return View();
        }

        public async Task<IActionResult> GetDireccionesByCliente(int clienteId)
        {
            var direcciones = await _direccion.GetDireccionesByClienteAsync(clienteId);
            return Json(direcciones);
        }

        public async Task<IActionResult> GetClienteDetails(int clienteId)
        {
            var cliente = await _cliente.GetClienteDetallsAsync(clienteId);
            if (cliente != null)
            {
                return Json(new
                {
                    nombre = cliente.Nombre,
                    correo = cliente.Correo,
                    telefono = cliente.Telefeno
                });
            }
            return Json(null);
        }

    }
}
