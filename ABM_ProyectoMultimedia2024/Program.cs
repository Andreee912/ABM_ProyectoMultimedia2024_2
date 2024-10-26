using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using ABM_ProyectoMultimedia2024.Services.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IPelicula, PeliculaRepository>();
builder.Services.AddScoped<IDirector, DirectorRepository>();
builder.Services.AddScoped<IActor, ActorRepository>();
builder.Services.AddScoped<IGenero, GeneroRepository>();
builder.Services.AddScoped<IDetalleActor, DetalleActorRepository>();
builder.Services.AddScoped<IDetalleDirector, DetalleDirectorRepository>();
builder.Services.AddScoped<IDetalleGenero, DetalleGeneroRepository>();
builder.Services.AddScoped<IDetallePedidos, DetallePedidoRepository>();
builder.Services.AddScoped<IPedido, PedidoRepository>();
builder.Services.AddScoped<ICliente, ClienteRepository>();
builder.Services.AddScoped<IDireccion, DireccionRepository>();

builder.Services.AddDbContext<SuperCineContext>(
    options =>
    {
        //options => options.UseLazyLoadingProxies().UseSqlServer(Configuration.GetConnectionString("DefaultConnection"))
        options.UseSqlServer(builder.Configuration.GetConnectionString("BD"));

    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
