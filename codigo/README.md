# Misión de Dios Perú

Sitio web de la organización social Misión de Dios Perú (Independencia, Lima, desde 2011).

```
MisionDeDiosPeru/
├── backend/                          API .NET 11 (Clean Architecture + CQRS)
│   ├── MisionDeDiosPeru.sln
│   ├── src/
│   │   ├── MisionDeDiosPeru.Api/
│   │   ├── MisionDeDiosPeru.Application/
│   │   ├── MisionDeDiosPeru.Domain/
│   │   ├── MisionDeDiosPeru.Infrastructure/
│   │   └── MisionDeDiosPeru.Shared/
│   └── tests/
├── frontend/
│   └── mision-de-dios-peru-web/      Next.js (BFF)
├── database/                         PostgreSQL 18
│   ├── scripts/                      roles, esquemas y datos de desarrollo
│   └── migrations/                   cambios versionados
├── deploy/                           Docker Compose y Caddy
├── docs/                             arquitectura, ADRs, plan, amenazas, trazabilidad, auditorías y bitácora
├── legacy/                           sitio estático actual (se elimina en el go-live)
├── .github/                          CI y Dependabot
├── .gitattributes · .editorconfig · .gitignore
└── README.md
```

## Stack

| Capa | Tecnología |
|---|---|
| Frontend | Node.js 26 LTS · npm 11.20 · Next.js 16.5 · React 19.3 · TypeScript 6.0 · ESLint 9 (`eslint-config-next`) · CSS propio |
| Backend | .NET 11 · ASP.NET Core Minimal APIs · ADO.NET (Npgsql), SQL en clases `*Queries` · xUnit v3 + Microsoft.Testing.Platform |
| Base de datos | PostgreSQL 18 |
| Seguridad | OWASP Top 10:2025 · ASVS · RBAC por permisos · deny-by-default |
| Despliegue | Docker Compose · Caddy · VPS |

## Ejecutar en local

**Backend:** abrir `backend\MisionDeDiosPeru.sln` en Visual Studio 2026, poner `MisionDeDiosPeru.Api` como proyecto de inicio y pulsar **F5**. Debe mostrar `Healthy`.

**Base de datos y proxy (Docker):** genera la contraseña según [`deploy/secrets/README.md`](deploy/secrets/README.md) y luego:
```powershell
docker compose -f deploy/compose.yaml -f deploy/compose.dev.yaml up -d
```
Postgres queda en `127.0.0.1:5432` (solo en desarrollo) y Caddy en http://localhost:8080.

**Frontend:**
```powershell
cd frontend\mision-de-dios-peru-web
npm ci        # instala las versiones exactas de package-lock.json (solo la primera vez)
npm run dev
```
Abre http://localhost:3000.

## Documentación

- [Plan de trabajo 1.1](docs/PLAN-DE-TRABAJO.md)
- [Arquitectura](docs/ARQUITECTURA.md)
- [Decisiones (ADR)](docs/adr/README.md)
- [Modelo de amenazas](docs/threat-model.md)
- [Trazabilidad](docs/trazabilidad.md)
- [Base de datos](database/README.md)
- [Bitácora de pasos](docs/pasos/README.md)
