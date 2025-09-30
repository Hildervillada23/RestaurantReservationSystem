using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestaurantReservation.Domain.Services
{
    public interface IReservationService
    {
        Task<Guid> CreateReservationAsync(Guid tableId, int partySize, DateTime startTime, TimeSpan duration);
        Task CancelReservationAsync(Guid reservationId);
        Task<IEnumerable<Table>> QueryAvailabilityAsync(int partySize, DateTime startTime, TimeSpan duration);
    }
}
