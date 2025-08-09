

using Microsoft.EntityFrameworkCore;
using Veterinaria.Aplicacion.Servicio;
using Veterinaria.Aplicacion.ServicioImpl;
using Veterinaria.Infraestructura.AccesoDatos;
using Veterinaria.Infraestructura.AccesoDatos.Repositorio;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        /*
  * 1 lee el archivo deconfiguracion  de la db
  */
        var coneccionDB = builder.Configuration.GetConnectionString("ConexionDB");
        // coneccion dbcontext  almacenada
        builder.Services.AddDbContext<VeterinariaJosueContext>(options => options.UseSqlServer(coneccionDB), ServiceLifetime.Scoped);

        builder.Services.AddScoped<IDuenioServicio, DuenioServicioImpl>();

        builder.Services.AddScoped<IMascotasServicio, MascotasServicioImpl>();

        builder.Services.AddScoped<ICitasServicio, CitasServicioImplcs>();



        //   builder.Services.AddScoped<IEmpleadoServicio, EmpleadoServicioImpl>();

        var app = builder.Build();





        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}

