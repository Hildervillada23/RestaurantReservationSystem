using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestaurantReservation.Domain.Repositories
{
    public interface IReservationRepository
    {
        Task<Reservation> GetByIdAsync(Guid id);
        Task<IEnumerable<Reservation>> GetAllAsync();
        Task<IEnumerable<Reservation>> GetByTableIdAsync(Guid tableId);
        Task<IEnumerable<Reservation>> GetOverlappingReservationsAsync(Guid tableId, DateTime startTime, DateTime endTime);
        Task AddAsync(Reservation reservation);
        Task DeleteAsync(Guid id);
    }
}