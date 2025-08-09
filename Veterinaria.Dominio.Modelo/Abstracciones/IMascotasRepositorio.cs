using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Infraestructura.AccesoDatos;

namespace Veterinaria.Dominio.Modelo.Abstracciones
{
    public interface IMascotasRepositorio
    {
        Task MascotasAddAsync(Mascotas entidad);
        Task MascotasDeleteAsync(int entidad);
        Task<IEnumerable<Mascotas>> MascotasGetAllAsync();
        Task<Mascotas> MascotasGetByIdAsync(int id);
        Task MascotasUpdateAsync(Mascotas entidad);
        Task ObtenerPorIdAsync(int pk_mascota);

        // NUEVOS MÉTODOS ADICIONALES
        Task<List<Mascotas>> BuscarMascotasPorCriterio(string criterio, string busqueda);
        Task<bool> CambiarEstadoMascota(int pk_mascota, bool nuevoEstado);
        Task<List<Mascotas>> ObtenerMascotasPorDuenio(int fk_duenio);
        Task<List<Mascotas>> ObtenerMascotasPorEspecie(string especie);
        Task<List<Mascotas>> ObtenerMascotasPorRaza(string raza);

    }
}
