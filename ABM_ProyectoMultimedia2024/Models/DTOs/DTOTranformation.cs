using ABM_ProyectoMultimedia2024.Models.Tables;
namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public static class DTOTranformation
    {
        public static Pelicula ToOriginal(this PeliculaDTO dto)
        {
            return new()
            {

                IdPelicula = dto.IdPelicula,
                Sinopsis = dto.Sinopsis,
                Precio = dto.Precio,
                Titulo = dto.Titulo,
                Duracion = dto.Duracion,
                Agno = dto.Agno,
                Imagen = dto.Imagen,
                Link = dto.Link
            };
        }

        public static PeliculaDTO ToDto(this Pelicula original)
        {
            return new()
            {
                IdPelicula = original.IdPelicula,
                Sinopsis = original.Sinopsis,
                Precio = original.Precio,
                Titulo = original.Titulo,
                Duracion = original.Duracion,
                Agno = original.Agno,
                Imagen = original.Imagen,
                Link = original.Link
            };
        }
        public static Director ToOriginal(this DirectorDTO dto)
        {
            return new()
            {
                IdDirector = dto.IdDirector,
                Nombre = dto.Nombre,
                Apellido = dto.Apellido

            };
        }

        public static DirectorDTO ToDto(this Director original)
        {
            return new()
            {
                IdDirector = original.IdDirector,
                Nombre = original.Nombre,
                Apellido = original.Apellido

            };
        }

        public static Actor ToOriginal(this ActorDTO dto)
        {
            return new()
            {
               IdActor = dto.IdActor,
               Nombre= dto.Nombre,
               Apellido = dto.Apellido

            };
        }

        public static ActorDTO ToDto(this Actor original)
        {
            return new()
            {
                IdActor= original.IdActor,
                Nombre= original.Nombre,
                Apellido= original.Apellido

            };
        }
    }
}



