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
    public class DuenioServicioImpl : IDuenioServicio
    {
        private IDuenioRepositorio _duenioRepositorio;
        private readonly VeterinariaJosueContext _dBContext;

        public DuenioServicioImpl(VeterinariaJosueContext dBContext)
        {
            _dBContext = dBContext;
            _duenioRepositorio = new DuenioRepositorioImpl(_dBContext);
        }

        public async Task DuenioAddAsync(Duenio entidad)
        {
            await _duenioRepositorio.DuenioAddAsync(entidad);
        }

        public async Task DuenioDeleteAsync(int entidad)
        {
            await _duenioRepositorio.DuenioDeleteAsync(entidad);
        }

        public async Task<IEnumerable<Duenio>> DuenioGetAllAsync()
        {
            var duenios = await _duenioRepositorio.DuenioGetAllAsync();
            return duenios;
        }

        public Task<Duenio> DuenioGetByIdAsync(int id)
        {
            return _duenioRepositorio.DuenioGetByIdAsync(id);
        }

        public async Task DuenioUpdateAsync(Duenio entidad)
        {
            await _duenioRepositorio.DuenioUpdateAsync(entidad);
        }

        public async Task<bool> CambiarEstadoDuenio(int pk_duenio, bool nuevoEstado)
        {
            return await _duenioRepositorio.CambiarEstadoDuenio(pk_duenio, nuevoEstado);
        }

        public Task<List<Duenio>> BuscarDueniosPorCriterio(string criterio, string busqueda)
        {
            return _duenioRepositorio.BuscarDueniosPorCriterio(criterio, busqueda);
        }
    }
}
