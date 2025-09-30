using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservation.Domain.Repositories;

namespace RestaurantReservation.Domain.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly ITableRepository _tableRepository;

        public ReservationService(
            IReservationRepository reservationRepository,
            ITableRepository tableRepository)
        {
            _reservationRepository = reservationRepository ?? throw new ArgumentNullException(nameof(reservationRepository));
            _tableRepository = tableRepository ?? throw new ArgumentNullException(nameof(tableRepository));
        }

        public async Task<Guid> CreateReservationAsync(Guid tableId, int partySize, DateTime startTime, TimeSpan duration)
        {
            if (partySize <= 0)
                throw new ArgumentException("El tamaño del grupo debe ser mayor que cero", nameof(partySize));
            
            if (duration <= TimeSpan.Zero)
                throw new ArgumentException("La duración debe ser mayor que cero", nameof(duration));

            // Verificar que la mesa existe
            var table = await _tableRepository.GetByIdAsync(tableId);
            if (table == null)
                throw new ArgumentException("La mesa especificada no existe", nameof(tableId));

            // Verificar capacidad de la mesa
            if (partySize > table.Capacity)
                throw new InvalidOperationException($"La mesa no tiene capacidad suficiente. Capacidad: {table.Capacity}, Solicitado: {partySize}");

            // Verificar solapamiento con otras reservas
            var endTime = startTime.Add(duration);
            var overlappingReservations = await _reservationRepository.GetOverlappingReservationsAsync(tableId, startTime, endTime);
            
            if (overlappingReservations.Any())
                throw new InvalidOperationException("La reserva se solapa con otra reserva existente");

            // Crear la reserva
            var reservation = new Reservation(tableId, partySize, startTime, duration);
            await _reservationRepository.AddAsync(reservation);

            return reservation.Id;
        }

        public async Task CancelReservationAsync(Guid reservationId)
        {
            var reservation = await _reservationRepository.GetByIdAsync(reservationId);
            if (reservation == null)
                throw new ArgumentException("La reserva especificada no existe", nameof(reservationId));

            await _reservationRepository.DeleteAsync(reservationId);
        }

        public async Task<IEnumerable<Table>> QueryAvailabilityAsync(int partySize, DateTime startTime, TimeSpan duration)
        {
            if (partySize <= 0)
                throw new ArgumentException("El tamaño del grupo debe ser mayor que cero", nameof(partySize));
            
            if (duration <= TimeSpan.Zero)
                throw new ArgumentException("La duración debe ser mayor que cero", nameof(duration));

            // Obtener mesas con capacidad suficiente
            var tables = await _tableRepository.GetByCapacityAsync(partySize);
            if (!tables.Any())
                return Enumerable.Empty<Table>();

            // Calcular tiempo de finalización
            var endTime = startTime.Add(duration);
            
            // Filtrar mesas disponibles (sin reservas solapadas)
            var availableTables = new List<Table>();
            
            foreach (var table in tables)
            {
                var overlappingReservations = await _reservationRepository.GetOverlappingReservationsAsync(table.Id, startTime, endTime);
                
                if (!overlappingReservations.Any())
                {
                    availableTables.Add(table);
                }
            }

            return availableTables;
        }
    }
}
