# Misión de Dios Perú — sitio web

Sitio de la organización social sin fines de lucro Misión de Dios Perú (Independencia, Lima, desde 2011).

**Arquitectura:** Next.js (BFF) + ASP.NET Core (Minimal APIs, ADO.NET con Npgsql) + PostgreSQL, desplegados con Docker Compose detrás de Caddy.
El detalle está en [`docs/arquitectura.md`](docs/arquitectura.md).

## Estructura

| Carpeta | Contenido |
|---|---|
| `backend/` | Proyecto .NET: `Mdp.slnx` en su raíz, `src/` (Core, Api, Migrator), `tests/` y `db/` (SQL) |
| `frontend/` | Proyecto Next.js: `package.json` en su raíz y código en `src/` |
| `deploy/` | Caddy, Compose de producción y scripts del VPS |
| `docs/` | Arquitectura, ADRs, modelo de amenazas, trazabilidad y runbooks |
| `codigo/` | Bitácora de código de referencia por paso (no se compila ni se despliega) |
| `legacy/` | Sitio estático anterior (se elimina en el go-live) |

## Requisitos

| Herramienta | Versión | Dónde se fija |
|---|---|---|
| .NET SDK | 10 | `backend/global.json` |
| Node.js | 24 LTS | `frontend/.nvmrc` y `frontend/package.json` → `engines` |
| Docker + Compose | Versión actual | — |

## Documentación

- [Plan de trabajo](PLAN-DE-TRABAJO.md)
- [Arquitectura](docs/arquitectura.md)
- [Decisiones (ADR)](docs/adr/)
- [Auditoría del 5/12/2026](AUDITORIA.md) · [Auditoría del 8/12/2026](AUDITORIA-2026-12-08.md)

## Seguridad

Si encuentras una vulnerabilidad, no abras un issue público: escribe al responsable del repositorio.
