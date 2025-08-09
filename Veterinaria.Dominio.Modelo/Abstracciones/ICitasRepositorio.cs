using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Infraestructura.AccesoDatos;

namespace Veterinaria.Dominio.Modelo.Abstracciones
{
    public interface ICitasRepositorio
    {
        // MÉTODOS CRUD BÁSICOS
        Task CitaAddAsync(Cita entidad);
        Task<IEnumerable<Cita>> CitaGetAllAsync();
        Task<Cita> CitaGetByIdAsync(int pk_cita);
        Task CitaUpdateAsync(Cita entidad);
        Task CitaDeleteAsync(int pk_cita);

        // MÉTODOS DE BÚSQUEDA
        Task<List<Cita>> BuscarCitasPorCriterio(string criterio, string busqueda);
        Task<bool> CambiarEstadoCita(int pk_cita, bool nuevoEstado);

        // MÉTODOS ESPECÍFICOS PARA CITAS
        Task<List<Cita>> ObtenerCitasPorMascota(int fk_mascota);
        Task<List<Cita>> ObtenerCitasPorFecha(DateTime fecha);
        Task<List<Cita>> ObtenerCitasPorEstado(string estadoCita);
        Task<List<Cita>> ObtenerCitasPorRangoFechas(DateTime fechaInicio, DateTime fechaFin);
        Task<bool> ExisteCitaEnFecha(int fk_mascota, DateTime fecha);
        Task<bool> ValidarFechaFutura(DateTime fechaCita);
        Task<List<Cita>> ObtenerCitasCompletas();
        Task<int> ContarCitasPorEstado(string estadoCita);
        Task<bool> ActualizarEstadoCita(int pk_cita, string nuevoEstado);

        // MÉTODO OBSOLETO - MANTENER POR COMPATIBILIDAD
        Task ObtenerPorIdAsync(int pk_cita);
    }
}
