using Microsoft.EntityFrameworkCore;
using Veterinaria.Aplicacion.Servicio;
using Veterinaria.Aplicacion.ServicioImpl;
using Veterinaria.Dominio.Modelo.Abstracciones;
using Veterinaria.Infraestructura.AccesoDatos;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();

        // Swagger/OpenAPI
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        /*
         * 1 lee el archivo de configuración de la db
         */
        var coneccionDB = builder.Configuration.GetConnectionString("ConexionDBVeterinaria");

        // Conexión y registro del DbContext
        builder.Services.AddDbContext<VeterinariaJosueContext>(
            options => options.UseSqlServer(coneccionDB),
            ServiceLifetime.Scoped
        );

        // Registro de servicios
        builder.Services.AddScoped<IDuenioServicio, DuenioServicioImpl>();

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
