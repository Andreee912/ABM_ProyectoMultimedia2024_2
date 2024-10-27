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
    public class FormularioController : Controller
    {

        private readonly IPedido _pedido;

        public FormularioController(IPedido pedido)
        {

            _pedido = pedido;
        }


        // GET: Pedidoes
        public async Task<IActionResult> Index()
        {
            var clientes = await _pedido.GetClientesAsync();
            ViewData["IdCliente"] = new SelectList(clientes, "IdCliente", "Nombre");
            return View();
        }
    }
}
