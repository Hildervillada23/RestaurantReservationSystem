# Sistema de Reservas de Restaurante

Este proyecto implementa un sistema de reservas de mesas para un restaurante, desarrollado como parte de una prueba técnica. El sistema permite gestionar mesas, crear y cancelar reservas, y consultar la disponibilidad de mesas para un determinado tamaño de grupo, hora y duración.

## Estructura del Proyecto

La solución está estructurada siguiendo los principios de Clean Architecture y SOLID:

- **RestaurantReservation.Domain**: Contiene las entidades del dominio, interfaces de repositorio y servicios.
- **RestaurantReservation.Infrastructure**: Implementa los repositorios en memoria.
- **RestaurantReservation.Tests**: Pruebas unitarias con xUnit.
- **RestaurantReservation.Api**: API REST con ASP.NET Core Minimal API.

## Cómo Abrir y Ejecutar el Proyecto

### Abrir el Proyecto en Visual Studio

1. Abrir Visual Studio
2. Seleccionar "Abrir un proyecto o una solución"
3. Navegar hasta la carpeta del proyecto y seleccionar el archivo `RestaurantReservation.sln`
4. Una vez abierto, puedes:
   - Ejecutar la API haciendo clic derecho en el proyecto `RestaurantReservation.Api` y seleccionando "Establecer como proyecto de inicio", luego presionar F5 o el botón "Iniciar"
   - Ejecutar las pruebas abriendo el Explorador de pruebas (Prueba > Explorador de pruebas) y haciendo clic en "Ejecutar todas las pruebas"

### Abrir el Proyecto en Visual Studio Code

1. Abrir Visual Studio Code
2. Seleccionar "Archivo > Abrir carpeta..."
3. Navegar y seleccionar la carpeta raíz del proyecto `RestaurantReservationSystem`
4. Instalar las extensiones recomendadas:
   - C# Dev Kit
   - .NET Core Test Explorer
5. Para ejecutar la API o las pruebas, puedes usar el terminal integrado:

### Ejecutar la API desde la Línea de Comandos

```
cd RestaurantReservationSystem
cd RestaurantReservation.Api
dotnet run --urls=http://localhost:7000
```

La API estará disponible en `http://localhost:7000` y la documentación Swagger en `http://localhost:7000/swagger`.

### Ejecutar los Tests desde la Línea de Comandos

```
cd RestaurantReservationSystem
cd RestaurantReservation.Tests
dotnet test
```

## Modelado del Dominio

### Entidades Principales

- **Table**: Representa una mesa del restaurante con un identificador único y una capacidad.
- **Reservation**: Representa una reserva con información sobre la mesa, el tamaño del grupo, la hora de inicio y la duración.

### Reglas de Negocio

1. **Validación de Capacidad**: Una reserva solo es válida si la mesa tiene capacidad suficiente para el tamaño del grupo.

2. **Detección de Conflictos**: Se utiliza un modelo de intervalos semiabiertos `[start, end)` para detectar solapamientos:
   - Una reserva que termina exactamente cuando otra comienza en la misma mesa está permitida.
   - Una reserva que se solapa con otra existente en la misma mesa es rechazada.

3. **Consulta de Disponibilidad**: El sistema devuelve todas y solo las mesas que pueden acomodar al grupo sin conflictos.

## Suposiciones y Decisiones de Diseño

1. **Repositorios en Memoria**: Se implementaron repositorios en memoria para simplificar la solución, sin necesidad de una base de datos.

2. **Intervalos Semiabiertos**: Para la detección de conflictos, se utilizó un modelo de intervalos semiabiertos `[start, end)`, donde:
   - El tiempo de inicio está incluido en la reserva
   - El tiempo de finalización está excluido de la reserva
   
   Esto permite que una reserva pueda comenzar exactamente cuando otra termina.

3. **Validaciones**: Se implementaron validaciones tanto a nivel de entidad como a nivel de servicio para garantizar la integridad de los datos.

4. **Asincronía**: Aunque los repositorios en memoria no requieren operaciones asíncronas, se diseñaron las interfaces con métodos asíncronos para facilitar una futura implementación con persistencia real.

## API REST

La API REST proporciona los siguientes endpoints:

- **POST /tables?capacity=N&tableNumber=M**: Añade una nueva mesa con una capacidad específica y un número de mesa.
- **POST /reservations**: Crea una nueva reserva.
- **DELETE /reservations/{reservationNumber}**: Cancela una reserva existente.
- **GET /availability?partySize=N&start=T&durationMinutes=D**: Consulta las mesas disponibles para un grupo de N personas, a la hora T, durante D minutos.

La API incluye documentación con Swagger accesible a través de `/swagger`.

## Mejoras para Demo

Para facilitar la demostración del sistema, se han implementado las siguientes mejoras:

1. **IDs Numéricos**: Las mesas y reservas utilizan IDs numéricos simples para facilitar su referencia durante la presentación.
2. **Mensajes Informativos**: Las respuestas de la API incluyen mensajes descriptivos para mejorar la experiencia de usuario.
3. **Validaciones Mejoradas**: Se han añadido validaciones adicionales con mensajes de error claros.
