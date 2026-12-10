# Arquitectura — Misión de Dios Perú

Decisiones detalladas en [`adr/`](adr/README.md).

## Vista general (patrón BFF)

```
Navegador ──HTTPS──▶ Caddy ──▶ mision-de-dios-peru-web (Next.js)
                                    │  única pieza expuesta a internet
                                    │  HTTP interno (red Docker, sin CORS)
                                    ▼
                              MisionDeDiosPeru.Api (.NET 11)
                                    │  ADO.NET + Npgsql
                                    ▼
                              PostgreSQL 18
```

## Backend: Clean Architecture + CQRS (ADR 0001)

```
 MisionDeDiosPeru.Api             Presentación: Minimal APIs, auth, rate limit, Result → ProblemDetails
          │
 MisionDeDiosPeru.Infrastructure  ADO.NET/Npgsql (*Queries), Identity stores, R2, Resend, Turnstile, SkiaSharp
          │   implementa los puertos de ↓
 MisionDeDiosPeru.Application     Casos de uso (Commands/Queries), puertos, autorización RBAC
          │
 MisionDeDiosPeru.Domain          Reglas de negocio, estados, catálogo de permisos
          │
 MisionDeDiosPeru.Shared          Shared kernel: Result, Error. Cero dependencias
```

**Regla de dependencia:** solo hacia abajo. `MisionDeDiosPeru.ArchitectureTests` lo verifica en cada build.

## Flujo de una petición

```
Next.js (BFF) ──▶ Endpoint (Api)            capa 1: FallbackPolicy + política del endpoint (F1.13)
                     ▼                      mapea el DTO a un Command
          AuthorizedCommandHandler          capa 2: decorador RBAC: ¿[RequiresPermission] y el usuario lo tiene?
                     ▼
          Handler (Application, internal)   usa reglas de Domain, llama a un puerto
                     ▼
          Store (Infrastructure)            SQL de una clase *Queries, con parámetros tipados
                     ▼
          Result<T> ──▶ 200 / 400 / 401 / 403 / 404 / 409 (ProblemDetails)
```

## Deny-by-default en dos capas (OWASP A01, ADR 0003)

| Capa | Mecanismo | Cómo se garantiza |
|---|---|---|
| 1. API | `FallbackPolicy` = `Admin`: todo endpoint sin política explícita queda cerrado (F1.13) | Pruebas de integración: endpoint no declarado → 401/403 |
| 2. Casos de uso | Decorador `AuthorizedCommandHandler`/`AuthorizedQueryHandler`; sin `[RequiresPermission]` ni `[PublicRequest]` → rechazo | `RequestAuthorizationTests` |
| Registro | El handler concreto **no** está en el contenedor: solo existe dentro del decorador | `HandlerAuthorizationTests`: resuelve todos los handlers del contenedor real y falla si alguno no está envuelto |
| Compilación | Los handlers concretos son `internal` y Application no da `InternalsVisibleTo` a Api | `HandlerAuthorizationTests` |

## Decisiones clave

| Decisión | Por qué | ADR |
|---|---|---|
| **CQRS propio, sin MediatR** | Sin licencia comercial ni reflexión en runtime | 0001 |
| **.NET 11** | Mismo fin de soporte que .NET 10 LTS (nov. 2028) | 0002 |
| **RBAC por permiso, no por rol** | El código solo pregunta por permisos; los roles los agrupan | 0003 |
| **ADO.NET puro, SQL en `*Queries`** | Sin ORM: control total del SQL y parámetros tipados (OWASP A05) | 0004 |
| **Result/Error en vez de excepciones** | Los errores de negocio se traducen a HTTP en un solo sitio y sin detalles internos (OWASP A10) | 0001 |
| **Registro DI explícito** | Sin escaneo de ensamblados: arranque rápido y auditable | 0001 |
| **Roles de BD separados** | La API usa `mdp_app`, sin DDL. Las migraciones usan `mdp_migrator` | 0004 |
| **Configuración de build en la raíz de `backend/`** | `global.json`, `Directory.*.props` y `nuget.config` se buscan desde la raíz hacia arriba | — |

## Cómo se agrega un caso de uso (desde F4)

```
MisionDeDiosPeru.Application/Features/Campaigns/PublishCampaign/
├── PublishCampaignCommand.cs     public  · [RequiresPermission(Permissions.Campaigns.Publish)]
├── PublishCampaignHandler.cs     internal · lógica + reglas de Domain
└── PublishCampaignValidator.cs   validación de entrada
MisionDeDiosPeru.Application/DependencyInjection.cs   services.AddCommandHandler<…>()
MisionDeDiosPeru.Infrastructure/Persistence/Campaigns/CampaignQueries.cs
MisionDeDiosPeru.Api/Endpoints/Campaigns/CampaignEndpoints.cs   usa ICommandHandler<…>, nunca el handler concreto
```

## Pruebas

| Proyecto | Qué prueba |
|---|---|
| `MisionDeDiosPeru.Domain.UnitTests` | Catálogo RBAC y transiciones de estado |
| `MisionDeDiosPeru.Application.UnitTests` | Autorización de casos de uso (sin BD) |
| `MisionDeDiosPeru.ArchitectureTests` | Regla de dependencia y deny-by-default del contenedor real |
| `MisionDeDiosPeru.IntegrationTests` (F1.19) | API + PostgreSQL real con Testcontainers |
