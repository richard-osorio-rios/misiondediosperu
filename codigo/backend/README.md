# backend — API .NET 11

API interna: **no se expone a internet**. Solo la llama el servidor de Next.js por la red interna de Docker. La arquitectura está explicada en `../docs/ARQUITECTURA.md`.

## Abrir y ejecutar

| Dónde | Cómo |
|---|---|
| **Visual Studio 2026** | Abrir `MisionDeDiosPeru.sln` → clic derecho en `MisionDeDiosPeru.Api` → **Establecer como proyecto de inicio** → **F5** → `http://localhost:5080/health/live` muestra `Healthy` |
| **Terminal** | `dotnet run --project src/MisionDeDiosPeru.Api` |
| **Pruebas** | Prueba → Explorador de pruebas → Ejecutar todas · o `dotnet test --solution MisionDeDiosPeru.sln` (Microsoft.Testing.Platform, activado en `global.json`) |
| **Actualizaciones** | `dotnet package list --outdated` · vulnerabilidades: `dotnet package list --vulnerable --include-transitive` |

## Estructura

```
backend/
├── MisionDeDiosPeru.sln
├── src/
│   ├── MisionDeDiosPeru.Api/              presentación (Minimal APIs)
│   ├── MisionDeDiosPeru.Application/      casos de uso CQRS + autorización RBAC
│   ├── MisionDeDiosPeru.Domain/           reglas de negocio
│   ├── MisionDeDiosPeru.Infrastructure/   ADO.NET/Npgsql y servicios externos
│   └── MisionDeDiosPeru.Shared/           Result, Error
├── tests/
│   ├── MisionDeDiosPeru.Domain.UnitTests/
│   ├── MisionDeDiosPeru.Application.UnitTests/
│   └── MisionDeDiosPeru.ArchitectureTests/
└── (raíz) global.json · Directory.Build.props · Directory.Packages.props · nuget.config
```

## Reglas

1. **ADO.NET puro con Npgsql.** Prohibido EF Core, Dapper, cualquier ORM y AutoMapper.
2. **Siempre parámetros tipados** (`NpgsqlDbType`). Prohibido concatenar valores en SQL.
3. **Deny-by-default + RBAC:** todo caso de uso declara `[RequiresPermission]` o `[PublicRequest]`.
4. **Sin secretos en `appsettings*.json`:** `dotnet user-secrets` en desarrollo y archivos de secreto en Compose.
5. **Paquetes nuevos:** la versión exacta va en `Directory.Packages.props`, nunca en el `.csproj`.
