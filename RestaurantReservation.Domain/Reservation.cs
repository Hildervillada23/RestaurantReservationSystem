using System;

namespace RestaurantReservation.Domain
{
    public class Reservation
    {
        public Guid Id { get; set; } // Cambiado a set público para permitir IDs personalizados
        public Guid TableId { get; private set; }
        public int PartySize { get; private set; }
        public DateTime StartTime { get; private set; }
        public TimeSpan Duration { get; private set; }
        public DateTime EndTime => StartTime.Add(Duration);

        public Reservation(Guid id, Guid tableId, int partySize, DateTime startTime, TimeSpan duration)
        {
            if (partySize <= 0)
                throw new ArgumentException("El tamaño del grupo debe ser mayor que cero", nameof(partySize));
            
            if (duration <= TimeSpan.Zero)
                throw new ArgumentException("La duración debe ser mayor que cero", nameof(duration));

            Id = id;
            TableId = tableId;
            PartySize = partySize;
            StartTime = startTime;
            Duration = duration;
        }

        public Reservation(Guid tableId, int partySize, DateTime startTime, TimeSpan duration)
            : this(Guid.NewGuid(), tableId, partySize, startTime, duration)
        {
        }

        public bool Overlaps(Reservation other)
        {
            if (other == null || TableId != other.TableId)
                return false;

            // Usando intervalos semiabiertos [start, end)
            // No hay solapamiento si:
            // - Esta reserva termina antes o justo cuando la otra empieza
            // - Esta reserva empieza cuando o después de que la otra termina
            return !(EndTime <= other.StartTime || StartTime >= other.EndTime);
        }
    }
}