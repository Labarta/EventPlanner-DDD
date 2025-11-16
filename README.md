# EventPlanner API

Proyecto **EventPlanner** construido con .NET 8 siguiendo Clean Architecture, Domain-Driven Design (DDD) y el patrón **CQRS** con **MediatR**. Su objetivo es gestionar eventos y registrar asistentes mediante un modelo de dominio rico, protegiendo las invariantes del agregado principal `Evento`.

## Tecnologías y metodologías

| Capa | Tecnologías | Metodologías/Principios |
|------|-------------|-------------------------|
| Domain | .NET 8, Value Objects, Domain Events | DDD, Agregados ricos, encapsulación, eventos de dominio |
| Application | MediatR, CQRS | Comandos/Consultas, Handlers delgados, inyección de interfaces |
| Infrastructure | Entity Framework Core (SQL Server) | Repositorios concretos, DbContext central, configuraciones Fluent API |
| API | ASP.NET Core Web API | Controladores delgados, DI, exposición REST |

- **Clean Architecture**: Dependencias dirigidas hacia el dominio; la API solo conoce Application e Infrastructure.
- **DDD**: El agregado `Evento` encapsula reglas para publicación y registros, disparando `AsistenteRegistradoEvent`.
- **CQRS/MediatR**: Comandos y consultas separados (`RegisterAttendee`, `GetEventById`), enrutados con MediatR.

## Estructura del repositorio

```
EventPlanner.sln
├── EventPlanner.Domain           # Agregados, entidades, Value Objects, eventos de dominio
├── EventPlanner.Application      # Commands/Queries, DTOs, interfaces (ICommand, IQuery, repositorios)
├── EventPlanner.Infrastructure   # EF Core, repositorios, ApplicationDbContext, configuraciones Fluent
└── EventPlanner.Api              # Web API, controladores, Program.cs, DI y archivo .http de pruebas
```

## Configuración y ejecución local

1. **Variables necesarias**: cadena de conexión `ConnectionStrings:DefaultConnection` en `EventPlanner.Api/appsettings.json` (por defecto `(localdb)\MSSQLLocalDB`).
2. **Restaurar dependencias**: `dotnet restore EventPlanner.sln` (opcional si `dotnet build` ya lo hace).
3. **Compilar**: `dotnet build EventPlanner.sln`.
4. **Ejecutar la API**: `dotnet run --project EventPlanner.Api/EventPlanner.Api.csproj`.
5. **Probar endpoints**:
   - Archivo `EventPlanner.Api/EventPlanner.Api.http` con ejemplos GET/POST.
   - Via Postman: `POST api/eventos/{eventoId}/registrar` y `GET api/eventos/{eventoId}`.

## Endpoints principales

| Método | Ruta                                   | Descripción                                      |
|--------|----------------------------------------|--------------------------------------------------|
| POST   | `api/eventos/{eventoId}/registrar`     | Registra un asistente usando `RegisterAttendee`. |
| GET    | `api/eventos/{eventoId}`               | Obtiene detalles del evento mediante consulta.   |

## Flujo de datos

1. **POST registrar**: El controlador construye `RegisterAttendeeCommand` → MediatR → Handler → Agregado `Evento` → Repositorio EF Core → Domain Event.
2. **GET por id**: El controlador construye `GetEventByIdQuery` → Handler de consulta → `EventoReadRepository` → `EventoResponse` (DTO liviano).

## Deploy en GitHub (Labarta/EventPlanner-DDD)

1. Iniciar repositorio dentro de la carpeta raíz (solo una vez):
   ```powershell
   git init
   git remote add origin https://github.com/Labarta/EventPlanner-DDD.git
   ```
2. Verificar el estado:
   ```powershell
   git status -sb
   ```
3. Agregar archivos y realizar commit firmado con la autoría IG Solutions:
   ```powershell
   git add .
   git commit -m "feat: initial EventPlanner DDD architecture"
   ```
4. Publicar en la rama principal (`main` o la que estés utilizando):
   ```powershell
   git branch -M main
   git push -u origin main
   ```

> **Nota**: Si el repositorio ya existe, omite `git init` y usa `git pull origin main` antes de subir nuevos cambios.

## Próximos pasos sugeridos

1. Agregar autenticación/autorización según requisitos de seguridad.
2. Sustituir `UseSqlServer` por la cadena real del entorno productivo y agregar migraciones (`dotnet ef migrations add InitialCreate`).
3. Implementar pruebas unitarias/integración para los casos de uso, repositorios y controladores.
4. Extender el agregado con funcionalidades adicionales (cancelaciones, listas de espera, notificaciones externas).

## Créditos

Proyecto desarrollado para **IG Solutions Powered By Ivan M. Garcia – Software Engineer**.
