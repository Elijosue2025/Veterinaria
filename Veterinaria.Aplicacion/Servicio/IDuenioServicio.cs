using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Infraestructura.AccesoDatos;

namespace Veterinaria.Aplicacion.Servicio
{
    public interface IDuenioServicio
    {
        [OperationContract]
        Task DuenioAddAsync(Duenio entidad); // Método para insertar

        [OperationContract]
        Task DuenioUpdateAsync(Duenio entidad); // Método para actualizar 

        [OperationContract]
        Task DuenioDeleteAsync(int entidad); // Método para eliminar

        [OperationContract]
        Task<IEnumerable<Duenio>> DuenioGetAllAsync(); // Método lista de todos los registros (select * from)

        [OperationContract]
        Task<Duenio> DuenioGetByIdAsync(int id); // Método para buscar un registro por id (select * from where id = @id)

        [OperationContract]
        Task<bool> CambiarEstadoDuenio(int pk_duenio, bool nuevoEstado);

        [OperationContract]
        Task<List<Duenio>> BuscarDueniosPorCriterio(string criterio, string busqueda);
    }

}

