using Microsoft.EntityFrameworkCore;
using Veterinaria.Aplicacion.ServicioImpl;
using Veterinaria.Dominio.Modelo.Abstracciones;
using Veterinaria.Infraestructura.AccesoDatos;
using Veterinaria.Aplicacion.Servicio;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
/*1 lee el archivo deconfiguracion  de la db
  */
var coneccionDB = builder.Configuration.GetConnectionString("ConexionDBVeterinaria");
// coneccion dbcontext  almacenada
builder.Services.AddDbContext<VeterinariaJosueContext>(options => options.UseSqlServer(coneccionDB), ServiceLifetime.Scoped);

builder.Services.AddScoped<IDuenioServicio, DuenioServicioImpl>();

var app = builder.Build();





// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
