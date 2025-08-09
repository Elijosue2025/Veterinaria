using Microsoft.EntityFrameworkCore;
using Veterinaria.Dominio.Modelo.Abstracciones;
using Veterinaria.Infraestructura.AccesoDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Veterinaria.Infraestructura.AccesoDatos.Repositorio
{
    public class CitaRepositorioImpl : RepositorioImpl<Cita>, ICitasRepositorio
    {
        private readonly VeterinariaJosueContext _veterinariaContext;

        public CitaRepositorioImpl(VeterinariaJosueContext dBContext) : base(dBContext)
        {
            _veterinariaContext = dBContext;
        }

        // MÉTODOS CRUD BÁSICOS
        public async Task CitaAddAsync(Cita entidad)
        {
            try
            {
                await _veterinariaContext.Cita.AddAsync(entidad);
                await _veterinariaContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear cita", ex);
            }
        }

        public async Task<IEnumerable<Cita>> CitaGetAllAsync()
        {
            try
            {
                return await _veterinariaContext.Cita
                    .Where(c => c.ci_estado == true)
                    .OrderByDescending(c => c.ci_fechaCita)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar citas", ex);
            }
        }

        public async Task<Cita> CitaGetByIdAsync(int pk_cita)
        {
            try
            {
                return await _veterinariaContext.Cita
                    .FirstOrDefaultAsync(c => c.pk_cita == pk_cita && c.ci_estado == true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cita con ID {pk_cita}", ex);
            }
        }

        public async Task CitaUpdateAsync(Cita entidad)
        {
            try
            {
                var citaExistente = await _veterinariaContext.Cita.FindAsync(entidad.pk_cita);

                if (citaExistente == null)
                    throw new Exception("Cita no encontrada.");

                // Actualizar los campos según la estructura real de Cita
                citaExistente.fk_mascota = entidad.fk_mascota;
                citaExistente.ci_fechaCita = entidad.ci_fechaCita;
                citaExistente.ci_motivo = entidad.ci_motivo;
                citaExistente.ci_observaciones = entidad.ci_observaciones;
                citaExistente.ci_estadoCita = entidad.ci_estadoCita;
                citaExistente.ci_fechaCreacion = entidad.ci_fechaCreacion;
                citaExistente.ci_estado = entidad.ci_estado;

                await _veterinariaContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar cita", ex);
            }
        }

        public async Task CitaDeleteAsync(int pk_cita)
        {
            try
            {
                var cita = await _veterinariaContext.Cita.FindAsync(pk_cita);
                if (cita != null)
                {
                    // Eliminación lógica (soft delete)
                    cita.ci_estado = false;
                    await _veterinariaContext.SaveChangesAsync();
                }
                else
                {
                    throw new Exception("Cita no encontrada.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar cita", ex);
            }
        }

        public async Task<List<Cita>> BuscarCitasPorCriterio(string criterio, string busqueda)
        {
            try
            {
                List<Cita> listaCitas = new List<Cita>();

                // Convertir criterio a minúsculas para hacer la comparación case-insensitive
                string criterioLower = criterio?.ToLower();

                switch (criterioLower)
                {
                    case "motivo":
                    case "motivocita":
                        listaCitas = await _veterinariaContext.Cita
                            .Where(c => c.ci_motivo != null && c.ci_motivo.Contains(busqueda) && c.ci_estado == true)
                            .OrderByDescending(c => c.ci_fechaCita)
                            .ToListAsync();
                        break;

                    case "observaciones":
                    case "observacion":
                        listaCitas = await _veterinariaContext.Cita
                            .Where(c => c.ci_observaciones != null && c.ci_observaciones.Contains(busqueda) && c.ci_estado == true)
                            .OrderByDescending(c => c.ci_fechaCita)
                            .ToListAsync();
                        break;

                    case "estado":
                    case "estadocita":
                        listaCitas = await _veterinariaContext.Cita
                            .Where(c => c.ci_estadoCita != null && c.ci_estadoCita.Contains(busqueda) && c.ci_estado == true)
                            .OrderByDescending(c => c.ci_fechaCita)
                            .ToListAsync();
                        break;

                    case "mascota":
                    case "mascotaid":
                    case "fkmascota":
                        // Para búsqueda por ID de mascota
                        if (int.TryParse(busqueda, out int mascotaId))
                        {
                            listaCitas = await _veterinariaContext.Cita
                                .Where(c => c.fk_mascota == mascotaId && c.ci_estado == true)
                                .OrderByDescending(c => c.ci_fechaCita)
                                .ToListAsync();
                        }
                        break;

                    case "id":
                    case "citaid":
                    case "pkcita":
                        // Para búsqueda por ID de cita
                        if (int.TryParse(busqueda, out int citaId))
                        {
                            listaCitas = await _veterinariaContext.Cita
                                .Where(c => c.pk_cita == citaId && c.ci_estado == true)
                                .ToListAsync();
                        }
                        break;

                    case "fecha":
                    case "fechacita":
                        // Para búsqueda por fecha de cita
                        if (DateTime.TryParse(busqueda, out DateTime fechaBusqueda))
                        {
                            listaCitas = await _veterinariaContext.Cita
                                .Where(c => c.ci_fechaCita.Date == fechaBusqueda.Date && c.ci_estado == true)
                                .OrderBy(c => c.ci_fechaCita)
                                .ToListAsync();
                        }
                        break;

                    case "fechacreacion":
                    case "fecharegistro":
                        // Para búsqueda por fecha de creación
                        if (DateTime.TryParse(busqueda, out DateTime fechaCreacionBusqueda))
                        {
                            listaCitas = await _veterinariaContext.Cita
                                .Where(c => c.ci_fechaCreacion.HasValue &&
                                           c.ci_fechaCreacion.Value.Date == fechaCreacionBusqueda.Date &&
                                           c.ci_estado == true)
                                .OrderByDescending(c => c.ci_fechaCita)
                                .ToListAsync();
                        }
                        break;

                    case "activo":
                    case "estadoactivo":
                        // Para búsqueda por estado activo (true o false)
                        if (bool.TryParse(busqueda, out bool estadoActivo))
                        {
                            listaCitas = await _veterinariaContext.Cita
                                .Where(c => c.ci_estado == estadoActivo)
                                .OrderByDescending(c => c.ci_fechaCita)
                                .ToListAsync();
                        }
                        break;

                    default:
                        // Si no se especifica criterio válido, devolver todas las citas activas
                        listaCitas = await _veterinariaContext.Cita
                            .Where(c => c.ci_estado == true)
                            .OrderByDescending(c => c.ci_fechaCita)
                            .ToListAsync();
                        break;
                }

                return listaCitas;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener citas por parámetro: " + ex.Message, ex);
            }
        }

        public async Task<bool> CambiarEstadoCita(int pk_cita, bool nuevoEstado)
        {
            try
            {
                var cita = await _veterinariaContext.Cita.FindAsync(pk_cita);
                if (cita != null)
                {
                    cita.ci_estado = nuevoEstado;
                    await _veterinariaContext.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cambiar estado de la cita", ex);
            }
        }

        // MÉTODOS ESPECÍFICOS PARA CITAS
        public async Task<List<Cita>> ObtenerCitasPorMascota(int fk_mascota)
        {
            try
            {
                return await _veterinariaContext.Cita
                    .Where(c => c.fk_mascota == fk_mascota && c.ci_estado == true)
                    .OrderByDescending(c => c.ci_fechaCita)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener citas de la mascota con ID {fk_mascota}", ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasPorFecha(DateTime fecha)
        {
            try
            {
                return await _veterinariaContext.Cita
                    .Where(c => c.ci_fechaCita.Date == fecha.Date && c.ci_estado == true)
                    .OrderBy(c => c.ci_fechaCita)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener citas para la fecha {fecha:yyyy-MM-dd}", ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasPorEstado(string estadoCita)
        {
            try
            {
                return await _veterinariaContext.Cita
                    .Where(c => c.ci_estadoCita == estadoCita && c.ci_estado == true)
                    .OrderByDescending(c => c.ci_fechaCita)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener citas con estado {estadoCita}", ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasPorRangoFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                return await _veterinariaContext.Cita
                    .Where(c => c.ci_fechaCita.Date >= fechaInicio.Date &&
                               c.ci_fechaCita.Date <= fechaFin.Date &&
                               c.ci_estado == true)
                    .OrderBy(c => c.ci_fechaCita)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener citas entre {fechaInicio:yyyy-MM-dd} y {fechaFin:yyyy-MM-dd}", ex);
            }
        }

        public async Task<bool> ExisteCitaEnFecha(int fk_mascota, DateTime fecha)
        {
            try
            {
                return await _veterinariaContext.Cita
                    .AnyAsync(c => c.fk_mascota == fk_mascota &&
                                  c.ci_fechaCita.Date == fecha.Date &&
                                  c.ci_estado == true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al verificar existencia de cita para mascota {fk_mascota} en fecha {fecha:yyyy-MM-dd}", ex);
            }
        }

        public async Task<bool> ValidarFechaFutura(DateTime fechaCita)
        {
            try
            {
                return fechaCita.Date >= DateTime.Now.Date;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al validar fecha futura", ex);
            }
        }

        public async Task<List<Cita>> ObtenerCitasCompletas()
        {
            try
            {
                return await _veterinariaContext.Cita
                    .Include(c => c.fk_mascotaNavigation)
                    .ThenInclude(m => m.fk_duenioNavigation)
                    .Where(c => c.ci_estado == true)
                    .OrderByDescending(c => c.ci_fechaCita)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener citas completas con información de mascota y dueño", ex);
            }
        }

        public async Task<int> ContarCitasPorEstado(string estadoCita)
        {
            try
            {
                return await _veterinariaContext.Cita
                    .CountAsync(c => c.ci_estadoCita == estadoCita && c.ci_estado == true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al contar citas con estado {estadoCita}", ex);
            }
        }

        public async Task<bool> ActualizarEstadoCita(int pk_cita, string nuevoEstado)
        {
            try
            {
                var cita = await _veterinariaContext.Cita.FindAsync(pk_cita);
                if (cita != null && cita.ci_estado == true)
                {
                    cita.ci_estadoCita = nuevoEstado;
                    await _veterinariaContext.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar estado de la cita {pk_cita} a {nuevoEstado}", ex);
            }
        }

        // MÉTODO OBSOLETO - MANTENER POR COMPATIBILIDAD
        public Task ObtenerPorIdAsync(int pk_cita)
        {
            // Este método se mantiene para compatibilidad pero se recomienda usar CitaGetByIdAsync
            return Task.FromResult(CitaGetByIdAsync(pk_cita));
        }
    }
}