# Bitácora de pasos

## Reglas

Rigen desde el 09/12/2026 para todo el proyecto. Decisión del desarrollador: **modo A con control** (ADR 0006).

1. **Modo:** A con control.
2. **Archivos:** Claude escribe archivos **solo** dentro de `codigo/`.
3. **Comandos:** ningún comando ni instalación sin permiso explícito del desarrollador en ese mismo mensaje. **Nunca instalaciones globales.** Claude entrega los comandos y el desarrollador los ejecuta.
4. **PASO.md:** cada paso deja `codigo/docs/pasos/F_._-nombre/PASO.md` con:
   - objetivo
   - por qué (con enlace oficial)
   - seguridad OWASP/ASVS
   - comandos
   - tabla de archivos (nuevo/modifica)
   - explicación por secciones
   - cómo verificar
   - ataque de prueba
   - commit sugerido
5. **Patrones repetidos:** la segunda vez que aparece un patrón, Claude entrega solo especificación y firmas. El desarrollador lo implementa y Claude lo revisa.
6. **Bitácora:** Claude marca cada paso en ⬜. **Solo el desarrollador** pasa un paso a ✅.
7. **Versiones:** las estables que soporta oficialmente el framework, no la última publicada. Ningún fork con poca adopción sin ADR.
8. **Verificación:** todo lo que no se haya verificado en la documentación oficial se marca con ⚠️.

## Estado de los pasos

Estado: ⬜ generado · ✅ verificado por el desarrollador

| Paso | Título | Dónde | Estado | Fecha |
|---|---|---|---|---|
| F0.0 | Confirmar las decisiones | — | ✅ | 08/12/2026 |
| F0.1 | Verificar el estado de git | `infra/F0.01-diagnostico-git` | ⬜ | 08/12/2026 |
| F0.5 | Fijar herramientas (SDK 11, Node 26, npm 11.20.0) | `global.json`, `.nvmrc`, `package.json` | ⬜ | 09/12/2026 |
| F0.6 | Arquitectura y estructura del repositorio | `codigo/` | ⬜ | 08/12/2026 |
| F0.7 | ADRs 0001–0006 y plan 1.1 | `docs/adr/`, `docs/PLAN-DE-TRABAJO.md` | ⬜ | 09/12/2026 |
| F0.9 | Modelo de amenazas STRIDE | `F0.9-modelo-de-amenazas` | ⬜ | 09/12/2026 |
| F0.11 | CI mínimo | `F0.11-ci-minimo` | ⬜ | 09/12/2026 |
| F0.12 | Matriz de trazabilidad | `F0.12-trazabilidad` | ⬜ | 09/12/2026 |
| F0.13 | Deny-by-default verificable (pruebas de arquitectura) | `CORRECCIONES-2026-12-09.md` §5 | ⬜ | 09/12/2026 |
| ADR 0003 | Un solo rol `administrador` (se quita `editor`) | `Domain/Security/SystemRoles.cs`, pruebas, ADR | ⬜ | 09/12/2026 |
| Auditoría | Arquitectura de los cambios del 09/12: 11 hallazgos, 9 corregidos | `docs/auditorias/AUDITORIA-ARQUITECTURA-2026-12-09.md` | ⬜ | 09/12/2026 |
| Auditoría | Cumplimiento de la Fase 0 + consolidado de las 3 auditorías (rev. 1): 1 alto, 3 medios, 4 bajos; fase **no cerrada** | `docs/auditorias/AUDITORIA-CUMPLIMIENTO-FASE-0-2026-12-09.md` | ⬜ | 09/12/2026 |
| F0.2 | Commit en `main` de lo pendiente | `F0.2-commit-pendientes-main` | ⬜ | 09/12/2026 |
| F0.3 | Rama `nextjs-dotnet`, monorepo en la raíz, `.gitattributes`/`.editorconfig`/`.gitignore` | `F0.3-rama-y-monorepo-en-raiz` | ⬜ | 09/12/2026 |
| F0.4 | Sitio estático a `legacy/` y auditorías a `docs/auditorias/` | `F0.4-legacy-y-auditorias` | ⬜ | 09/12/2026 |
| F0.8 | Docker Compose (esqueleto, red interna, secretos) | `F0.8-docker-compose` | ⬜ | 09/12/2026 |
| F0.10 | Teoría: BFF y flujo de una petición | `F0.10-teoria-bff-y-flujo` | ⬜ | 09/12/2026 |
| P1 | DNS a Cloudflare (inventario + migración) | `P1-dns-cloudflare` | ⬜ | 09/12/2026 |
| F1.1 + F1.2 | Solución .NET (Clean Architecture), versiones centralizadas y pruebas | `backend/` | ⬜ | 08/12/2026 |
| F2.1 | Proyecto Next.js con estructura base | `frontend/` | ⬜ | 08/12/2026 |

**Fase 0 completa generada.** Se ejecuta de una vez con [`GUION-FASE-0.md`](GUION-FASE-0.md); al terminar se pega la transcripción.

## Decisiones confirmadas

- **Plataforma:**
  - .NET 11 (ADR 0002).
  - xUnit v3 + Microsoft.Testing.Platform.
  - Node 26 LTS + npm 11.20.0 (ADR 0005).
  - Next.js 16.5.1, TypeScript 6.0.3, ESLint 9.39.5 + `eslint-config-next` (ADR 0005).
  - PostgreSQL 18.
- **Arquitectura y datos:**
  - Clean Architecture + CQRS propio (ADR 0001).
  - **SQL en clases `*Queries`**; funciones de BD solo con ADR, y sin carpeta `stored-procedures/` (ADR 0004).
  - Validación nativa.
  - Concurrencia con `version`.
- **Seguridad:**
  - RBAC por permisos con deny-by-default en dos capas; **un solo rol: `administrador`** (ADR 0003, opción A, 09/12).
  - Endpoints de autenticación propios + `SignInManager` + `AddBearerToken`, sin `/register`.
  - CSP con lista de dominios y hashes en lo público y nonce en `/admin`.
- **Herramientas:**
  - SkiaSharp.
  - Testcontainers.
  - npm con `save-exact`.
  - CSS propio sin Tailwind.
- **Infraestructura y despliegue:**
  - VPS Vultr Santiago o Hetzner EE. UU.
  - Staging temprano al final de F3.
  - DNS en Cloudflare.
- **Contenido:** las campañas finalizadas son públicas.

## Pendientes

- Correo provisional (antes de F8).
- Alojamiento actual y registros MX del dominio (antes de P1).
- Corregir el falso positivo "HEAD desacoplado" en `AUDITORIA-2026-12-08.md` (lo editas tú en el bloque 2 del guion).
- Confirmar la nueva regla 2 tras F0.3: "Claude escribe solo dentro del repositorio, rama `nextjs-dotnet`, nunca en `legacy/`".
