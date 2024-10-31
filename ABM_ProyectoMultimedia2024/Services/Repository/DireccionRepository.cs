using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class DireccionRepository : IDireccion
    {
        private readonly SuperCineContext _context;

        public DireccionRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createDireccion(Direccion d)
        {
            _context.Direccion.Add(d);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDireccionAsync(int id)
        {
            var direccion = await _context.Direccion.FindAsync(id);
            if (direccion != null)
            {


                _context.Direccion.Remove(direccion);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<bool> DireccionExistsAsync(int id)
        {
            return await _context.Direccion.AnyAsync(e => e.IdDireccion == id);
        }

        public async Task<List<Direccion>> GetDireccionAsync()
        {
            var SuperCineContext = await _context.Direccion.
                Include(De => De.DetalleDireccion).
                ThenInclude(D => D.IdClienteNavigation).ToListAsync();
            return SuperCineContext;
        }

        public async Task<Direccion> GetDireccionDetallsAsync(int id)
        {
            var direccion = await _context.Direccion
               .FirstOrDefaultAsync(m => m.IdDireccion == id);
            return direccion;
        }

        public async Task<Direccion> updateDireccion(Direccion direccion)
        {
            
                _context.Direccion.Update(direccion);
                await _context.SaveChangesAsync();
                return direccion;  // Retorna true si la actualización es exitosa.
            
        }
        public async Task<List<SelectListItem>> GetFormattedDireccionesAsync()
        {
            var direcciones = await _context.Direccion.Select(d => new SelectListItem
            {
                Value = d.IdDireccion.ToString(),
                Text = $"{d.Pais}, {d.Ciudad} - {d.CodigoPostal}" // Formato País, Ciudad - Detalle
            }).ToListAsync();

            return direcciones;
        }

        public async Task<List<SelectListItem>> GetDireccionesByClienteAsync(int clienteId)
        {
            var direcciones = await _context.DetalleDireccion
                .Where(dd => dd.IdCliente == clienteId)
                .Select(dd => new SelectListItem
                {
                    Value = dd.IdDireccion.ToString(),
                    Text = $"{dd.IdDireccionNavigation.Pais}, {dd.IdDireccionNavigation.Ciudad} - {dd.IdDireccionNavigation.CodigoPostal}"
                })
                .ToListAsync();

            return direcciones;
        }

    }
}
