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
   
        public class MascotasServicioImpl : IMascotasServicio
        {
            private IMascotasRepositorio _mascotasRepositorio;
            private readonly VeterinariaJosueContext _dBContext;

            public MascotasServicioImpl(VeterinariaJosueContext dBContext)
            {
                _dBContext = dBContext;
                _mascotasRepositorio = new MascotasRepositorioImpl(_dBContext);
            }

            public async Task MascotasAddAsync(Mascotas entidad)
            {
                await _mascotasRepositorio.MascotasAddAsync(entidad);
            }

            public async Task MascotasDeleteAsync(int entidad)
            {
                await _mascotasRepositorio.MascotasDeleteAsync(entidad);
            }

            public async Task<IEnumerable<Mascotas>> MascotasGetAllAsync()
            {
                var mascotas = await _mascotasRepositorio.MascotasGetAllAsync();
                return mascotas;
            }

            public Task<Mascotas> MascotasGetByIdAsync(int id)
            {
                return _mascotasRepositorio.MascotasGetByIdAsync(id);
            }

            public async Task MascotasUpdateAsync(Mascotas entidad)
            {
                await _mascotasRepositorio.MascotasUpdateAsync(entidad);
            }

            public async Task<bool> CambiarEstadoMascota(int pk_mascota, bool nuevoEstado)
            {
                return await _mascotasRepositorio.CambiarEstadoMascota(pk_mascota, nuevoEstado);
            }

            public Task<List<Mascotas>> BuscarMascotasPorCriterio(string criterio, string busqueda)
            {
                return _mascotasRepositorio.BuscarMascotasPorCriterio(criterio, busqueda);
            }

            public async Task<List<Mascotas>> ObtenerMascotasPorDuenio(int fk_duenio)
            {
                return await _mascotasRepositorio.ObtenerMascotasPorDuenio(fk_duenio);
            }

            public async Task<List<Mascotas>> ObtenerMascotasPorEspecie(string especie)
            {
                return await _mascotasRepositorio.ObtenerMascotasPorEspecie(especie);
            }

            public async Task<List<Mascotas>> ObtenerMascotasPorRaza(string raza)
            {
                return await _mascotasRepositorio.ObtenerMascotasPorRaza(raza);
            }
        }
    
}
