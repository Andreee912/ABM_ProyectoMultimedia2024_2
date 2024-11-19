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
            private readonly IPedido _pedido;

        public FormularioController(ICliente cliente, IDireccion direccion, IPelicula pelicula, IPedido pedido)
        {
            _cliente = cliente;
            _direccion = direccion;
            _pelicula = pelicula;
            _pedido = pedido;
        }



        // GET: FORMULARIOOOOOOOO
        public async Task<IActionResult> Index()
            {
                var clientes = await _cliente.GetClienteAsync();

                // Crear una lista que combine nombre y apellidos
                var clientesSelectList = clientes.Select(c => new
                {
                    IdCliente = c.IdCliente,
                    FullName = $"{c.Nombre} {c.Apellido1} {c.Apellido2}"
                }).ToList();

                ViewData["IdCliente"] = new SelectList(clientesSelectList, "IdCliente", "FullName");

                var peliculas = await _pelicula.GetPeliculaAsync();
                ViewBag.Peliculas = new SelectList(peliculas, "IdPelicula", "Titulo");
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
                        nombre = $"{cliente.Nombre} {cliente.Apellido1} {cliente.Apellido2}",
                        correo = cliente.Correo,
                        telefono = cliente.Telefeno
                    });
                }
                return Json(null);
            }
            public async Task<IActionResult> GetPeliculaDetails(int peliculaId)
            {
                var pelicula = await _pelicula.GetPeliculaDetallsAsync(peliculaId);
                if (pelicula != null)
                {
                    return Json(new
                    {
                        id = pelicula.IdPelicula,
                        titulo = pelicula.Titulo,
                        valorUnitario = pelicula.Precio // Devuelve el precio aquí
                    });
                }
                return Json(null);
            }

            public async Task<IActionResult> GetDireccionDetails(int direccionId)
            {
                var direccion = await _direccion.GetDireccionDetallsAsync(direccionId);
                if (direccion != null)
                {
                    return Json(new
                    {
                        pais = direccion.Pais,
                        ciudad = direccion.Ciudad,
                        codigoPostal = direccion.CodigoPostal
                    });
                }
                return Json(null);
            }


        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] FormularioDTO formulario)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Datos inválidos. Por favor, revise el formulario."
                });
            }

            try
            {
                // Crear un nuevo pedido
                var nuevoPedido = new Pedido
                {
                    IdCliente = formulario.IdCliente,
                    FechaPedido = DateTime.Now,
                    Descripcion = formulario.Descripcion ?? "se compraron películas",
                    Total = formulario.Total ?? 0
                };

                // Guardar el pedido en la base de datos
                if (!await _pedido.createPedido(nuevoPedido) || nuevoPedido.IdPedido == 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "No se pudo crear el pedido. Inténtelo más tarde."
                    });
                }

                // Preparar los detalles del pedido
                var detallesPedido = formulario.DetallesPedido.Select(detalle => new DetallePedido
                {
                    IdPelicula = detalle.IdPelicula,
                    PrecioUnitario = detalle.PrecioUnitario,
                    Cantidad = detalle.Cantidad ?? 0,
                    IdPedido = nuevoPedido.IdPedido
                }).ToList();

                // Guardar los detalles del pedido en la base de datos
                if (!await _pedido.createDetallesPedido(detallesPedido))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No se pudieron guardar los detalles del pedido. Inténtelo más tarde."
                    });
                }

                // Respuesta exitosa
                return Json(new
                {
                    success = true,
                    pedidoId = nuevoPedido.IdPedido,
                    message = "Pedido creado correctamente"
                });
            }
            catch (Exception ex)
            {
                // Log de error y respuesta de error genérica
                Console.WriteLine($"[Error] Crear Pedido: {ex.Message}");
                return Json(new
                {
                    success = false,
                    message = "Ocurrió un error inesperado. Inténtelo más tarde."
                });
            }
        }






    }



}
