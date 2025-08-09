using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Infraestructura.AccesoDatos;

namespace Veterinaria.Dominio.Modelo.Abstracciones
{
    public interface IRepositorio<T> where T : class
    {
        // OPERACIONES CRUD BÁSICAS
        Task AddAsync(T entidad);
        Task UpdateAsync(T entidad);
        Task DeleteAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);

        // MÉTODO ESPECÍFICO PARA DUENIOS (temporal - migrar a repositorio específico)
        Task<IEnumerable<Duenio>> DuenioGetAllAsync();
    }
}
