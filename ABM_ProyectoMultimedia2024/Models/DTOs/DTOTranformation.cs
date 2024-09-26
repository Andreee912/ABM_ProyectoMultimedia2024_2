using ABM_ProyectoMultimedia2024.Models.Tables;
namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public static class DTOTranformation
    {
        public static Pelicula ToOriginal(this PeliculaDTO dto)
        {
            return new()
            {

            };
        }

        public static PeliculaDTO ToDto(this Pelicula original)
        {
            return new()
            {
                Sinopsis = original.Sinopsis,
                Precio = original.Precio,
                Titulo = original.Titulo,
                Duracion = original.Duracion

            };
        }
    }
}



