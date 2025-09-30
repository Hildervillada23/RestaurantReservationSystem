using System;

namespace RestaurantReservation.Domain
{
    public class Table
    {
        public Guid Id { get; set; }
        public int Capacity { get; private set; }

        public Table(Guid id, int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("La capacidad debe ser mayor que cero", nameof(capacity));

            Id = id;
            Capacity = capacity;
        }

        public Table(int capacity) : this(Guid.NewGuid(), capacity)
        {
        }
    }
}