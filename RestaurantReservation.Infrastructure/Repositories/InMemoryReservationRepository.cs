using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservation.Domain;
using RestaurantReservation.Domain.Repositories;

namespace RestaurantReservation.Infrastructure.Repositories
{
    public class InMemoryReservationRepository : IReservationRepository
    {
        private readonly List<Reservation> _reservations = new List<Reservation>();

        public Task<Reservation> GetByIdAsync(Guid id)
        {
            return Task.FromResult(_reservations.FirstOrDefault(r => r.Id == id));
        }

        public Task<IEnumerable<Reservation>> GetAllAsync()
        {
            return Task.FromResult(_reservations.AsEnumerable());
        }

        public Task<IEnumerable<Reservation>> GetByTableIdAsync(Guid tableId)
        {
            return Task.FromResult(_reservations.Where(r => r.TableId == tableId).AsEnumerable());
        }

        public Task<IEnumerable<Reservation>> GetOverlappingReservationsAsync(Guid tableId, DateTime startTime, DateTime endTime)
        {
            // Usando intervalos semiabiertos [start, end)
            // Hay solapamiento si:
            // - La reserva existente empieza antes de que termine la nueva Y
            // - La reserva existente termina después de que empiece la nueva
            var overlapping = _reservations
                .Where(r => r.TableId == tableId && 
                            r.StartTime < endTime && 
                            r.EndTime > startTime)
                .AsEnumerable();
                
            return Task.FromResult(overlapping);
        }

        public Task AddAsync(Reservation reservation)
        {
            if (reservation == null)
                throw new ArgumentNullException(nameof(reservation));

            if (_reservations.Any(r => r.Id == reservation.Id))
                throw new InvalidOperationException($"Ya existe una reserva con el ID {reservation.Id}");

            _reservations.Add(reservation);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id)
        {
            var reservation = _reservations.FirstOrDefault(r => r.Id == id);
            if (reservation != null)
            {
                _reservations.Remove(reservation);
            }
            
            return Task.CompletedTask;
        }
    }
}
