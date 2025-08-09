using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Infraestructura.AccesoDatos;

namespace Veterinaria.Aplicacion.Servicio
{
    public interface IMascotasServicio
    {
        [OperationContract]
        Task MascotasAddAsync(Mascotas entidad); // Método para insertar

        [OperationContract]
        Task MascotasUpdateAsync(Mascotas entidad); // Método para actualizar 

        [OperationContract]
        Task MascotasDeleteAsync(int entidad); // Método para eliminar

        [OperationContract]
        Task<IEnumerable<Mascotas>> MascotasGetAllAsync(); // Método lista de todos los registros (select * from)

        [OperationContract]
        Task<Mascotas> MascotasGetByIdAsync(int id); // Método para buscar un registro por id (select * from where id = @id)

        [OperationContract]
        Task<bool> CambiarEstadoMascota(int pk_mascota, bool nuevoEstado);

        [OperationContract]
        Task<List<Mascotas>> BuscarMascotasPorCriterio(string criterio, string busqueda);

        [OperationContract]
        Task<List<Mascotas>> ObtenerMascotasPorDuenio(int fk_duenio);

        [OperationContract]
        Task<List<Mascotas>> ObtenerMascotasPorEspecie(string especie);

        [OperationContract]
        Task<List<Mascotas>> ObtenerMascotasPorRaza(string raza);
    }
}
