# Ticket Manager API

API REST para gestión de tickets con ASP.NET Core 8.0, Clean Architecture y SOLID.

## Requisitos Previos

- **.NET 8.0 SDK** - [Descargar aquí](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQLite** (no requiere instalación adicional, la base de datos se crea como archivo local)

## Instalación

### 1. Clonar el Repositorio

```bash
git clone https://github.com/angelicamunoz2204/TicketManager
cd TicketManager
```

### 2. Restaurar Dependencias

```bash
dotnet restore
```

### 3. Crear la Base de Datos

Desde la carpeta raíz del proyecto:

```bash
cd src/TicketManager.API
dotnet ef database update --project ../TicketManager.Infrastructure
```

Esto creará la base de datos local `TicketManagerDb.db` con 50 tickets de prueba.

### 4. Ejecutar la API

```bash
dotnet run
```

La API estará disponible en **http://localhost:5028** con interfaz Swagger.

## Ejecutar Tests

```bash
dotnet test
```

Esperado: 28/28 tests pasando.

## Estructura del Proyecto

- **Domain** - Entidades y reglas de negocio
- **Application** - Servicios y DTOs
- **Infrastructure** - Acceso a datos (EF Core)
- **API** - Controllers y middleware

## Tecnologías

- ASP.NET Core 8.0 Web API
- Entity Framework Core 8.0.11
- SQLite
- XUnit + FluentAssertions + Moq