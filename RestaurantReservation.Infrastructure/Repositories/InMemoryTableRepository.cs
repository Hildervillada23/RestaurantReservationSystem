using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservation.Domain;
using RestaurantReservation.Domain.Repositories;

namespace RestaurantReservation.Infrastructure.Repositories
{
    public class InMemoryTableRepository : ITableRepository
    {
        private readonly List<Table> _tables = new List<Table>();

        public Task<Table> GetByIdAsync(Guid id)
        {
            return Task.FromResult(_tables.FirstOrDefault(t => t.Id == id));
        }

        public Task<IEnumerable<Table>> GetAllAsync()
        {
            return Task.FromResult(_tables.AsEnumerable());
        }

        public Task<IEnumerable<Table>> GetByCapacityAsync(int minimumCapacity)
        {
            return Task.FromResult(_tables.Where(t => t.Capacity >= minimumCapacity).AsEnumerable());
        }

        public Task AddAsync(Table table)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            if (_tables.Any(t => t.Id == table.Id))
                throw new InvalidOperationException($"Ya existe una mesa con el ID {table.Id}");

            _tables.Add(table);
            return Task.CompletedTask;
        }
    }
}
