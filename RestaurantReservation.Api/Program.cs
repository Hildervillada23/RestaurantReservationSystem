using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using RestaurantReservation.Domain;
using RestaurantReservation.Domain.Repositories;
using RestaurantReservation.Domain.Services;
using RestaurantReservation.Infrastructure.Repositories;
using System;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Restaurant Reservation API", Version = "v1" });
});

// Register repositories and services
// Usamos Singleton para los repositorios en memoria para mantener los datos durante toda la vida de la aplicación
builder.Services.AddSingleton<ITableRepository, InMemoryTableRepository>();
builder.Services.AddSingleton<IReservationRepository, InMemoryReservationRepository>();
// Usamos Scoped para los servicios para que se creen nuevas instancias por cada solicitud HTTP
builder.Services.AddScoped<ITableService, TableService>();
builder.Services.AddScoped<IReservationService, ReservationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Habilitar Swagger en todos los entornos
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// API endpoints
// Endpoint para añadir una nueva mesa con capacidad y número específicos
app.MapPost("/tables", async (int capacity, int tableNumber, ITableRepository tableRepository) =>
{
    try
    {
        // Verificar si ya existe una mesa con ese número
        var customGuid = new Guid($"00000000-0000-0000-0000-{tableNumber:D12}");
        var existingTable = await tableRepository.GetByIdAsync(customGuid);
        
        if (existingTable != null)
        {
            // Si la mesa ya existe, devolver un mensaje informativo
            return Results.BadRequest(new { 
                Message = $"Ya existe una mesa con el número {tableNumber}",
                ExistingTable = new { 
                    TableNumber = tableNumber, 
                    Capacity = existingTable.Capacity 
                }
            });
        }
        
        // Crear una mesa con un ID numérico simple
        var table = new Table(capacity) { Id = customGuid };
        await tableRepository.AddAsync(table);
        
        // Devolver el ID numérico simple junto con el GUID para facilitar la referencia
        return Results.Created($"/tables/{tableNumber}", new { Id = customGuid, TableNumber = tableNumber, Capacity = capacity });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

// Endpoint para crear una nueva reserva
// POST /reservations
app.MapPost("/reservations", async (NumericReservationRequest request, ITableRepository tableRepository, IReservationRepository reservationRepository) =>
{
    try
    {
        // Convertir el ID numérico simple a GUID para la mesa
        var tableGuid = new Guid($"00000000-0000-0000-0000-{request.TableNumber:D12}");
        var table = await tableRepository.GetByIdAsync(tableGuid);
        
        if (table == null)
            return Results.BadRequest($"La mesa con número {request.TableNumber} no existe");
            
        if (request.PartySize > table.Capacity)
            return Results.BadRequest($"La mesa no tiene capacidad suficiente. Capacidad: {table.Capacity}, Solicitado: {request.PartySize}");
            
        var startTime = request.StartTime;
        var duration = TimeSpan.FromMinutes(request.DurationMinutes);
        var endTime = startTime.Add(duration);
        
        var overlappingReservations = await reservationRepository.GetOverlappingReservationsAsync(tableGuid, startTime, endTime);
        if (overlappingReservations.Any())
            return Results.BadRequest("La reserva se solapa con otra reserva existente");
        
        // Crear la reserva con un número aleatorio
        var reservationNumber = new Random().Next(1000, 9999);
        var reservationGuid = new Guid($"00000000-0000-0000-0000-{reservationNumber:D12}");
        var reservation = new Reservation(tableGuid, request.PartySize, startTime, duration)
        {
            Id = reservationGuid
        };
        
        await reservationRepository.AddAsync(reservation);
        
        // Devolver el ID numérico simple junto con el GUID
        return Results.Created($"/reservations/{reservationNumber}", new { Id = reservationGuid, ReservationNumber = reservationNumber });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

// Endpoint para listar todas las reservas (para depuración)
app.MapGet("/debug/reservations", async (IReservationRepository reservationRepository) =>
{
    try
    {
        var reservations = await reservationRepository.GetAllAsync();
        
        var simplifiedReservations = reservations.Select(r => {
            var reservationIdString = r.Id.ToString();
            var reservationNumber = int.TryParse(reservationIdString.Split('-').Last(), out int num) ? num : 0;
            
            var tableIdString = r.TableId.ToString();
            var tableNumber = int.TryParse(tableIdString.Split('-').Last(), out int tableNum) ? tableNum : 0;
            
            return new {
                ReservationNumber = reservationNumber,
                TableNumber = tableNumber,
                PartySize = r.PartySize,
                StartTime = r.StartTime,
                EndTime = r.EndTime,
                ReservationId = r.Id.ToString(),
                TableId = r.TableId.ToString()
            };
        }).ToList();
        
        return Results.Ok(new {
            TotalReservations = reservations.Count(),
            Reservations = simplifiedReservations
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

// Endpoint para cancelar reservas por número
app.MapDelete("/reservations/{reservationNumber}", async (int reservationNumber, IReservationRepository reservationRepository) =>
{
    try
    {
        var reservationGuid = new Guid($"00000000-0000-0000-0000-{reservationNumber:D12}");
        var reservation = await reservationRepository.GetByIdAsync(reservationGuid);
        
        if (reservation == null)
            return Results.NotFound($"No se encontró ninguna reserva con el número {reservationNumber}");
            
        await reservationRepository.DeleteAsync(reservationGuid);
        
        // Devolver un mensaje de éxito con código 200 en lugar de 204 (No Content)
        return Results.Ok(new { 
            Message = $"La reserva número {reservationNumber} ha sido cancelada con éxito",
            ReservationNumber = reservationNumber
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

// Endpoint para consultar la disponibilidad de mesas
app.MapGet("/availability", async (int partySize, DateTime start, int durationMinutes, IReservationService reservationService, ITableRepository tableRepository) =>
{
    try
    {
        // Verificar si hay mesas en el sistema
        var allTables = await tableRepository.GetAllAsync();
        if (!allTables.Any())
        {
            return Results.Ok(new { 
                Message = "No hay mesas registradas en el sistema", 
                AvailableTables = Array.Empty<object>() 
            });
        }

        // Verificar si hay mesas con capacidad suficiente
        var tablesWithCapacity = await tableRepository.GetByCapacityAsync(partySize);
        if (!tablesWithCapacity.Any())
        {
            return Results.Ok(new { 
                Message = $"No hay mesas con capacidad suficiente para {partySize} personas", 
                AvailableTables = Array.Empty<object>() 
            });
        }

        var availableTables = await reservationService.QueryAvailabilityAsync(
            partySize,
            start,
            TimeSpan.FromMinutes(durationMinutes));
            
        // Transformar la respuesta para mostrar números de mesa en lugar de GUIDs
        var simplifiedTables = availableTables.Select(table => {
            // Extraer el número de mesa del GUID (últimos dígitos)
            var tableIdString = table.Id.ToString();
            var tableNumber = int.TryParse(tableIdString.Split('-').Last(), out int num) ? num : 0;
            
            return new {
                TableNumber = tableNumber,
                Capacity = table.Capacity
            };
        }).ToList();
        
        // Si no hay mesas disponibles en ese horario
        if (!simplifiedTables.Any())
        {
            return Results.Ok(new { 
                Message = $"Todas las mesas con capacidad para {partySize} personas están reservadas en el horario seleccionado", 
                AvailableTables = Array.Empty<object>() 
            });
        }
        
        return Results.Ok(new {
            Message = $"Se encontraron {simplifiedTables.Count} mesas disponibles",
            AvailableTables = simplifiedTables
        });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.Run();

// DTO para la solicitud de reserva con GUID de mesa
public record ReservationRequest(Guid TableId, int PartySize, DateTime StartTime, int DurationMinutes);

// DTO para la solicitud de reserva con ID de mesa numérico (más amigable para el usuario)
public record NumericReservationRequest(int TableNumber, int PartySize, DateTime StartTime, int DurationMinutes);

