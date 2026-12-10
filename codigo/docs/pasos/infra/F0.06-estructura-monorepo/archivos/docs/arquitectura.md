# Arquitectura — Misión de Dios Perú

**Versión:** 1.0 · 8 de diciembre de 2026 · **Paso:** F0.6
**Relacionado:** [`PLAN-DE-TRABAJO.md`](../PLAN-DE-TRABAJO.md) · `docs/adr/` · `docs/threat-model.md` (F0.9)

> ⚠️ **Puede estar desactualizado.** Revisa en la documentación oficial lo marcado con ⚠️: Next.js 16 (`proxy.ts`, Cache Components), .NET 10 (`.slnx`, validación de Minimal APIs) y PostgreSQL 18 (`uuidv7()`).

---

## 1. Principios

| # | Principio | Qué significa en la práctica |
|---|---|---|
| 1 | **Seguro por defecto** | Todo endpoint está cerrado salvo que se abra de forma explícita. Toda acción exige un permiso. Ante la duda, se falla de forma cerrada |
| 2 | **Autorización en el servidor, siempre** | La API es la fuente de verdad. Next.js comprueba para dar buena experiencia y rechazar pronto, nunca como única barrera |
| 3 | **Servidor primero** | El HTML se genera en el servidor (estático o ISR). En el navegador solo hay JS donde aporta: "islas" |
| 4 | **Una sola fuente de verdad** | Los datos de la ONG en `site_config`, los permisos en el catálogo de la API y el esquema en las migraciones |
| 5 | **Mínimas dependencias** | Si la plataforma (.NET, Next.js, PostgreSQL, el navegador) lo resuelve, no se instala nada |
| 6 | **Rendimiento por diseño** | Índices desde la migración, un solo pool de conexiones, sin reflexión al mapear y caché por etiquetas |
| 7 | **Degradación controlada** | Cada dependencia tiene timeout y un comportamiento definido cuando falla (ver la sección 10) |

---

## 2. Vista de contenedores

```
                        Internet
                           │ 443 (TLS)
                    ┌──────▼──────┐
                    │    caddy    │  TLS, HSTS, cabeceras, compresión
                    └──────┬──────┘
             red "edge"    │
                    ┌──────▼──────┐
  Navegador ───────►│     web     │  Next.js (BFF): HTML, Server Actions, Route Handlers
                    │  (Node 24)  │  única pieza que habla con la API
                    └──────┬──────┘
             red "backend" │  (internal: true — sin salida directa a internet desde aquí)
                    ┌──────▼──────┐         ┌───────────────────────────────┐
                    │     api     │────────►│ R2 · Resend · Turnstile (HTTPS)│
                    │  (.NET 10)  │         └───────────────────────────────┘
                    └──────┬──────┘
                    ┌──────▼──────┐
                    │  postgres   │  roles: mdp_owner · mdp_migrator · mdp_app
                    │    (18)     │
                    └─────────────┘
   migrator: contenedor de ejecución única; aplica /db/migrations antes de que arranque la api
```

**Reglas de red:**
- Solo `caddy` publica puertos (80 y 443).
- `api` y `postgres` no tienen `ports:`.
- La red `backend` es `internal: true`. Como la `api` necesita salir a R2, Resend y Turnstile, se conecta además a una red `egress` sin puertos publicados. El detalle se ve en F0.8.

---

## 3. Estructura del monorepo

```
/
├── backend/                      Proyecto .NET autocontenido: Mdp.slnx en su raíz (secciones 4 y 6)
├── frontend/                     Proyecto Next.js autocontenido: package.json en su raíz (sección 5)
├── deploy/                       Caddyfile, Compose de producción y scripts del VPS
├── docs/
│   ├── arquitectura.md           este documento
│   ├── threat-model.md           STRIDE (F0.9)
│   ├── trazabilidad.md           auditoría y ASVS → fase (F0.12)
│   ├── perf-baseline.md          línea base de rendimiento (F2.18)
│   ├── adr/                      decisiones de arquitectura, una por archivo
│   └── runbooks/                 operación: restaurar, rotar secretos, incidentes
├── codigo/                       bitácora de código de referencia (no se compila ni se despliega)
├── legacy/                       sitio estático actual (F0.4; se elimina en el go-live)
├── .github/                      CI (F0.11) y Dependabot
├── docker-compose.yml            servicios base
├── compose.override.yml          ajustes de desarrollo (puerto de postgres, etc.)
├── .editorconfig  .gitattributes  .gitignore  .dockerignore
└── README.md
```

---

## 4. Backend (`/backend`)

### 4.1 Proyectos

```
backend/                          ← raíz del proyecto backend
├── Mdp.slnx                      SOLUCIÓN ⚠️ (formato por defecto en .NET 10)
├── global.json                   versión del SDK
├── Directory.Build.props         Nullable, TreatWarningsAsErrors, analizadores
├── Directory.Packages.props      gestión central de paquetes con versiones exactas (F1.2)
├── nuget.config                  Package Source Mapping, solo nuget.org (F1.2)
├── README.md
├── Dockerfile                    (F1.20)
├── src/
│   ├── Mdp.Core/                 dominio puro: SIN I/O, SIN ASP.NET, SIN Npgsql
│   ├── Mdp.Api/                  host HTTP: endpoints, seguridad, acceso a datos
│   └── Mdp.Migrator/             consola: aplica migraciones y crea usuarios
├── tests/
│   ├── Mdp.Core.Tests/           pruebas unitarias (milisegundos, sin Docker)
│   └── Mdp.Api.Tests/            pruebas de integración (Testcontainers + Postgres real)
└── db/                           SQL (sección 6)
```

**Dependencias permitidas (dirección única):**

```
Mdp.Api ──► Mdp.Core ◄── Mdp.Migrator
   ▲            ▲
   │            │
Mdp.Api.Tests  Mdp.Core.Tests
```

- `Mdp.Core` no referencia nada del proyecto. Así las reglas de negocio (slugs, estados, catálogo de permisos) se prueban en milisegundos.
- `Mdp.Migrator` **no** referencia `Mdp.Api`. Corre con otro usuario de BD (`mdp_migrator`) y no debe cargar el código web.

### 4.2 `Mdp.Core` — reglas de negocio sin infraestructura

```
Mdp.Core/
├── Campaigns/
│   ├── CampaignStatus.cs         borrador · publicada · finalizada, y transiciones válidas
│   ├── CampaignRules.cs          límites (longitudes, fechas coherentes)
│   └── SlugGenerator.cs          título → slug (F4.2)
├── Security/
│   ├── Permissions.cs            catálogo de permisos (fuente de verdad del RBAC)
│   └── SystemRoles.cs            roles del sistema y sus permisos por defecto
└── Common/
    └── Limits.cs                 tamaños máximos compartidos (texto, imágenes)
```

### 4.3 `Mdp.Api` — cortes verticales por funcionalidad

```
Mdp.Api/
├── Program.cs                    solo composición: llama a AddXxx() y MapXxx()
├── appsettings.json              sin secretos
├── appsettings.Development.json
├── Features/                     cada carpeta es autónoma: endpoints + consultas + contratos
│   ├── Campaigns/
│   │   ├── CampaignEndpoints.cs          MapCampaignEndpoints(): grupo público y grupo admin
│   │   ├── CampaignPublicQueries.cs      SOLO publicadas/finalizadas (filtro en el SQL)
│   │   ├── CampaignAdminQueries.cs       escritura con version + audit_log en la transacción
│   │   └── Contracts.cs                  records de petición/respuesta + validación
│   ├── Media/                    subida, validación (magic bytes) y R2
│   ├── Sponsors/                 formulario, Turnstile, outbox de correo y retención
│   ├── SiteConfig/               datos de la ONG (lectura pública, escritura con permiso)
│   ├── Auth/                     login, refresh, logout, 2FA, /auth/me
│   ├── Users/                    gestión de usuarios y roles (RBAC)
│   └── Audit/                    lectura del audit_log
├── Infrastructure/
│   ├── Data/
│   │   ├── DataSourceSetup.cs            NpgsqlDataSource singleton
│   │   ├── Db.cs                         helper mínimo (query, execute, transacción)
│   │   └── PostgresErrorMapper.cs        SqlState → error de negocio
│   ├── Identity/                 stores ADO.NET de Identity + fábrica de claims con permisos
│   ├── Security/
│   │   ├── ApiKeyAuthenticationHandler.cs
│   │   ├── ClientIpResolver.cs           X-Client-IP solo con API key válida
│   │   ├── PermissionRequirement.cs      IAuthorizationRequirement
│   │   ├── PermissionHandler.cs          valida el claim "perm"
│   │   ├── PermissionPolicyProvider.cs   crea la política "perm:<permiso>" bajo demanda
│   │   └── EndpointSecurityExtensions.cs .RequirePermission(Permissions.X)
│   ├── Http/                     clientes salientes: Turnstile, Resend, R2 (timeout + reintentos)
│   ├── Images/                   procesamiento con SkiaSharp
│   └── Jobs/                     BackgroundServices: outbox, huérfanas, retención
├── Common/
│   ├── Errors/                   IExceptionHandler + ProblemDetails
│   ├── Logging/                  Serilog, correlation ID, redacción de datos personales
│   └── Json/                     JsonSerializerContext (System.Text.Json source generation)
└── Dockerfile
```

**Reglas de dependencia dentro de `Mdp.Api`:**

| Desde | Puede usar | No puede usar |
|---|---|---|
| `Features/X` | `Infrastructure/*`, `Common/*`, `Mdp.Core` | Clases de `Features/Y`, salvo sus contratos públicos |
| `Infrastructure/*` | `Common/*`, `Mdp.Core` | `Features/*` |
| `Common/*` | `Mdp.Core` | `Features/*` e `Infrastructure/*` |

**Convenciones:**
- Una clase `*Queries` por funcionalidad, con el SQL en constantes `const string` dentro de la clase. **Sin repositorio genérico.**
- Records inmutables para los contratos. Ninguna entidad sale tal cual a la API.
- Todo método de I/O es `async` y recibe un `CancellationToken`.
- El `TimeProvider` se inyecta, nunca `DateTime.UtcNow` directo, para poder probar la retención y la expiración.

### 4.4 Pipeline HTTP (el orden importa)

```
 1. UseExceptionHandler            → ProblemDetails, nunca un stack trace (A10)
 2. Correlation ID                 → X-Correlation-Id en el log y la respuesta (A09)
 3. Serilog request logging        → método, ruta, estado, duración (sin cuerpo ni datos personales)
 4. UseAuthentication              → esquemas: ApiKey (siempre) + Bearer (admin)
 5. ClientIpResolver               → IP real solo si ApiKey es válida
 6. UseRateLimiter                 → particiona por IP real o usuario (necesita los pasos 4 y 5)
 7. UseAuthorization               → FallbackPolicy + políticas "perm:*"
 8. Endpoints
```

- **No hay `UseCors`** (la API no recibe peticiones del navegador).
- **No hay `UseHttpsRedirection` ni HSTS en la API:** el TLS termina en Caddy y la API solo escucha en la red interna.

### 4.5 Pruebas

```
backend/tests/
├── Mdp.Core.Tests/
│   ├── Campaigns/SlugGeneratorTests.cs
│   └── Security/PermissionsCatalogTests.cs     cada rol del sistema usa permisos válidos
└── Mdp.Api.Tests/
    ├── Infrastructure/PostgresFixture.cs        Testcontainers + migrador real
    ├── Infrastructure/ApiFactory.cs             WebApplicationFactory
    ├── Security/                                401, 403, 429, IDOR, escalada de privilegios
    └── Features/<X>/                            una carpeta por funcionalidad
```

---

## 5. Frontend (`/frontend`)

### 5.1 Árbol

```
frontend/                         ← raíz del proyecto Next.js
├── package.json  package-lock.json  .npmrc (save-exact)  .nvmrc (Node 24)
├── next.config.ts                output: 'standalone', images.remotePatterns (solo R2), cabeceras
├── tsconfig.json                 strict + noUncheckedIndexedAccess; excluye ../codigo
├── eslint.config.mjs             no-restricted-imports: el cliente no importa src/server
├── .env.example                  nombres de variables, nunca valores
├── Dockerfile  .dockerignore
├── public/
│   └── img/                      imágenes estáticas del sitio (las de las campañas van en R2)
├── e2e/                          Playwright (F5.7)
└── src/
    ├── proxy.ts                  ⚠️ Next 16 (antes middleware.ts): filtro rápido de /admin y renovación del token
    ├── app/
    │   ├── layout.tsx            html lang="es", fuentes, skip link
    │   ├── not-found.tsx  error.tsx  global-error.tsx
    │   ├── robots.ts  sitemap.ts  manifest.ts  icon.svg  apple-icon.png  opengraph-image.tsx
    │   ├── llms.txt/route.ts
    │   ├── (public)/             grupo de rutas: no cambia la URL
    │   │   ├── layout.tsx        header + footer públicos
    │   │   ├── page.tsx          Inicio
    │   │   ├── nosotros/  que-hacemos/  becas-senati/  preguntas-frecuentes/
    │   │   ├── campanas/page.tsx
    │   │   ├── campanas/[slug]/page.tsx
    │   │   ├── patrocina/page.tsx  patrocina/actions.ts  patrocina/gracias/page.tsx
    │   │   ├── contacto/  politica-de-privacidad/
    │   ├── admin/
    │   │   ├── login/page.tsx  login/actions.ts
    │   │   └── (panel)/          todo lo que exige sesión
    │   │       ├── layout.tsx    requireSession() + menú según los permisos
    │   │       ├── page.tsx      escritorio
    │   │       ├── campanas/  campanas/nueva/  campanas/[id]/  campanas/[id]/vista-previa/
    │   │       ├── solicitudes/  configuracion/  usuarios/  auditoria/
    │   │       └── cuenta/seguridad/          contraseña y 2FA
    │   └── api/admin/media/route.ts           subida en streaming → API (evita el límite de 1 MB)
    ├── server/                   ⛔ SOLO servidor: cada archivo empieza con import 'server-only'
    │   ├── env.ts                variables validadas con Zod al arrancar
    │   ├── api/
    │   │   ├── client.ts         fetch a la API: API key, timeout, correlation ID, IP real
    │   │   ├── tags.ts           etiquetas de caché centralizadas
    │   │   └── campaigns.ts  site-config.ts  sponsors.ts  auth.ts  users.ts  …
    │   └── auth/
    │       ├── session.ts        cookie __Host- cifrada (leer, escribir, borrar)
    │       └── dal.ts            requireSession() · requirePermission(p)
    ├── lib/                      código compartido, sin secretos
    │   ├── permissions.ts        tipos de los permisos (espejo del catálogo; prueba de contrato en F6)
    │   ├── schemas/              esquemas Zod compartidos por formularios y acciones
    │   ├── analytics.ts          eventos de dataLayer (sin datos personales)
    │   └── whatsapp.ts           armado del enlace wa.me
    ├── components/
    │   ├── ui/                   primitivas accesibles: Button, Field, Dialog…
    │   ├── layout/               Header, MobileMenu, Footer, SkipLink
    │   ├── public/               HeroCarousel, CampaignCard, Gallery, Markdown, JsonLd, IfPresent
    │   └── admin/                CampaignForm, ImageUploader, PermissionGate…
    ├── content/                  textos de las páginas fijas, tipados
    └── styles/
        ├── tokens.css            colores AA heredados del sitio actual
        └── globals.css
```

### 5.2 Frontera servidor/cliente

| Regla | Cómo se garantiza |
|---|---|
| Los secretos y la API key nunca llegan al navegador | Están solo en `src/server/**` con `import 'server-only'` (el build falla si se importan desde el cliente) + regla de ESLint |
| Componentes de servidor por defecto | Solo llevan `'use client'` los que necesitan estado o eventos del navegador. Se nombran `*.client.tsx` |
| Server Actions con verificación propia | Cada `actions.ts` empieza con `requirePermission()` y valida con Zod **antes** de llamar a la API |
| Sin HTML crudo | `dangerouslySetInnerHTML` solo en `JsonLd`, con serialización segura |

### 5.3 Islas de JavaScript en las páginas públicas

| Isla | Por qué necesita JS |
|---|---|
| `MobileMenu.client.tsx` | Foco atrapado, `inert` y Escape (sin JS funciona con `<details>`) |
| `HeroCarousel.client.tsx` | Autoplay y pausa (sin JS se desliza con scroll-snap) |
| `ConsentBanner.client.tsx` | Guardar la elección y cargar GTM |
| `TurnstileWidget.client.tsx` | Token antibot (sin JS: honeypot + límite) |

Todo lo demás se envía como HTML.

---

## 6. Base de datos (`/backend/db`)

```
backend/db/
├── README.md
├── roles/
│   └── 00_roles.sql              mdp_owner · mdp_migrator · mdp_app (F1.5)
├── migrations/                   0001_init.sql, 0002_…  (inmutables una vez aplicadas)
└── seeds/
    └── dev/                      datos ficticios SOLO para desarrollo (nunca en producción)
```

### 6.1 Esquemas y roles

| Esquema | Contenido | `mdp_app` |
|---|---|---|
| `app` | Tablas del negocio | `SELECT/INSERT/UPDATE/DELETE` **por tabla**, solo lo necesario |
| `migrations` | `schema_migrations` | **Sin acceso** |

| Rol | Uso | Puede |
|---|---|---|
| `mdp_owner` | Dueño de los objetos; nunca se conecta | — |
| `mdp_migrator` | Migrador | DDL (como miembro de `mdp_owner`) |
| `mdp_app` | La API | DML mínimo; nunca DDL |

### 6.2 Convenciones
- Nombres en `snake_case`, en singular: `campaign`, `campaign_slug`.
- Clave primaria `id uuid DEFAULT uuidv7()` ⚠️ (PG 18). Es ordenable por tiempo, así que el índice crece sin fragmentarse y sirve para paginación keyset.
- Fechas en `timestamptz`, siempre UTC.
- Textos como `text` con `CHECK (char_length(x) BETWEEN a AND b)`: el límite vive en la BD (A06).
- Estados con `CHECK (status IN (...))`.
- Concurrencia optimista con `version integer NOT NULL DEFAULT 1`.
- Cada clave foránea tiene su índice.

### 6.3 Tablas previstas

| Tabla | Fase | Nota |
|---|---|---|
| `site_config` | F1 | Una fila; columnas tipadas y `NULL` = pendiente |
| `audit_log` | F1 | Quién, qué, cuándo, IP reducida y correlation ID. Solo `INSERT` para `mdp_app` |
| `campaign`, `campaign_slug`, `campaign_image` | F4 | Slug con unicidad global |
| `app_user`, `user_recovery_code` | F6 | Identity con stores propios |
| `role`, `permission`, `role_permission`, `user_role` | F6 | RBAC (sección 7) |
| `sponsor_request`, `email_outbox` | F8 | Consentimiento, idempotencia y retención |

---

## 7. RBAC — control de acceso basado en roles

> **Cambio de decisión:** el plan decía "un solo administrador, sin roles" (🔶 #11). Se reemplaza por **RBAC con permisos**. Se registra en un ADR en F0.7.

### 7.1 Modelo
```
app_user ──< user_role >── role ──< role_permission >── permission
```
- **Se autoriza por permiso, nunca por rol.** El código pregunta "¿puede `campaigns.publish`?" y no "¿es admin?". Así, cambiar lo que hace un rol no obliga a tocar código.
- **El catálogo de permisos se define en el código** (`Mdp.Core/Security/Permissions.cs`) y se sincroniza a la tabla `permission` con una migración. No se pueden crear permisos desde la interfaz.
- **Los roles del sistema** (`administrador` y `editor`) se crean por migración y no se pueden borrar.

### 7.2 Catálogo inicial de permisos

| Permiso | Qué permite |
|---|---|
| `campaigns.read` | Ver campañas en el panel, incluidos los borradores |
| `campaigns.write` | Crear y editar campañas |
| `campaigns.publish` | Publicar, despublicar y finalizar |
| `campaigns.delete` | Borrar campañas |
| `media.upload` | Subir imágenes |
| `media.delete` | Borrar imágenes |
| `sponsors.read` | Ver solicitudes de patrocinio (**datos personales**) |
| `sponsors.manage` | Marcar como atendida y borrar |
| `siteconfig.write` | Editar los datos de la ONG |
| `users.manage` | Crear usuarios y asignar roles |
| `audit.read` | Ver el registro de auditoría |

### 7.3 Matriz de roles (propuesta; la decides tú)

| Permiso | administrador | editor |
|---|---|---|
| `campaigns.read` / `campaigns.write` | ✅ | ✅ |
| `campaigns.publish` | ✅ | ❌ redacta, el administrador publica |
| `campaigns.delete` | ✅ | ❌ |
| `media.upload` / `media.delete` | ✅ | ✅ |
| `sponsors.read` / `sponsors.manage` | ✅ | ❌ mínimo privilegio sobre datos personales |
| `siteconfig.write` | ✅ | ❌ |
| `users.manage` | ✅ | ❌ |
| `audit.read` | ✅ | ❌ |

### 7.4 Aplicación en tres capas

| Capa | Mecanismo | Si falla |
|---|---|---|
| 1. `proxy.ts` (Next.js) | ¿Hay sesión válida? Si no, redirige a `/admin/login` | Solo experiencia de usuario: **no es seguridad** |
| 2. Server Action / página | `requirePermission('campaigns.publish')` en `server/auth/dal.ts` | Rechaza antes de llamar a la API |
| 3. **API (fuente de verdad)** | `.RequirePermission(Permissions.Campaigns.Publish)` en cada endpoint + `FallbackPolicy` | 403 + registro en `audit_log` |

La interfaz oculta los botones que el usuario no puede usar (`PermissionGate`), pero eso es comodidad, no protección.

### 7.5 Permisos en el token y cómo se revocan
- Al iniciar sesión, la fábrica de claims añade un claim `perm` por cada permiso de los roles del usuario.
- El token de acceso dura poco (15 min ⚠️, se ajusta en F6).
- **Cambiar los roles de un usuario actualiza su security stamp**, así que su siguiente refresh falla y debe volver a iniciar sesión. Un cambio de permisos tarda en aplicarse como máximo lo que dura el token de acceso.

### 7.6 Reglas contra la escalada de privilegios (A01)
- Solo `users.manage` puede asignar roles, y **nadie puede asignar un rol con permisos que no tiene**.
- **No se puede quitar el último administrador activo** (regla en la API y en el SQL). Esto evita quedarse fuera del sistema.
- Un usuario no puede cambiar sus propios roles.
- Todo cambio de roles queda en `audit_log` y genera una alerta por correo.

---

## 8. OWASP Top 10:2025 por componente

| Riesgo | Dónde se resuelve |
|---|---|
| **A01 Broken Access Control** | `FallbackPolicy` + RBAC por permiso (7.4), filtro `status` en el SQL público, sin IDOR (los ID se comprueban contra el permiso), reglas antiescalada (7.6), sin descargar URLs del usuario (SSRF) |
| **A02 Security Misconfiguration** | Caddy (cabeceras), API solo en la red interna, OpenAPI solo en desarrollo, contenedores sin root y de solo lectura, Postgres sin puertos |
| **A03 Supply Chain** | `Directory.Packages.props` + lockfiles + Source Mapping, `save-exact` + `package-lock.json`, Dependabot, imágenes por digest, sin CDN |
| **A04 Cryptographic Failures** | Hasher de Identity, Data Protection con llaves persistidas, cookie `__Host-` cifrada, TLS en Caddy, secretos fuera del repositorio |
| **A05 Injection** | `Db.cs` solo acepta parámetros tipados; lista blanca para `ORDER BY`; Markdown sin HTML; JSON-LD escapado; Zod + validación nativa |
| **A06 Insecure Design** | STRIDE (F0.9), límites en `CHECK`, honeypot + Turnstile + límite de envíos, idempotencia |
| **A07 Authentication Failures** | Sin registro, bloqueo, rate limit en el login, 2FA TOTP, tokens cortos, security stamp |
| **A08 Integrity Failures** | Checksums en las migraciones, magic bytes + recodificación de imágenes, CI con builds reproducibles |
| **A09 Logging & Alerting** | Serilog + correlation ID, `audit_log`, alertas de login y de cambios de roles, redacción de datos personales |
| **A10 Exceptional Conditions** | `IExceptionHandler`, `PostgresErrorMapper`, rollback garantizado, fallo cerrado, `error.tsx` y `not-found.tsx` |

---

## 9. Rendimiento por diseño

| Capa | Técnica |
|---|---|
| Web | Estático/ISR con `revalidateTag`; Server Components; islas mínimas; `next/image` (AVIF/WebP, `sizes`); `next/font` con 2 o 3 pesos; `/_next/static` con caché `immutable` en Caddy |
| API | `NpgsqlDataSource` (pool único), auto-preparado de sentencias, `NpgsqlBatch` (campaña + galería en una ida), mapeo sin reflexión, JSON con source generation |
| BD | Índices diseñados en cada migración, `uuidv7` ordenable, keyset en tablas que crecen, `EXPLAIN` en las consultas públicas |
| Red | Web y API en la misma red Docker (sin TLS ni DNS público entre ellas) y respuestas pequeñas (DTOs, no entidades) |

## 10. Robustez

| Falla | Comportamiento |
|---|---|
| API caída | ISR sirve la última versión; el formulario ofrece WhatsApp; el panel muestra un error claro |
| Postgres caído | `/health/ready` falla, la API responde 503 y Compose reinicia |
| Servicio externo caído | Timeout de 5 s; correo → outbox con reintentos; Turnstile → fallo cerrado; R2 → 503 sin publicar |
| Concurrencia | `version` → 409; `pg_advisory_lock` en el migrador; idempotencia en el formulario |
| Pérdida del VPS | Backups cifrados en R2 + runbook de restauración probado |

---

## 11. Convenciones generales

| Tema | Convención |
|---|---|
| Idioma del código | Inglés: tipos, métodos, tablas y columnas |
| Idioma de las URLs y del contenido | Español sin tildes en las rutas (`/campanas`, `/politica-de-privacidad`) |
| Namespaces .NET | `Mdp.Api.Features.Campaigns`, `Mdp.Core.Security`… |
| Alias TS | `@/` → `frontend/src/` |
| Commits | Conventional Commits con ámbito `api`, `web`, `db` o `infra` |
| Ramas | `nextjs-dotnet` (integración) ← `feat/fN-*` |
