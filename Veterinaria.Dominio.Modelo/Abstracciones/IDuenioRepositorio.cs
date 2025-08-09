using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Infraestructura.AccesoDatos;

namespace Veterinaria.Dominio.Modelo.Abstracciones
{
    public interface IDuenioRepositorio
    {
        Task DuenioAddAsync(Duenio entidad);
        Task DuenioDeleteAsync(int entidad);
        Task<IEnumerable<Duenio>> DuenioGetAllAsync();
        Task<Duenio> DuenioGetByIdAsync(int id);
        Task DuenioUpdateAsync(Duenio entidad);
        Task ObtenerPorIdAsync(int pk_duenio);

        // NUEVOS MÉTODOS ADICIONALES
        Task<List<Duenio>> BuscarDueniosPorCriterio(string criterio, string busqueda);
        Task<bool> CambiarEstadoDuenio(int pk_duenio, bool nuevoEstado);
    }
}
