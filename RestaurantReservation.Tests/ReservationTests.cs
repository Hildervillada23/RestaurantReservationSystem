using System;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservation.Domain;
using RestaurantReservation.Domain.Services;
using RestaurantReservation.Infrastructure.Repositories;
using Xunit;

namespace RestaurantReservation.Tests
{
    public class ReservationTests
    {
        private readonly ITableService _tableService;
        private readonly IReservationService _reservationService;

        public ReservationTests()
        {
            var tableRepository = new InMemoryTableRepository();
            var reservationRepository = new InMemoryReservationRepository();
            
            _tableService = new TableService(tableRepository);
            _reservationService = new ReservationService(reservationRepository, tableRepository);
        }

        [Fact]
        public async Task ReservationEndingWhenAnotherBegins_ShouldBeAllowed()
        {
            // Arrange
            var tableId = await _tableService.AddTableAsync(4);
            var startTime1 = new DateTime(2025, 1, 1, 18, 0, 0);
            var duration1 = TimeSpan.FromHours(2);
            var startTime2 = startTime1.Add(duration1); // 20:00
            var duration2 = TimeSpan.FromHours(2);

            // Act
            var reservationId1 = await _reservationService.CreateReservationAsync(tableId, 2, startTime1, duration1);
            var reservationId2 = await _reservationService.CreateReservationAsync(tableId, 3, startTime2, duration2);

            // Assert
            Assert.NotEqual(Guid.Empty, reservationId1);
            Assert.NotEqual(Guid.Empty, reservationId2);
        }

        [Fact]
        public async Task OverlappingReservation_ShouldBeRejected()
        {
            // Arrange
            var tableId = await _tableService.AddTableAsync(4);
            var startTime1 = new DateTime(2025, 1, 1, 18, 0, 0);
            var duration1 = TimeSpan.FromHours(2);
            var startTime2 = startTime1.Add(TimeSpan.FromHours(1)); // 19:00
            var duration2 = TimeSpan.FromHours(2);

            // Act & Assert
            await _reservationService.CreateReservationAsync(tableId, 2, startTime1, duration1);
            
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _reservationService.CreateReservationAsync(tableId, 3, startTime2, duration2));
        }

        [Fact]
        public async Task ReservationExceedingCapacity_ShouldBeRejected()
        {
            // Arrange
            var tableId = await _tableService.AddTableAsync(4);
            var startTime = new DateTime(2025, 1, 1, 18, 0, 0);
            var duration = TimeSpan.FromHours(2);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _reservationService.CreateReservationAsync(tableId, 5, startTime, duration));
        }

        [Fact]
        public async Task QueryAvailability_ShouldReturnOnlyValidTables()
        {
            // Arrange
            var smallTableId = await _tableService.AddTableAsync(2);
            var mediumTableId = await _tableService.AddTableAsync(4);
            var largeTableId = await _tableService.AddTableAsync(6);
            
            var startTime = new DateTime(2025, 1, 1, 18, 0, 0);
            var duration = TimeSpan.FromHours(2);
            
            // Reservar la mesa mediana
            await _reservationService.CreateReservationAsync(mediumTableId, 3, startTime, duration);

            // Act
            var availableTables = await _reservationService.QueryAvailabilityAsync(3, startTime, duration);
            var availableTableIds = availableTables.Select(t => t.Id).ToList();

            // Assert
            Assert.Equal(1, availableTables.Count());
            Assert.Contains(largeTableId, availableTableIds);
            Assert.DoesNotContain(smallTableId, availableTableIds); // Capacidad insuficiente
            Assert.DoesNotContain(mediumTableId, availableTableIds); // Ya reservada
        }
    }
}
