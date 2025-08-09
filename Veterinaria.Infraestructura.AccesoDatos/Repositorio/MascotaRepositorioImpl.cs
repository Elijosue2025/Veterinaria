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
    public class MascotasRepositorioImpl : RepositorioImpl<Mascotas>, IMascotasRepositorio
    {
        private readonly VeterinariaJosueContext _veterinariaContext;

        public MascotasRepositorioImpl(VeterinariaJosueContext dBContext) : base(dBContext)
        {
            _veterinariaContext = dBContext;
        }

        // MÉTODOS CRUD BÁSICOS
        public async Task MascotasAddAsync(Mascotas entidad)
        {
            try
            {
                await _veterinariaContext.Mascotas.AddAsync(entidad);
                await _veterinariaContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear mascota", ex);
            }
        }

        public async Task<IEnumerable<Mascotas>> MascotasGetAllAsync()
        {
            try
            {
                return await _veterinariaContext.Mascotas.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar mascotas", ex);
            }
        }

        public async Task<Mascotas> MascotasGetByIdAsync(int pk_mascota)
        {
            try
            {
                return await _veterinariaContext.Mascotas.FindAsync(pk_mascota);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener mascota con ID {pk_mascota}", ex);
            }
        }

        public async Task MascotasUpdateAsync(Mascotas entidad)
        {
            try
            {
                var mascotaExistente = await _veterinariaContext.Mascotas.FindAsync(entidad.pk_mascota);

                if (mascotaExistente == null)
                    throw new Exception("Mascota no encontrada.");

                // Actualizar los campos según la estructura real de Mascotas
                mascotaExistente.ma_nombre = entidad.ma_nombre;
                mascotaExistente.ma_especie = entidad.ma_especie;
                mascotaExistente.ma_raza = entidad.ma_raza;
                mascotaExistente.ma_fechaNacimiento = entidad.ma_fechaNacimiento;
                mascotaExistente.ma_peso = entidad.ma_peso;
                mascotaExistente.ma_color = entidad.ma_color;
                mascotaExistente.ma_genero = entidad.ma_genero;
                mascotaExistente.fk_duenio = entidad.fk_duenio;
                mascotaExistente.ma_fechaRegistro = entidad.ma_fechaRegistro;
                mascotaExistente.ma_estado = entidad.ma_estado;

                await _veterinariaContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar mascota", ex);
            }
        }

        public async Task MascotasDeleteAsync(int pk_mascota)
        {
            try
            {
                var mascota = await _veterinariaContext.Mascotas.FindAsync(pk_mascota);
                if (mascota != null)
                {
                    _veterinariaContext.Mascotas.Remove(mascota);
                    await _veterinariaContext.SaveChangesAsync();
                }
                else
                {
                    throw new Exception("Mascota no encontrada.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar mascota", ex);
            }
        }

        public async Task<List<Mascotas>> BuscarMascotasPorCriterio(string criterio, string busqueda)
        {
            try
            {
                List<Mascotas> listaMascotas = new List<Mascotas>();

                // Convertir criterio a minúsculas para hacer la comparación case-insensitive
                string criterioLower = criterio?.ToLower();

                switch (criterioLower)
                {
                    case "nombre":
                    case "nombremascota":
                        listaMascotas = await _veterinariaContext.Mascotas
                            .Where(m => m.ma_nombre != null && m.ma_nombre.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "especie":
                        listaMascotas = await _veterinariaContext.Mascotas
                            .Where(m => m.ma_especie != null && m.ma_especie.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "raza":
                        listaMascotas = await _veterinariaContext.Mascotas
                            .Where(m => m.ma_raza != null && m.ma_raza.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "color":
                        listaMascotas = await _veterinariaContext.Mascotas
                            .Where(m => m.ma_color != null && m.ma_color.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "genero":
                    case "sexo":
                        listaMascotas = await _veterinariaContext.Mascotas
                            .Where(m => m.ma_genero != null && m.ma_genero.Contains(busqueda))
                            .ToListAsync();
                        break;

                    case "duenio":
                    case "fkduenio":
                        if (int.TryParse(busqueda, out int duenioId))
                        {
                            listaMascotas = await _veterinariaContext.Mascotas
                                .Where(m => m.fk_duenio == duenioId)
                                .ToListAsync();
                        }
                        break;

                    case "peso":
                        if (decimal.TryParse(busqueda, out decimal peso))
                        {
                            listaMascotas = await _veterinariaContext.Mascotas
                                .Where(m => m.ma_peso == peso)
                                .ToListAsync();
                        }
                        break;

                    case "id":
                    case "mascotaid":
                    case "pkmascota":
                        if (int.TryParse(busqueda, out int mascotaId))
                        {
                            listaMascotas = await _veterinariaContext.Mascotas
                                .Where(m => m.pk_mascota == mascotaId)
                                .ToListAsync();
                        }
                        break;

                    case "estado":
                        if (bool.TryParse(busqueda, out bool estadoActivo))
                        {
                            listaMascotas = await _veterinariaContext.Mascotas
                                .Where(m => m.ma_estado == estadoActivo)
                                .ToListAsync();
                        }
                        break;

                   

                    case "fecha":
                    case "fecharegistro":
                        if (DateTime.TryParse(busqueda, out DateTime fechaBusqueda))
                        {
                            listaMascotas = await _veterinariaContext.Mascotas
                                .Where(m => m.ma_fechaRegistro.HasValue && m.ma_fechaRegistro.Value.Date == fechaBusqueda.Date)
                                .ToListAsync();
                        }
                        break;

                    default:
                        // Si no se especifica criterio válido, devolver todas las mascotas activas
                        listaMascotas = await _veterinariaContext.Mascotas
                            .Where(m => m.ma_estado == true)
                            .ToListAsync();
                        break;
                }

                return listaMascotas;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener mascotas por parámetro: " + ex.Message, ex);
            }
        }

        public async Task<bool> CambiarEstadoMascota(int pk_mascota, bool nuevoEstado)
        {
            try
            {
                var mascota = await _veterinariaContext.Mascotas.FindAsync(pk_mascota);
                if (mascota != null)
                {
                    mascota.ma_estado = nuevoEstado;
                    await _veterinariaContext.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cambiar estado de la mascota", ex);
            }
        }

        public async Task<List<Mascotas>> ObtenerMascotasPorDuenio(int fk_duenio)
        {
            try
            {
                return await _veterinariaContext.Mascotas
                    .Where(m => m.fk_duenio == fk_duenio)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener mascotas por dueño", ex);
            }
        }

        public async Task<List<Mascotas>> ObtenerMascotasPorEspecie(string especie)
        {
            try
            {
                return await _veterinariaContext.Mascotas
                    .Where(m => m.ma_especie != null && m.ma_especie.Contains(especie))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener mascotas por especie", ex);
            }
        }

        public async Task<List<Mascotas>> ObtenerMascotasPorRaza(string raza)
        {
            try
            {
                return await _veterinariaContext.Mascotas
                    .Where(m => m.ma_raza != null && m.ma_raza.Contains(raza))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener mascotas por raza", ex);
            }
        }

        // MÉTODO OBSOLETO - MANTENER POR COMPATIBILIDAD
        public Task ObtenerPorIdAsync(int pk_mascota)
        {
            // Este método se mantiene para compatibilidad pero se recomienda usar MascotasGetByIdAsync
            return Task.FromResult(MascotasGetByIdAsync(pk_mascota));
        }
    }
}