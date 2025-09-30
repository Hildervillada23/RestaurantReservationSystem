using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestaurantReservation.Domain.Repositories
{
    public interface ITableRepository
    {
        Task<Table> GetByIdAsync(Guid id);
        Task<IEnumerable<Table>> GetAllAsync();
        Task<IEnumerable<Table>> GetByCapacityAsync(int minimumCapacity);
        Task AddAsync(Table table);
    }
}