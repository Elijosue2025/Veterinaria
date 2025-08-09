using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Aplicacion.Servicio;
using Veterinaria.Dominio.Modelo.Abstracciones;
using Veterinaria.Infraestructura.AccesoDatos;
using Veterinaria.Infraestructura.AccesoDatos.Repositorio;

namespace Veterinaria.Aplicacion.ServicioImpl
{
    public class CitasServicioImplcs :ICitasServicio
    {

        private ICitasRepositorio _citaRepositorio;
        private readonly VeterinariaJosueContext _dBContext;

        public CitasServicioImplcs(VeterinariaJosueContext dBContext)
        {
            _dBContext = dBContext;
            _citaRepositorio = new CitaRepositorioImpl(_dBContext);
        }

        // MÉTODOS CRUD BÁSICOS
        public async Task<bool> CrearCitaAsync(Cita cita)
        {
            try
            {
                // Validar reglas de negocio antes de crear
                if (!await ValidarReglasNegocioAsync(cita))
                    return false;

                // Establecer valores por defecto
                cita.ci_fechaCreacion = DateTime.Now;
                cita.ci_estado = true;

                if (string.IsNullOrEmpty(cita.ci_estadoCita))
                    cita.ci_estadoCita = "Programada";

                await _citaRepositorio.CitaAddAsync(cita);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el servicio al crear cita: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<Cita>> ObtenerTodasLasCitasAsync()
        {
            try
            {
                return await _citaRepositorio.CitaGetAllAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el servicio al obtener todas las citas: " + ex.Message, ex);
            }
        }

        public async Task<Cita> ObtenerCitaPorIdAsync(int pk_cita)
        {
            try
            {
                if (pk_cita <= 0)
                    throw new ArgumentException("El ID de la cita debe ser mayor a 0");

                return await _citaRepositorio.CitaGetByIdAsync(pk_cita);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al obtener cita con ID {pk_cita}: " + ex.Message, ex);
            }
        }

        public async Task<bool> ActualizarCitaAsync(Cita cita)
        {
            try
            {
                if (cita == null || cita.pk_cita <= 0)
                    return false;

                // Validar reglas de negocio antes de actualizar
                if (!await ValidarReglasNegocioAsync(cita, true))
                    return false;

                await _citaRepositorio.CitaUpdateAsync(cita);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el servicio al actualizar cita: " + ex.Message, ex);
            }
        }

        public async Task<bool> EliminarCitaAsync(int pk_cita)
        {
            try
            {
                if (pk_cita <= 0)
                    return false;

                // Verificar que la cita existe antes de eliminar
                var citaExistente = await _citaRepositorio.CitaGetByIdAsync(pk_cita);
                if (citaExistente == null)
                    return false;

                await _citaRepositorio.CitaDeleteAsync(pk_cita);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al eliminar cita con ID {pk_cita}: " + ex.Message, ex);
            }
        }

        // MÉTODOS DE BÚSQUEDA Y VALIDACIÓN
        public async Task<List<Cita>> BuscarCitasPorCriterioAsync(string criterio, string busqueda)
        {
            try
            {
                if (string.IsNullOrEmpty(criterio) || string.IsNullOrEmpty(busqueda))
                    return new List<Cita>();

                return await _citaRepositorio.BuscarCitasPorCriterio(criterio, busqueda);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al buscar citas por criterio {criterio}: " + ex.Message, ex);
            }
        }

        public async Task<bool> CambiarEstadoCitaAsync(int pk_cita, bool nuevoEstado)
        {
            try
            {
                return await _citaRepositorio.CambiarEstadoCita(pk_cita, nuevoEstado);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al cambiar estado de cita {pk_cita}: " + ex.Message, ex);
            }
        }

        public async Task<bool> ValidarCitaAsync(Cita cita)
        {
            try
            {
                if (cita == null)
                    return false;

                // Validaciones básicas
                if (cita.fk_mascota <= 0)
                    return false;

                if (string.IsNullOrEmpty(cita.ci_motivo) || cita.ci_motivo.Length > 200)
                    return false;

                if (!string.IsNullOrEmpty(cita.ci_observaciones) && cita.ci_observaciones.Length > 500)
                    return false;

                if (string.IsNullOrEmpty(cita.ci_estadoCita))
                    return false;

                var estadosValidos = new[] { "Programada", "Completada", "Cancelada" };
                if (!estadosValidos.Contains(cita.ci_estadoCita))
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el servicio al validar cita: " + ex.Message, ex);
            }
        }

        public async Task<bool> ValidarDisponibilidadCitaAsync(int fk_mascota, DateTime fechaCita)
        {
            try
            {
                return !(await _citaRepositorio.ExisteCitaEnFecha(fk_mascota, fechaCita));
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al validar disponibilidad para mascota {fk_mascota}: " + ex.Message, ex);
            }
        }

        public async Task<bool> ValidarReglasNegocioAsync(Cita cita, bool esActualizacion = false)
        {
            try
            {
                // Validación básica de la cita
                if (!await ValidarCitaAsync(cita))
                    return false;

                // Regla 1: No se puede registrar una cita para una fecha pasada
                if (cita.ci_fechaCita.Date < DateTime.Now.Date)
                    throw new ArgumentException("No se puede registrar una cita para una fecha pasada");

                // Regla 2: No se puede registrar varias citas de la misma mascota para la misma fecha
                if (!esActualizacion)
                {
                    if (await _citaRepositorio.ExisteCitaEnFecha(cita.fk_mascota, cita.ci_fechaCita))
                        throw new ArgumentException("Ya existe una cita para esta mascota en la fecha seleccionada");
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en validación de reglas de negocio: " + ex.Message, ex);
            }
        }

        // MÉTODOS ESPECÍFICOS PARA CITAS
        public async Task<List<Cita>> ObtenerCitasPorMascotaAsync(int fk_mascota)
        {
            try
            {
                if (fk_mascota <= 0)
                    return new List<Cita>();

                return await _citaRepositorio.ObtenerCitasPorMascota(fk_mascota);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al obtener citas de mascota {fk_mascota}: " + ex.Message, ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasPorFechaAsync(DateTime fecha)
        {
            try
            {
                return await _citaRepositorio.ObtenerCitasPorFecha(fecha);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al obtener citas de fecha {fecha:yyyy-MM-dd}: " + ex.Message, ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasPorEstadoAsync(string estadoCita)
        {
            try
            {
                if (string.IsNullOrEmpty(estadoCita))
                    return new List<Cita>();

                return await _citaRepositorio.ObtenerCitasPorEstado(estadoCita);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al obtener citas con estado {estadoCita}: " + ex.Message, ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                if (fechaInicio > fechaFin)
                    throw new ArgumentException("La fecha de inicio no puede ser mayor a la fecha de fin");

                return await _citaRepositorio.ObtenerCitasPorRangoFechas(fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al obtener citas por rango de fechas: " + ex.Message, ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasCompletasAsync()
        {
            try
            {
                return await _citaRepositorio.ObtenerCitasCompletas();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el servicio al obtener citas completas: " + ex.Message, ex);
            }
        }

        public async Task<int> ContarCitasPorEstadoAsync(string estadoCita)
        {
            try
            {
                if (string.IsNullOrEmpty(estadoCita))
                    return 0;

                return await _citaRepositorio.ContarCitasPorEstado(estadoCita);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al contar citas con estado {estadoCita}: " + ex.Message, ex);
            }
        }

        public async Task<bool> ActualizarEstadoCitaAsync(int pk_cita, string nuevoEstado)
        {
            try
            {
                if (pk_cita <= 0 || string.IsNullOrEmpty(nuevoEstado))
                    return false;

                var estadosValidos = new[] { "Programada", "Completada", "Cancelada" };
                if (!estadosValidos.Contains(nuevoEstado))
                    return false;

                return await _citaRepositorio.ActualizarEstadoCita(pk_cita, nuevoEstado);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al actualizar estado de cita {pk_cita}: " + ex.Message, ex);
            }
        }

        // MÉTODOS DE ESTADÍSTICAS Y REPORTES
        public async Task<Dictionary<string, int>> ObtenerEstadisticasCitasAsync()
        {
            try
            {
                var estadisticas = new Dictionary<string, int>();

                estadisticas["Programadas"] = await _citaRepositorio.ContarCitasPorEstado("Programada");
                estadisticas["Completadas"] = await _citaRepositorio.ContarCitasPorEstado("Completada");
                estadisticas["Canceladas"] = await _citaRepositorio.ContarCitasPorEstado("Cancelada");
                estadisticas["Total"] = estadisticas.Values.Sum();

                return estadisticas;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el servicio al obtener estadísticas de citas: " + ex.Message, ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasProximasAsync(int dias = 7)
        {
            try
            {
                var fechaInicio = DateTime.Now.Date;
                var fechaFin = fechaInicio.AddDays(dias);

                return await _citaRepositorio.ObtenerCitasPorRangoFechas(fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al obtener citas próximas ({dias} días): " + ex.Message, ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasVencidasAsync()
        {
            try
            {
                var citasProgramadas = await _citaRepositorio.ObtenerCitasPorEstado("Programada");
                var fechaActual = DateTime.Now;

                return citasProgramadas.Where(c => c.ci_fechaCita < fechaActual).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el servicio al obtener citas vencidas: " + ex.Message, ex);
            }
        }

        public async Task<bool> CompletarCitaAsync(int pk_cita, string observacionesFinal)
        {
            try
            {
                var cita = await _citaRepositorio.CitaGetByIdAsync(pk_cita);
                if (cita == null || cita.ci_estadoCita != "Programada")
                    return false;

                cita.ci_estadoCita = "Completada";
                if (!string.IsNullOrEmpty(observacionesFinal))
                {
                    cita.ci_observaciones = string.IsNullOrEmpty(cita.ci_observaciones)
                        ? observacionesFinal
                        : cita.ci_observaciones + " | " + observacionesFinal;
                }

                await _citaRepositorio.CitaUpdateAsync(cita);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al completar cita {pk_cita}: " + ex.Message, ex);
            }
        }

        public async Task<bool> CancelarCitaAsync(int pk_cita, string motivoCancelacion)
        {
            try
            {
                var cita = await _citaRepositorio.CitaGetByIdAsync(pk_cita);
                if (cita == null || cita.ci_estadoCita != "Programada")
                    return false;

                cita.ci_estadoCita = "Cancelada";
                if (!string.IsNullOrEmpty(motivoCancelacion))
                {
                    cita.ci_observaciones = string.IsNullOrEmpty(cita.ci_observaciones)
                        ? "CANCELADA: " + motivoCancelacion
                        : cita.ci_observaciones + " | CANCELADA: " + motivoCancelacion;
                }

                await _citaRepositorio.CitaUpdateAsync(cita);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el servicio al cancelar cita {pk_cita}: " + ex.Message, ex);
            }
        }
    }
}

