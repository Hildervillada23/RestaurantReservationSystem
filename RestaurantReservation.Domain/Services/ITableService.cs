using System;
using System.Threading.Tasks;

namespace RestaurantReservation.Domain.Services
{
    public interface ITableService
    {
        Task<Guid> AddTableAsync(int capacity);
    }
}