using System;
using System.Threading.Tasks;
using RestaurantReservation.Domain.Repositories;

namespace RestaurantReservation.Domain.Services
{
    public class TableService : ITableService
    {
        private readonly ITableRepository _tableRepository;

        public TableService(ITableRepository tableRepository)
        {
            _tableRepository = tableRepository ?? throw new ArgumentNullException(nameof(tableRepository));
        }

        public async Task<Guid> AddTableAsync(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("La capacidad debe ser mayor que cero", nameof(capacity));

            var table = new Table(capacity);
            await _tableRepository.AddAsync(table);
            
            return table.Id;
        }
    }
}
