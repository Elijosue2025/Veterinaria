using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Infraestructura.AccesoDatos;

namespace Veterinaria.Aplicacion.Servicio
{
    public interface ICitasServicio
    {
        // MÉTODOS CRUD BÁSICOS
        Task<bool> CrearCitaAsync(Cita cita);
        Task<IEnumerable<Cita>> ObtenerTodasLasCitasAsync();
        Task<Cita> ObtenerCitaPorIdAsync(int pk_cita);
        Task<bool> ActualizarCitaAsync(Cita cita);
        Task<bool> EliminarCitaAsync(int pk_cita);

        // MÉTODOS DE BÚSQUEDA Y VALIDACIÓN
        Task<List<Cita>> BuscarCitasPorCriterioAsync(string criterio, string busqueda);
        Task<bool> CambiarEstadoCitaAsync(int pk_cita, bool nuevoEstado);
        Task<bool> ValidarCitaAsync(Cita cita);
        Task<bool> ValidarDisponibilidadCitaAsync(int fk_mascota, DateTime fechaCita);
        Task<bool> ValidarReglasNegocioAsync(Cita cita, bool esActualizacion = false);

        // MÉTODOS ESPECÍFICOS PARA CITAS
        Task<List<Cita>> ObtenerCitasPorMascotaAsync(int fk_mascota);
        Task<List<Cita>> ObtenerCitasPorFechaAsync(DateTime fecha);
        Task<List<Cita>> ObtenerCitasPorEstadoAsync(string estadoCita);
        Task<List<Cita>> ObtenerCitasPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<List<Cita>> ObtenerCitasCompletasAsync();
        Task<int> ContarCitasPorEstadoAsync(string estadoCita);
        Task<bool> ActualizarEstadoCitaAsync(int pk_cita, string nuevoEstado);

        // MÉTODOS DE ESTADÍSTICAS Y REPORTES
        Task<Dictionary<string, int>> ObtenerEstadisticasCitasAsync();
        Task<List<Cita>> ObtenerCitasProximasAsync(int dias = 7);
        Task<List<Cita>> ObtenerCitasVencidasAsync();
        Task<bool> CompletarCitaAsync(int pk_cita, string observacionesFinal);
        Task<bool> CancelarCitaAsync(int pk_cita, string motivoCancelacion);

    }
}
