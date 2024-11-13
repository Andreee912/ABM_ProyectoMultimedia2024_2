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
                Precio = dto.Precio ?? 0,
                Titulo = dto.Titulo,
                Duracion = dto.Duracion ?? 0,
                Agno = dto.Agno ?? 0,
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
        public static Genero ToOriginal(this GeneroDTO dto)
        {
            return new()
            {
               IdGenero = dto.IdGenero,
               NombreGenero = dto.NombreGenero

            };
        }

        public static GeneroDTO ToDto(this Genero original)
        {
            return new()
            {
                IdGenero= original.IdGenero,
                NombreGenero= original.NombreGenero

            };
        }
        public static Cliente ToOriginal(this ClienteDTO dto)
        {
            return new()
            {
                IdCliente = dto.IdCliente,
                Nombre = dto.Nombre,
                Apellido1 = dto.Apellido1,
                Apellido2 = dto.Apellido2,
                Correo = dto.Correo,
                Telefeno = dto.Telefeno,
                Password = dto.Password
                

            };
        }

        public static ClienteDTO ToDto(this Cliente original)
        {
            return new()
            {
                IdCliente= original.IdCliente,
                Nombre= original.Nombre,
                Apellido1= original.Apellido1,
                Apellido2= original.Apellido2,
                Correo= original.Correo,
                Telefeno= original.Telefeno,
                Password= original.Password

            };
        }

        public static Pedido ToOriginal(this PedidoDTO dto)
        {
            return new()
            {
                IdPedido= dto.IdPedido,
                FechaPedido= dto.FechaPedido ?? DateTime.MinValue,
                Total= dto.Total ?? 0,
                Descripcion= dto.Descripcion,
                IdCliente= dto.IdCliente


            };
        }

        public static PedidoDTO ToDto(this Pedido original)
        {
            return new()
            {
                IdPedido= original.IdPedido,
                FechaPedido=original.FechaPedido,
                Total= original.Total,
                Descripcion= original.Descripcion,
                IdCliente= original.IdCliente

            };
        }

        public static Direccion ToOriginal(this DireccionDTO dto)
        {
            return new()
            {
                IdDireccion= dto.IdDireccion,
                Ciudad = dto.Ciudad,
                Region = dto.Region,
                Pais = dto.Pais,
                CodigoPostal= dto.CodigoPostal
                


            };
        }

        public static DireccionDTO ToDto(this Direccion original)
        {
            return new()
            {
                IdDireccion = original.IdDireccion,
                Ciudad= original.Ciudad,
                Pais= original.Pais,
                Region= original.Region,
                CodigoPostal = original.CodigoPostal
            };
        }
    }
}



