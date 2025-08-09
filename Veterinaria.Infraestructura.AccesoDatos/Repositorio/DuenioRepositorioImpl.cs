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
    public class DuenioRepositorioImpl : RepositorioImpl<Duenio>, IDuenioRepositorio
    {
        private readonly VeterinariaJosueContext _veterinariaContext;

        public DuenioRepositorioImpl(VeterinariaJosueContext dBContext) : base(dBContext)
        {
            _veterinariaContext = dBContext;
        }

        // MÉTODOS CRUD BÁSICOS
        public async Task DuenioAddAsync(Duenio entidad)
        {
            try
            {
                await _veterinariaContext.Duenio.AddAsync(entidad);
                await _veterinariaContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear dueño", ex);
            }
        }

        public async Task<IEnumerable<Duenio>> DuenioGetAllAsync()
        {
            try
            {
                return await _veterinariaContext.Duenio.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar dueños", ex);
            }
        }

        public async Task<Duenio> DuenioGetByIdAsync(int pk_duenio)
        {
            try
            {
                return await _veterinariaContext.Duenio.FindAsync(pk_duenio);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener dueño con ID {pk_duenio}", ex);
            }
        }

        public async Task DuenioUpdateAsync(Duenio entidad)
        {
            try
            {
                var duenioExistente = await _veterinariaContext.Duenio.FindAsync(entidad.pk_duenio);

                if (duenioExistente == null)
                    throw new Exception("Dueño no encontrado.");

                // Actualizar los campos según la estructura real de Duenio
                duenioExistente.d_nombre = entidad.d_nombre;
                duenioExistente.d_apellido = entidad.d_apellido;
                duenioExistente.d_telefono = entidad.d_telefono;
                duenioExistente.d_email = entidad.d_email;
                duenioExistente.d_direccion = entidad.d_direccion;
                duenioExistente.d_fechaRegistro = entidad.d_fechaRegistro;
                duenioExistente.d_estado = entidad.d_estado;

                await _veterinariaContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar dueño", ex);
            }
        }

        public async Task DuenioDeleteAsync(int pk_duenio)
        {
            try
            {
                var duenio = await _veterinariaContext.Duenio.FindAsync(pk_duenio);
                if (duenio != null)
                {
                    _veterinariaContext.Duenio.Remove(duenio);
                    await _veterinariaContext.SaveChangesAsync();
                }
                else
                {
                    throw new Exception("Dueño no encontrado.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar dueño", ex);
            }
        }

        public async Task<List<Duenio>> BuscarDueniosPorCriterio(string criterio, string busqueda)
        {
            try
            {
                List<Duenio> listaDuenios = new List<Duenio>();

                // Convertir criterio a minúsculas para hacer la comparación case-insensitive
                string criterioLower = criterio?.ToLower();

                switch (criterioLower)
                {
                    case "nombre":
                    case "nombreduenio":
                        listaDuenios = await _veterinariaContext.Duenio
                            .Where(d => d.d_nombre != null && d.d_nombre.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "apellido":
                    case "apellidoduenio":
                        listaDuenios = await _veterinariaContext.Duenio
                            .Where(d => d.d_apellido != null && d.d_apellido.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "telefono":
                        listaDuenios = await _veterinariaContext.Duenio
                            .Where(d => d.d_telefono != null && d.d_telefono.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "email":
                    case "correo":
                        listaDuenios = await _veterinariaContext.Duenio
                            .Where(d => d.d_email != null && d.d_email.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "direccion":
                        listaDuenios = await _veterinariaContext.Duenio
                            .Where(d => d.d_direccion != null && d.d_direccion.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "id":
                    case "duenioid":
                    case "pkduenio":
                        // Para búsqueda por ID, intentar convertir la búsqueda a entero
                        if (int.TryParse(busqueda, out int duenioId))
                        {
                            listaDuenios = await _veterinariaContext.Duenio
                                .Where(d => d.pk_duenio == duenioId)
                                .ToListAsync();
                        }
                        break;

                    case "estado":
                        // Para búsqueda por estado activo (true o false)
                        if (bool.TryParse(busqueda, out bool estadoActivo))
                        {
                            listaDuenios = await _veterinariaContext.Duenio
                                .Where(d => d.d_estado == estadoActivo)
                                .ToListAsync();
                        }
                        break;

                    case "fecha":
                    case "fecharegistro":
                        // Para búsqueda por fecha de registro
                        if (DateTime.TryParse(busqueda, out DateTime fechaBusqueda))
                        {
                            listaDuenios = await _veterinariaContext.Duenio
                                .Where(d => d.d_fechaRegistro.HasValue && d.d_fechaRegistro.Value.Date == fechaBusqueda.Date)
                                .ToListAsync();
                        }
                        break;

                    default:
                        // Si no se especifica criterio válido, devolver todos los dueños activos
                        listaDuenios = await _veterinariaContext.Duenio
                            .Where(d => d.d_estado == true)
                            .ToListAsync();
                        break;
                }

                return listaDuenios;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener dueños por parámetro: " + ex.Message, ex);
            }
        }

        public async Task<bool> CambiarEstadoDuenio(int pk_duenio, bool nuevoEstado)
        {
            try
            {
                var duenio = await _veterinariaContext.Duenio.FindAsync(pk_duenio);
                if (duenio != null)
                {
                    duenio.d_estado = nuevoEstado;
                    await _veterinariaContext.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cambiar estado del dueño", ex);
            }
        }

        // MÉTODO OBSOLETO - MANTENER POR COMPATIBILIDAD
        public Task ObtenerPorIdAsync(int pk_duenio)
        {
            // Este método se mantiene para compatibilidad pero se recomienda usar DuenioGetByIdAsync
            return Task.FromResult(DuenioGetByIdAsync(pk_duenio));
        }
    }
}