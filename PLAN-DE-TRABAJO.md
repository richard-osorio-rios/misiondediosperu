# Plan de trabajo — Reconstrucción de Misión de Dios Perú (Next.js + ASP.NET Core)

**Versión:** 1.0 · 8 de diciembre de 2026
**Documentos relacionados:** [`AUDITORIA.md`](AUDITORIA.md) (5/12) · [`AUDITORIA-2026-12-08.md`](AUDITORIA-2026-12-08.md) · [`ANALISIS-PLAN-NEXTJS.md`](ANALISIS-PLAN-NEXTJS.md)

> ⚠️ **Puede estar desactualizado.** Este plan se basa en conocimiento disponible hasta mediados de 2026. Antes de empezar cada fase, revisa en la documentación oficial lo marcado con ⚠️: Next.js 16 o posterior, .NET 10, PostgreSQL 18, Node 24, OWASP ASVS y el reglamento de la Ley 29733 (D.S. 016-2024-JUS).

---

## 📍 Registro de progreso (actualízalo tú)

| Campo | Valor |
|---|---|
| Fase actual | F0 — Fundamentos, repositorio y amenazas |
| Siguiente paso | **F0.0** — Confirmar las decisiones 🔶 |
| Última actualización | 08/12/2026 |
| Rama de trabajo | *(todavía en `main`; HEAD desacoplado pendiente de arreglar)* |

### Cómo retomar después de un `/clear`
Escríbele a Claude:

> "Soy el desarrollador de Misión de Dios Perú. Lee `PLAN-DE-TRABAJO.md` y continúa como mi mentor en el paso **F_._** con las reglas del plan."

Claude leerá este archivo y seguirá desde ese paso.

### Leyenda
- `[ ]` pendiente · `[x]` hecho · `[~]` en curso
- 🔶 decisión por defecto, por confirmar · ✅ decisión tomada · ⏳ dato pendiente
- **P#** tarea de la pista paralela de infraestructura

---

# Parte I — Marco del plan

## 1. Reglas de trabajo (mentoría)

1. **Claude no crea, modifica ni borra archivos del proyecto, y no ejecuta comandos.** Entrega todo en el chat. Los archivos los creas tú y los comandos los ejecutas tú. Claude solo lee archivos cuando le pides revisar algo.
2. **Una fase a la vez y, dentro de ella, un paso a la vez.** Después de cada paso, Claude espera tu **"listo"** (o un error pegado). Después de cada fase, espera tu **"siguiente"**.
3. **Formato de cada paso:** Objetivo · Por qué (con enlace a la documentación oficial) · Seguridad (OWASP/ASVS) · Comandos · Código por secciones (ruta exacta, si el archivo es nuevo o se modifica y dónde va cada sección) · Cómo verificar.
4. **Si pegas un error:** primero la causa, después la corrección.
5. **Si te equivocas:** Claude te lo dice directo y explica por qué.
6. **Patrones repetidos:** la primera vez, el código completo; la segunda, solo la especificación, y tú lo escribes.
7. **Al cerrar cada fase:** (a) checklist, (b) 3 preguntas, (c) hallazgos de la auditoría resueltos, (d) controles OWASP/ASVS con un ataque que puedas ejecutar, (e) mensaje de commit.
8. **Nunca se inventan datos de la ONG.** Lo pendiente vale `null` y su sección no se muestra.
9. **Git siempre en una rama, nunca en HEAD desacoplado.**

### Ciclo de cada paso
```
 Claude entrega el paso
        │
        ▼
 Tú creas los archivos y ejecutas los comandos
        │
        ├── "listo" ──────────► revisión (si la pides)
        └── error pegado ──► causa → corrección
                                   │
                                   ▼
                    commit sugerido → siguiente paso
```

## 2. Decisiones

| Tema | Decisión | Estado |
|---|---|---|
| Arquitectura | Monorepo + patrón BFF. La API es interna y no tiene CORS | ✅ |
| Acceso a datos | ADO.NET puro con Npgsql, sin ORM ni micro ORM | ✅ |
| Contenido | Markdown renderizado en el servidor, sin HTML crudo | ✅ |
| Carrusel | Propio con CSS scroll-snap | ✅ |
| Consent Mode | v2 básico: nada de Google antes de aceptar | ✅ |
| Formulario sin JS | Honeypot + límite de envíos por IP | ✅ |
| Servicios | Cloudflare R2, Resend y Turnstile | ✅ |
| Repositorio | Rama `nextjs-dotnet` en el mismo repositorio | ✅ |
| DNS | Lo controla el desarrollador. Se mueve a Cloudflare (P1) | ✅ / 🔶 mover |
| .NET | 10 LTS | 🔶 |
| Autenticación | Endpoints propios + `SignInManager` + `AddBearerToken`, sin `/register` | 🔶 |
| Validación | Nativa de .NET 10 | 🔶 |
| SQL | En el código, en clases `*Queries` | 🔶 |
| Concurrencia optimista | Columna `version` | 🔶 |
| Imágenes en .NET | SkiaSharp (MIT) | 🔶 |
| Pruebas con BD | Testcontainers | 🔶 |
| VPS | Vultr Santiago o Hetzner EE. UU., según la Ley 29733 | 🔶 |
| CSP | Lista de dominios y hashes en lo público, nonce en `/admin` | 🔶 |
| Campañas finalizadas | Públicas | 🔶 |
| Quién publica | Solo el desarrollador: un administrador | 🔶 |
| Gestor de paquetes | npm con `save-exact` | 🔶 |
| CSS | Propio (tokens + CSS Modules), sin Tailwind | 🔶 |
| Node | 24 LTS ⚠️ | 🔶 |
| PostgreSQL | 18 ⚠️ (con `uuidv7()` nativo) | 🔶 |
| Despliegue temprano a staging | Al final de la Fase 3 | 🔶 |
| Correo provisional | `[PENDIENTE: correo provisional]` | ⏳ antes de F8 |
| Alojamiento actual y MX del dominio | `[PENDIENTE]` | ⏳ antes de P1 |

### Por qué mover el DNS a Cloudflare
1. El dominio propio de R2 (`img.misiondediosperu.com`) **exige** que la zona esté en Cloudflare.
2. Turnstile y Resend se configuran con menos fricción.
3. Más adelante se puede activar el proxy de Cloudflare para tener caché y protección contra DDoS.
4. Permite emitir tokens para el reto DNS de Caddy.

## 3. Datos de la ONG

| Dato | Valor | Estado |
|---|---|---|
| WhatsApp | +51 986 242 387 | ✅ |
| YouTube | https://www.youtube.com/@MISIONDEDIOS2012 | ✅ |
| Año de fundación | 2011 | ✅ |
| Correo institucional | — | ⏳ |
| Dirección exacta | — | ⏳ |
| Jóvenes becados | — | ⏳ |
| Campañas médicas realizadas | — | ⏳ |
| Empresas patrocinadoras | — | ⏳ |
| ID del video destacado | — | ⏳ |

Cuando la ONG confirme un dato, se carga desde `/admin` (F7.10) y la sección aparece sola.

## 4. Estrategia de ramas y versiones

```
main ─────────────●──────────────────────────────────────────●── go-live: merge + tag v1.0.0
 (sitio estático)  \                                        /
                    nextjs-dotnet ──●─────●─────●─────●────●    integración; CI en cada PR
                                   / \   / \   / \
                    feat/f1-api-base  feat/f2-web-base  …       una rama por fase
```

- **Conventional Commits:** `feat:`, `fix:`, `chore:`, `docs:`, `test:`, `ci:`, `refactor:`, `perf:`, `build:`. El ámbito indica el proyecto: `feat(api): …`, `feat(web): …`, `feat(db): …`.
- **PR de `feat/*` a `nextjs-dotnet`, aunque trabajes solo:** así el CI valida cada cambio. Se fusiona con *squash*.
- **Un tag por fase:** `v0.1.0` al terminar la Fase 1, `v0.2.0` al terminar la Fase 2… El go-live es `v1.0.0`.

## 5. Entornos

| Entorno | Cómo corre | Para qué |
|---|---|---|
| Desarrollo | Postgres en Docker; API (`dotnet watch`) y web (`next dev`) en tu máquina | Recarga en caliente, ciclo rápido |
| Integración local | `docker compose up` con los 4 servicios | Probar como en producción |
| CI | GitHub Actions con Testcontainers y Compose | Build, pruebas, auditoría de dependencias, secretos y ZAP |
| Staging | VPS, `staging.misiondediosperu.com`, `noindex` y autenticación básica | Despliegue temprano desde F3 |
| Producción | VPS, `www.misiondediosperu.com` | Go-live en F10 |

## 6. Definición de "terminado" (aplica a cada fase)

- [ ] Compila sin advertencias: `TreatWarningsAsErrors` en .NET y `tsc --noEmit` + ESLint en la web.
- [ ] Pruebas en verde, en local y en CI.
- [ ] Sin secretos en el repositorio (gitleaks).
- [ ] `npm audit` y `dotnet list package --vulnerable` sin hallazgos altos ni críticos.
- [ ] Recorrido con teclado de lo construido: foco visible y orden lógico.
- [ ] Decisiones nuevas registradas en `docs/adr/`.
- [ ] Hallazgos y controles ASVS de la fase marcados en `docs/trazabilidad.md`.
- [ ] Tag de versión creado.

## 7. Presupuestos de rendimiento

| Métrica | Objetivo | Dónde se mide |
|---|---|---|
| LCP (móvil, 4G simulado) | ≤ 2,0 s | Lighthouse y PageSpeed |
| INP | ≤ 200 ms | Lighthouse y CrUX |
| CLS | ≤ 0,05 | Lighthouse |
| TTFB de una página en caché (ISR) | ≤ 200 ms | DevTools y curl |
| JS en el primer render de las páginas públicas | ≤ línea base de Next.js + 25 KB gz ⚠️ (se mide en F2.18) | Análisis del build |
| API, lectura pública (p95) | ≤ 50 ms | Logs de Serilog |
| API, escritura admin (p95) | ≤ 150 ms | Logs de Serilog |
| Consultas públicas | Usan índice | `EXPLAIN (ANALYZE, BUFFERS)` |
| Lighthouse | ≥ 90 en las 4 categorías | F10 |

**Cómo se logra:**
- Páginas públicas estáticas o ISR, con revalidación por etiquetas.
- JS solo en "islas": menú, carrusel, banner, Turnstile y la mejora del formulario.
- Imágenes AVIF y WebP con `sizes` correctos y precarga solo de la imagen principal (LCP).
- `next/font` con 2 o 3 pesos.
- Un solo pool con `NpgsqlDataSource`, `NpgsqlBatch` para traer campaña y galería en una sola ida, e índices diseñados desde la migración.

## 8. Robustez: cómo se degrada cada pieza

| Si falla… | Comportamiento |
|---|---|
| La API | Las páginas ISR siguen sirviendo la última versión válida. El formulario muestra WhatsApp. `/admin` muestra un error claro |
| Postgres | El health check `ready` falla y Compose reinicia el servicio. La API responde 503 con ProblemDetails, sin detalles |
| Resend | La solicitud ya está guardada. Se reintenta con un `BackgroundService` (outbox) |
| Turnstile | Falla de forma cerrada: rechaza con un mensaje amable y ofrece WhatsApp |
| R2 | La subida falla con 503 y no se publica sin portada válida |
| Doble envío del formulario | Clave de idempotencia + `UNIQUE` en la BD |
| Dos migraciones a la vez | `pg_advisory_lock` en el runner |
| Dos ediciones a la vez | La columna `version` hace que la segunda reciba 409 y la interfaz ofrece recargar |
| Pérdida del VPS | Backups cifrados en R2 y un runbook de restauración probado |

**Timeouts:** `fetch` de Next.js a la API (3 s), comandos SQL (5 s) y `HttpClient` salientes a Resend, Turnstile y R2 (5 s, con reintentos acotados).

## 9. Lo dinámico: qué cambia sin redeploy

- **Campañas:** se publican, editan, despublican y finalizan, y quedan en línea en segundos con `revalidateTag`.
- **`site_config`:** los datos de la ONG se cargan desde `/admin` y su sección aparece sola (I1 e I2).
- **Sitemap y `llms.txt`:** se regeneran con las mismas etiquetas.

## 10. Estimación de esfuerzo

⚠️ Es una estimación. Se recalibra después de F1 con tu ritmo real.

| Fase | Horas |
|---|---|
| F0 Fundamentos y amenazas | 8–12 |
| F1 API base y datos | 22–32 |
| F2 Web base | 22–32 |
| F3 SEO, GEO y staging temprano | 12–18 |
| F4 Dominio de campañas | 16–24 |
| F5 Campañas públicas | 10–16 |
| F6 Autenticación | 22–32 |
| F7 Panel `/admin` | 26–36 |
| F8 Formulario | 12–18 |
| F9 Analítica | 8–12 |
| F10 Endurecimiento y go-live | 20–30 |
| **Total** | **≈ 180–260 h** (unos 4 a 6 meses a 10 h por semana) |

## 11. Hitos

| Hito | Al terminar | Qué demuestra | Estado |
|---|---|---|---|
| H1 | F1 | API + BD + migraciones en local, con CI en verde | [ ] |
| H2 | F3 | Sitio público fijo con paridad respecto al actual y SEO, desplegado en staging | [ ] |
| H3 | F5 | Campañas públicas con datos de prueba (seed) | [ ] |
| H4 | F7 | Panel operativo: se puede publicar una campaña real | [ ] |
| H5 | F9 | Funcionalidad completa | [ ] |
| H6 | F10 | Go-live y Search Console | [ ] |

---

# Parte II — Pista paralela de infraestructura (P)

Son tareas de consola que no bloquean el código, pero tienen fecha límite.

- [ ] **P1 — DNS a Cloudflare** *(antes del fin de F0)*
  - Inventariar los registros actuales (sitio, MX, TXT).
  - Crear la zona en Cloudflare y copiar los registros.
  - Bajar el TTL, cambiar los nameservers en el registrador y verificar.
  - **Verificación:** `dig NS misiondediosperu.com` y el sitio actual sigue funcionando.
- [ ] **P2 — R2** *(antes de F7 y F10)*
  - Bucket `mdp-media`, público con el dominio `img.misiondediosperu.com`.
  - Bucket `mdp-backups`, privado.
  - Tokens de API limitados a cada bucket.
- [ ] **P3 — Resend** *(antes de F8)*
  - Verificar el dominio con SPF, DKIM y DMARC.
  - Crear una API key de solo envío.
- [ ] **P4 — Turnstile** *(antes de F8)*
  - Widget con los hostnames de producción y staging.
  - En desarrollo se usan las claves de prueba de Cloudflare.
- [ ] **P5 — GTM y GA4** *(antes de F9)*
  - Revisar el contenedor `GTM-M4WXFF25` y crear la propiedad GA4.
- [ ] **P6 — VPS** *(antes del fin de F3)*
  - Ubuntu LTS, claves SSH, endurecimiento básico y Docker.
- [ ] **P7 — Search Console** *(antes de F10)*
  - Propiedad de dominio verificada por TXT.
- [ ] **P8 — Legal** *(antes de F8 y del go-live)* ⚠️
  - Política de privacidad revisada.
  - Inscripción del banco de datos ante la ANPD si corresponde.
  - Flujo transfronterizo si el VPS está fuera de Perú.
- [ ] **P9 — Datos de la ONG** *(cuando lleguen)*
  - Se cargan desde `/admin`.

---

# Parte III — Fases y pasos

Formato de cada paso: **ID** — paso · *Entregable* · ✔ Verificación

## FASE 0 — Fundamentos, repositorio y amenazas
**Objetivo:** un repositorio sano, el esqueleto del monorepo con 4 servicios y un modelo de amenazas.
**Rama:** `nextjs-dotnet`.

- [ ] **F0.0** — Confirmar las decisiones 🔶 de la sección 2 · *Tabla cerrada* · ✔ Tu respuesta
- [ ] **F0.1** — Diagnosticar y arreglar HEAD desacoplado sin perder commits · *Repositorio en `main`* · ✔ `git status` dice `On branch main`
- [ ] **F0.2** — Commit de lo pendiente en `main`: número de WhatsApp y los documentos (auditorías, análisis y este plan) · *1 o 2 commits* · ✔ `git status` limpio
- [ ] **F0.3** — Crear la rama `nextjs-dotnet` con `.gitattributes`, `.editorconfig`, `.gitignore` y la renormalización de fines de línea · *Commit `chore:`* · ✔ Sin avisos LF/CRLF
- [ ] **F0.4** — Mover el sitio estático a `/legacy` (referencia e imágenes; se elimina en el go-live) · *Commit* · ✔ Abre desde `/legacy`
- [ ] **F0.5** — Fijar las herramientas: `global.json`, `.nvmrc`, `engines` y `.npmrc` (`save-exact`) · *Archivos de versión* · ✔ `dotnet --version` y `node -v` coinciden
- [ ] **F0.6** — Estructura del monorepo: `/web`, `/api`, `/api.Tests`, `/db/{migrations,roles}`, `/deploy`, `/docs/{adr}` · *Carpetas con README* · ✔ El árbol coincide
- [ ] **F0.7** — ADRs de las decisiones de F0.0 y copia de este plan a `docs/` · *`docs/adr/0001…`* · ✔ Cada ADR con contexto, decisión y consecuencias
- [ ] **F0.8** — Docker Compose, esqueleto: `postgres` (health check y volumen), `api` y `web` de prueba, y `caddy`. Redes `edge` y `backend` (**internal**). Solo Caddy publica puertos · *`docker-compose.yml` + `compose.override.yml`* · ✔ `docker compose ps` en verde y `docker compose port` muestra solo Caddy
- [ ] **F0.9** — Modelo STRIDE: diagrama de flujo de datos con fronteras de confianza, amenazas por componente y casos de abuso (spam, robo de la cuenta admin, archivo malicioso, ocupación de slugs, fuga de datos de patrocinadores), cada uno con su control y su fase · *`docs/threat-model.md`* · ✔ Cada amenaza con control y fase
- [ ] **F0.10** — Teoría: el patrón BFF y el flujo completo de una petición · *—* · ✔ Preguntas de cierre
- [ ] **F0.11** — CI mínimo: build de las dos partes, gitleaks y `dependabot.yml` · *`.github/workflows/ci.yml`* · ✔ El primer PR en verde
- [ ] **F0.12** — Matriz de trazabilidad: hallazgos de la auditoría y ASVS → fase → estado · *`docs/trazabilidad.md`* · ✔ Todos asignados
- [ ] **P1** — DNS a Cloudflare

**Resuelve:** HEAD desacoplado y fines de línea.
**OWASP:** A06 (STRIDE) · A03 (versiones fijadas, Dependabot) · A02 (red interna, puertos).
**Commit de cierre:** `chore: estructura del monorepo, compose base y modelo de amenazas`

## FASE 1 — API base y acceso a datos
**Objetivo:** una API segura y observable, migraciones con un runner propio y la primera funcionalidad completa (`SiteConfig`).
**Rama:** `feat/f1-api-base`.

- [ ] **F1.1** — Solución y proyectos: `Mdp.Api`, `Mdp.Migrator` (consola) y `Mdp.Api.Tests` · ✔ `dotnet build`
- [ ] **F1.2** — Gobierno de paquetes: `Directory.Build.props` (Nullable, `TreatWarningsAsErrors`, analizadores), `Directory.Packages.props` (versiones exactas), `nuget.config` con Package Source Mapping y lockfiles · ✔ `dotnet restore --locked-mode`
- [ ] **F1.3** — Estructura por funcionalidad: `Features/{Campaigns,Sponsors,Auth,Media,SiteConfig}`, `Infrastructure/{Data,Http,Security}` y `Common/{Errors,Logging}` · ✔ Compila
- [ ] **F1.4** — Configuración y secretos: Options con `ValidateOnStart`, `user-secrets` en desarrollo y secretos en Compose · ✔ La API no arranca si falta un secreto, y lo dice claramente
- [ ] **F1.5** — Roles de Postgres `mdp_owner`, `mdp_migrator` y `mdp_app`, con `ALTER DEFAULT PRIVILEGES`, `USAGE` sobre secuencias y `REVOKE` en `public` · *`db/roles/00_roles.sql`* · ✔ `mdp_app` no puede hacer `CREATE TABLE`
- [ ] **F1.6** — Runner de migraciones: `schema_migrations` (versión, nombre, checksum SHA-256, fecha y duración), `pg_advisory_lock`, una transacción por script, marcador `-- mdp:no-transaction` y error si cambia el checksum · ✔ Cambiar un script ya aplicado detiene el runner
- [ ] **F1.7** — `0001_init.sql`: esquema `app`, `site_config` y `audit_log` con `CHECK`, longitudes e índices · ✔ Se aplica en un contenedor nuevo
- [ ] **F1.8** — El migrador como servicio de Compose de ejecución única; la API arranca después (`service_completed_successfully`) · ✔ Arranque en orden
- [ ] **F1.9** — `NpgsqlDataSource` singleton con `Application Name`, `Command Timeout`, tamaño de pool y auto-preparado · ✔ Log de arranque
- [ ] **F1.10** — Helper mínimo: `QueryListAsync`, `QuerySingleOrDefaultAsync`, `ExecuteAsync` e `InTransactionAsync`. Mapeo manual con un delegado y `GetOrdinal` fuera del bucle. **Sin reflexión** · ✔ Pruebas del helper
- [ ] **F1.11** — Errores: `IExceptionHandler` + ProblemDetails. `SqlState` 23505 → 409, 23503 → 409, 23514 → 400 y 57014 → 503. Sin detalles internos · ✔ 23505 forzado → 409 limpio
- [ ] **F1.12** — Serilog en JSON, `X-Correlation-Id` (aceptado solo con API key válida), log de peticiones con duración y política para no registrar datos personales · ✔ Una petición se sigue por su ID
- [ ] **F1.13** — Esquema `ApiKey` con comparación en tiempo constante. Políticas `WebClient` y `Admin`. **`FallbackPolicy` = `Admin`** · ✔ Sin key → 401; endpoint no declarado → cerrado
- [ ] **F1.14** — IP real: `X-Client-IP` se acepta solo con API key válida; por qué `ForwardedHeaders` no basta · ✔ Pruebas con y sin key
- [ ] **F1.15** — Rate limiter nativo con políticas `public-read`, `sponsor-submit` y `auth-login`, por IP real · ✔ Ráfaga → 429 con ProblemDetails
- [ ] **F1.16** — Health checks `/health/live` y `/health/ready` (BD), solo en la red interna · ✔ `healthy` en Compose
- [ ] **F1.17** — OpenAPI solo en desarrollo y archivos `.http` · ✔ En producción `/openapi` → 404
- [ ] **F1.18** — Primera funcionalidad completa: `GET /site-config` con `SiteConfigQueries` y seed (pendientes en `NULL`) · ✔ 200 con `email: null`
- [ ] **F1.19** — Pruebas con Testcontainers + migrador: checksum alterado, `site-config`, 401, 409 y 429 · ✔ `dotnet test` en verde, en local y en CI
- [ ] **F1.20** — Dockerfile de la API: multi-etapa, imagen mínima, sin root y de solo lectura · ✔ `whoami` ≠ root

**Resuelve:** I2 y la base de I1.
**OWASP:** A01 (deny-by-default) · A02 (OpenAPI solo en desarrollo, sin root) · A03 (Source Mapping, lockfiles) · A05 (parámetros) · A08 (checksums) · A09 (correlation ID, sin datos personales) · A10 (manejo global, fallo cerrado).
**Rendimiento:** p95 de `/site-config` ≤ 20 ms en local.
**Tag:** `v0.1.0` · **Hito H1**

## FASE 2 — Web base Next.js
**Objetivo:** layout, páginas fijas y componentes con la accesibilidad lograda, consumiendo la API desde el servidor.
**Rama:** `feat/f2-web-base`.

- [ ] **F2.1** — `create-next-app` con TypeScript, App Router, ESLint y `src/`, sin Tailwind. `tsconfig` estricto + `noUncheckedIndexedAccess` · ✔ `npm run build`
- [ ] **F2.2** — Teoría aplicada: Server y Client Components, `'use client'` y `server-only`. Estructura `app/(public)`, `app/admin`, `lib/api`, `lib/env` y `components` · ✔ Importar `server-only` en el cliente falla
- [ ] **F2.3** — Variables de entorno validadas con Zod al arrancar · *`lib/env.ts`* · ✔ Sin `API_KEY` → error claro
- [ ] **F2.4** — Cliente HTTP del servidor: API key, `AbortSignal.timeout`, correlation ID, IP reenviada, respuesta validada con Zod y errores tipados · *`lib/api/client.ts`* · ✔ API apagada → error controlado
- [ ] **F2.5** — Caché ⚠️ (Cache Components y etiquetas): `getSiteConfig()` con la etiqueta `site-config` · ✔ La segunda carga no llama a la API
- [ ] **F2.6** — Migrar los tokens y el CSS base del sitio actual: CSS global + CSS Modules · ✔ Mismos colores AA
- [ ] **F2.7** — `next/font`: Plus Jakarta Sans alojada en el sitio, 2 o 3 pesos · ✔ Ninguna petición a `fonts.googleapis.com`
- [ ] **F2.8** — Layout raíz: `lang="es"`, enlace para saltar al contenido, `<main id>` y `scroll-padding-top` · ✔ Tab muestra el enlace
- [ ] **F2.9** — Header + menú (I3): navegación renderizada en el servidor y `<details>`/`<summary>` sin JS. Con JS: foco atrapado, `inert`, scroll bloqueado y Escape · ✔ Navegable con JS desactivado
- [ ] **F2.10** — Footer con año dinámico (M5) y datos de `site-config` · ✔ Año actual
- [ ] **F2.11** — Patrón `<SiSeTiene>` (I1): no se renderiza cuando el dato es `null` · ✔ Sin "CONFIRMAR" en el HTML
- [ ] **F2.12** — Páginas fijas: Inicio, Nosotros, Qué hacemos, Becas SENATI, Preguntas frecuentes, Contacto, Patrocina (estructura) y Privacidad (borrador). Contenido tipado en `/web/content` · ✔ 200 y contenido en el HTML sin JS
- [ ] **F2.13** — Carrusel scroll-snap: diapositivas renderizadas en el servidor; con JS, autoplay, pausa (WCAG 2.2.2), puntos, `prefers-reduced-motion` y pausa fuera de pantalla o con la pestaña oculta · ✔ Sin JS se desliza; con reducir movimiento no avanza
- [ ] **F2.14** — `next/image`: `sizes` y precarga solo de la imagen principal ⚠️ (en Next 16 cambió la API de `priority`) · ✔ LCP correcto
- [ ] **F2.15** — `icon.svg`, `apple-icon.png` de 180×180 y `manifest.ts` (M3) · ✔ Aparecen en `<head>`
- [ ] **F2.16** — `not-found.tsx`, `error.tsx` y `global-error.tsx`, accesibles y sin detalles · ✔ `/no-existe` → 404 propia
- [ ] **F2.17** — Dockerfile web con `output: 'standalone'` y sin root · ✔ El sitio abre a través de Caddy
- [ ] **F2.18** — Línea base de rendimiento y presupuesto de JS · *`docs/perf-baseline.md`* · ✔ Números registrados

**Resuelve:** I1 · I3 · M3 · M5 · la parte de I6 sobre no usar CDN para dependencias propias. Conserva el `<h1>` visible y el contraste AA.
**OWASP:** A05 (sin `dangerouslySetInnerHTML`) · A02 (los secretos nunca llegan al cliente) · A10 (páginas de error, caída de la API controlada).
**Tag:** `v0.2.0`

## FASE 3 — SEO técnico, GEO y LLM SEO, y staging temprano
**Rama:** `feat/f3-seo`.

- [ ] **F3.1** — Metadata API: `metadataBase`, plantilla de títulos, canonical, Open Graph y Twitter · ✔ `view-source:`
- [ ] **F3.2** — `opengraph-image` generada en el build · ✔ Validador OG
- [ ] **F3.3** — `robots.ts` con la política de bots de IA del sitio actual; staging = `Disallow: /` · ✔ Cambia según el entorno
- [ ] **F3.4** — `sitemap.ts` con `lastModified` real (M4) · ✔ XML válido
- [ ] **F3.5** — `llms.txt` como Route Handler desde `site-config` · ✔ Sin datos pendientes ni inventados
- [ ] **F3.6** — Componente JSON-LD seguro (`<` escapado como `<`): NGO, WebSite, BreadcrumbList y FAQPage solo en la página visible de preguntas frecuentes (M1) · ✔ Rich Results Test
- [ ] **F3.7** — GEO y LLM SEO: qué hace que una IA cite una página. **Reescribes Nosotros y Becas SENATI** y Claude revisa · ✔ Criterios cumplidos
- [ ] **F3.8** — Redirecciones 301 de las URLs antiguas (`/index.html` → `/`) · ✔ `curl -I`
- [ ] **P6** — Crear el VPS
- [ ] **F3.9** — Despliegue temprano en staging: Compose en el VPS, Caddy con HTTPS, `noindex` y autenticación básica · ✔ HTTPS y pide credenciales

**Resuelve:** M1 · M4.
**OWASP:** A05 (JSON-LD sin inyección) · A02 (staging no indexable ni público).
**Tag:** `v0.3.0` · **Hito H2**

## FASE 4 — Dominio de campañas en .NET
**Rama:** `feat/f4-campaigns-domain`.

- [ ] **F4.1** — `0002_campaigns.sql`:
  - `campaign`: `uuidv7()`, `CHECK` de estado, fechas coherentes, longitudes, `version`, `created_at`, `updated_at` y `published_at`.
  - `campaign_slug`: PK global e `is_current` con un índice único parcial.
  - `campaign_image`: `alt NOT NULL` con longitud mínima, orden y dimensiones.
  - Índices y `GRANT` a `mdp_app`.
  - ✔ Las inserciones inválidas violan las restricciones.
- [ ] **F4.2** — Generador de slugs: NFD, sin diacríticos, ñ→n, minúsculas, guiones, longitud máxima y palabras reservadas. Pruebas `[Theory]` · ✔ "Campaña de Salud 2027!" → `campana-de-salud-2027`
- [ ] **F4.3** — Unicidad a prueba de concurrencia: `UNIQUE` en la BD + reintento con sufijo ante 23505 · ✔ Prueba con inserciones en paralelo
- [ ] **F4.4** — Consultas públicas: listado, detalle por slug (el antiguo devuelve el canónico para el 301), slugs y sitemap. `status IN ('published','finished')` en el SQL. `NpgsqlBatch` para campaña + galería · ✔ `EXPLAIN` usa índices
- [ ] **F4.5** — Consultas admin: crear, actualizar con `version`, cambio de slug en una transacción, publicar, despublicar, finalizar y borrar · ✔ `version` vieja → 409
- [ ] **F4.6** — `audit_log` en la misma transacción · ✔ Con rollback, tampoco queda el registro
- [ ] **F4.7** — Endpoints `/campaigns` (`WebClient`) y `/admin/campaigns` (`Admin`), con DTOs y validación nativa · ✔ `.http`
- [ ] **F4.8** — Autenticación falsa **solo en pruebas** para `/admin/*` · ✔ Pruebas de admin en verde
- [ ] **F4.9** — Pruebas de seguridad: un borrador nunca sale por la vía pública, slug antiguo, 409, 23505 y sin IDOR · ✔ Verde

**OWASP:** A01 · A04 (restricciones de negocio en la BD) · A05 · A06 (ocupación de slugs) · A09.
**Tag:** `v0.4.0`

## FASE 5 — Páginas públicas de campañas
**Rama:** `feat/f5-campaigns-web`.

- [ ] **F5.1** — `/campanas`: listado con la etiqueta `campaigns` y un estado vacío digno · ✔ HTML estático
- [ ] **F5.2** — `/campanas/[slug]`: `generateStaticParams`, `dynamicParams`, `generateMetadata`, `notFound()` y `permanentRedirect()` ⚠️ (308 frente a 301) · ✔ Slug antiguo redirige, borrador → 404
- [ ] **F5.3** — Markdown en el servidor con `react-markdown`: sin HTML, sin `<img>` en el cuerpo y enlaces con `rel` seguro · ✔ Un `<script>` queda como texto inerte
- [ ] **F5.4** — Galería con `next/image` y `<dialog>` nativo · ✔ Teclado y Escape
- [ ] **F5.5** — JSON-LD por campaña: `Event` (fechas, lugar, `eventStatus`, `organizer`) o `Article`, y BreadcrumbList · ✔ Validador sin errores
- [ ] **F5.6** — El sitemap y `llms.txt` incluyen las campañas · ✔ Aparecen las publicadas y no los borradores
- [ ] **F5.7** — Playwright (solo desarrollo): la campaña se ve, el slug antiguo redirige, el borrador da 404 y la página funciona sin JS · ✔ Verde en CI

**OWASP:** A05 (Markdown seguro) · A01 · A10.
**Tag:** `v0.5.0` · **Hito H3**

## FASE 6 — Autenticación
**Rama:** `feat/f6-auth`.

- [ ] **F6.1** — `0003_identity.sql`: `admin_user`, códigos de recuperación hasheados y clave TOTP protegida con Data Protection
- [ ] **F6.2** — Stores ADO.NET: `IUserStore`, `IUserPasswordStore`, `IUserSecurityStampStore`, `IUserLockoutStore`, `IUserTwoFactorStore`, `IUserAuthenticatorKeyStore`, `IUserTwoFactorRecoveryCodeStore` e `IUserEmailStore`. Una prueba por interfaz · ✔ Verde
- [ ] **F6.3** — `AddIdentityCore` sin roles, contraseñas según ASVS ⚠️, bloqueo de 5 intentos durante 15 min y `AddBearerToken` con acceso corto y refresh que valida el security stamp
- [ ] **F6.4** — Llaves de Data Protection persistidas y protegidas · ✔ Reiniciar la API no cierra la sesión
- [ ] **F6.5** — Seed del admin con el comando `create-admin`, que pide la contraseña por entrada estándar · ✔ Contraseña hasheada
- [ ] **F6.6** — Endpoints `/auth/login` (con 2FA o recuperación), `/auth/refresh`, `/auth/logout` (rota el stamp), `/auth/me` y configuración de 2FA. **Sin `/register`** · ✔ `/auth/register` → 404
- [ ] **F6.7** — Rate limit por IP y por usuario, auditoría y alerta por correo · ✔ 6 intentos → bloqueo + registro + alerta
- [ ] **F6.8** — Next.js: login con Server Action y cookie `__Host-` cifrada, `HttpOnly`, `Secure` y `SameSite=Lax` (`jose` ⚠️) · ✔ No se puede leer desde JS
- [ ] **F6.9** — `proxy.ts` como filtro de `/admin/*` + renovación del token ahí (las Server Components no pueden escribir cookies) · ✔ Renovación transparente
- [ ] **F6.10** — DAL: `requireAdmin()` en cada Server Action y página de admin · ✔ Acción sin sesión → rechazo
- [ ] **F6.11** — Teoría: CSRF en las Server Actions y por qué un bearer no necesita token CSRF
- [ ] **F6.12** — Ataques: fuerza bruta, sin token, token vencido, cookie manipulada, POST desde otro origen y borrador por la vía pública · ✔ Todos fallan

**OWASP:** A07 · A04 · A01 (tres capas) · A09.
**Tag:** `v0.6.0`

## FASE 7 — Panel `/admin`
**Rama:** `feat/f7-admin`.

- [ ] **F7.1** — Layout del admin: navegación, `noindex` y accesible
- [ ] **F7.2** — Listado de campañas con filtro por estado
- [ ] **F7.3** — Crear y editar: Server Action + Zod + `useActionState` (sin JS también), `version` oculta y conflicto 409 · ✔ Edición en dos pestañas → aviso claro
- [ ] **F7.4** — Slug generado desde el título (el servidor manda), editable, con la lista de slugs anteriores
- [ ] **F7.5** — Editor Markdown: `<textarea>` + vista previa renderizada en el servidor
- [ ] **P2** — Buckets de R2
- [ ] **F7.6** — Subida de imágenes: navegador → Route Handler → API `/admin/media` (tamaño, magic bytes, dimensiones, SkiaSharp, WebP sin EXIF, nombre UUID) → R2 · ✔ Un `.exe` renombrado se rechaza; la foto final no tiene EXIF
- [ ] **F7.7** — Galería: orden, texto alternativo obligatorio y borrado. Limpieza diaria de huérfanas · ✔ Huérfana > 24 h → borrada
- [ ] **F7.8** — Publicar, despublicar y finalizar con `revalidateTag` ⚠️ (`updateTag`) · ✔ En línea en segundos
- [ ] **F7.9** — Vista previa `/admin/campanas/[id]/vista-previa` · ✔ Un borrador se ve solo con sesión
- [ ] **F7.10** — Editor de `site_config` · ✔ Cargar el correo → aparece la tarjeta
- [ ] **F7.11** — Solicitudes de patrocinio: keyset, detalle, atendida y borrar
- [ ] **F7.12** — Visor de `audit_log`
- [ ] **F7.13** — Revisión de accesibilidad del panel

**OWASP:** A08 (imágenes) · A01 (SSRF) · A06 · A09.
**Tag:** `v0.7.0` · **Hito H4**

## FASE 8 — Formulario de patrocinio
**Rama:** `feat/f8-sponsors`.

- [ ] **F8.1** — `0004_sponsor_request.sql`: `consent_at`, `policy_version`, idempotencia única, `notified_at`, `handled_at`, IP reducida o hasheada y fecha de retención
- [ ] **F8.2** — `POST /sponsors`: validación, rate limit (más estricto sin token), Turnstile con `remoteip`, timeout y fallo cerrado · ✔ Token inválido → 400; ráfaga → 429
- [ ] **P3 / P4** — Resend y Turnstile
- [ ] **F8.3** — Resend por HTTP (sin SDK) + outbox con `BackgroundService` · ✔ Resend caído → se guarda y se reintenta
- [ ] **F8.4** — Formulario: `<form action>`, honeypot, Turnstile solo en esta página y solo con JS, consentimiento obligatorio y `/patrocina/gracias` con WhatsApp · ✔ Funciona sin JS
- [ ] **F8.5** — Política de privacidad con versión: formulario, WhatsApp, Turnstile, Resend, R2, analítica, ubicación del hosting, derechos ARCO y retención ⚠️ (P8) · ✔ `policy_version` coincide
- [ ] **F8.6** — Trabajo de retención con `TimeProvider` · ✔ Prueba con fecha simulada
- [ ] **F8.7** — Pruebas: honeypot, sin consentimiento, 429, Turnstile inválido, doble envío y flujo sin JS · ✔ Verde

**Resuelve:** I4 · I5 · la parte de C2 que corresponde a la política.
**OWASP:** A06 (spam) · A04 (datos mínimos, retención) · A09 (sin datos personales en los logs).
**Tag:** `v0.8.0`

## FASE 9 — Analítica con consentimiento
**Rama:** `feat/f9-analytics`.

- [ ] **P5** — GTM y GA4
- [ ] **F9.1** — Teoría de Consent Mode v2 básico
- [ ] **F9.2** — Banner propio: "Aceptar" y "Rechazar" con el mismo peso, cookie con la versión, accesible y enlace "Preferencias de cookies" en el footer
- [ ] **F9.3** — `<GoogleTagManager>` de `@next/third-parties`, solo con consentimiento · ✔ **Cero peticiones a Google antes de aceptar**
- [ ] **F9.4** — GA4 configurado dentro de GTM con las comprobaciones de consentimiento · ✔ Tag Assistant
- [ ] **F9.5** — Eventos `sponsor_submit`, `whatsapp_click`, `campaign_view` y `youtube_click`, sin datos personales · ✔ DebugView
- [ ] **F9.6** — Hash del script inline para la CSP (ADR)

**Resuelve:** C1 · C2.
**OWASP:** A02 · A04.
**Tag:** `v0.9.0` · **Hito H5**

## FASE 10 — Endurecimiento, CI completo y go-live
**Rama:** `feat/f10-hardening` → merge a `main`.

- [ ] **F10.1** — VPS endurecido: sin root, solo claves SSH, actualizaciones automáticas, firewall (y la trampa de Docker con `ufw`) · ✔ `nmap`: solo 22 (restringido), 80 y 443
- [ ] **F10.2** — Caddy: HTTPS, HSTS, compresión, `immutable` en `/_next/static` y cabeceras · ✔ securityheaders.com
- [ ] **F10.3** — CSP: lo público con lista y hashes, `/admin` con nonce. Primero Report-Only, después estricta · ✔ Sin violaciones
- [ ] **F10.4** — Compose de producción: imágenes por digest, `read_only`, `cap_drop: ALL`, `no-new-privileges`, límites y secretos en archivos · ✔ `docker inspect`
- [ ] **F10.5** — Decidir el proxy de Cloudflare: Full (strict), `CF-Connecting-IP` y rangos de confianza (ADR) · ✔ La IP real llega al rate limiter
- [ ] **F10.6** — Backups: `pg_dump` diario → `age` → `mdp-backups`, con retención y **simulacro de restauración** · ✔ Restaurado y conteos iguales
- [ ] **F10.7** — CI/CD: pruebas, `npm audit`, `dotnet list package --vulnerable`, gitleaks, GHCR, ZAP baseline y despliegue a staging · ✔ Verde
- [ ] **F10.8** — Monitoreo: disponibilidad, logs y alertas · ✔ Alerta de prueba recibida
- [ ] **F10.9** — Runbooks: restaurar, rotar secretos, actualizar e incidentes · *`docs/runbooks/`*
- [ ] **P7** — Search Console
- [ ] **F10.10** — Go-live: contenido real, sitemap enviado, 301 comprobados y `/legacy` eliminado · *Merge a `main` + `v1.0.0`*
- [ ] **F10.11** — Auditoría final: Lighthouse ≥ 90, ASVS (L1 en lo público, L2 en admin y API) y las dos auditorías hallazgo por hallazgo · *`docs/auditoria-final.md`*

**Resuelve:** I6 y el resto de los pendientes.
**OWASP:** A02 · A03 · A08.
**Tag:** `v1.0.0` · **Hito H6**

---

# Parte IV — Trazabilidad de los hallazgos de la auditoría

| Código | Hallazgo | Fase | Estado |
|---|---|---|---|
| C1 | GTM roto | F9 | [ ] |
| C2 | Analítica sin aviso ni consentimiento | F8 y F9 | [ ] |
| I1 | "CONFIRMAR" visible en producción | F1 y F2 (F7.10) | [ ] |
| I2 | Número de WhatsApp repetido en 5 sitios | F1 y F2 | [ ] |
| I3 | Menú sin JS | F2 | [ ] |
| I4 | Formulario sin JS | F8 | [ ] |
| I5 | Consentimiento y protección contra spam | F8 | [ ] |
| I6 | CDN, SRI y CSP | F2 y F10 | [ ] |
| M1 | FAQPage no visible | F3 | [ ] |
| M2 | `X-UA-Compatible` | F2 (desaparece) | [ ] |
| M3 | Favicon y `apple-touch-icon` | F2 | [ ] |
| M4 | `lastmod` en el sitemap | F3 | [ ] |
| M5 | Año del copyright fijo | F2 | [ ] |
| M6 | Mapa sin dirección exacta | F7.10 (cuando llegue la dirección) | [ ] |
| Git | HEAD desacoplado, fines de línea, commits | F0 | [ ] |

---

# Parte V — Riesgos del proyecto

| Riesgo | Probabilidad | Impacto | Mitigación |
|---|---|---|---|
| Alcance demasiado grande para una sola persona | Alta | Alto | Hitos con valor propio; se puede salir a producción en H2 o H4 |
| Cambios de API en Next.js (caché, `proxy`) | Media | Medio | Avisos ⚠️ por paso y ADRs con la versión usada |
| Depender solo del desarrollador para mantenerlo | Alta | Alto | Runbooks, ADRs y dependencias mínimas |
| Requisitos legales (Ley 29733) | Media | Alto | P8 antes de F8 y antes del go-live |
| Corte del sitio actual al mover el DNS | Baja | Alto | Inventario de registros, TTL bajo y verificación |
| Datos de la ONG que no llegan | Alta | Bajo | Secciones ocultas; se cargan desde `/admin` cuando existan |

---

# Parte VI — Próxima acción

1. **F0.0:** confirmar las decisiones 🔶 ("confirmo todo" o "confirmo salvo X").
2. **¿Aceptas el despliegue temprano en staging al final de la Fase 3?**
3. **Para P1:** ¿dónde está alojado hoy el sitio y el dominio tiene correo (MX)?
4. Escribir **"siguiente"** para empezar con **F0.1** (arreglar HEAD desacoplado).
