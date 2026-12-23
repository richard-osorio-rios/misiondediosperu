# Plan de trabajo — Reconstrucción de Misión de Dios Perú (Next.js + ASP.NET Core)

**Versión:** 1.1 · 9 de diciembre de 2026 · **Reemplaza a:** la 1.0 del 8 de diciembre (`/PLAN-DE-TRABAJO.md` en la raíz)
**Documentos relacionados:** [`ARQUITECTURA.md`](ARQUITECTURA.md) · [`adr/`](adr/README.md) · [`threat-model.md`](threat-model.md) · [`trazabilidad.md`](trazabilidad.md) · [`AUDITORIA-CAMBIOS-2026-12-09.md`](AUDITORIA-CAMBIOS-2026-12-09.md) (histórico, no aplicar) · bitácora [`pasos/README.md`](pasos/README.md) · auditorías [`auditorias/`](auditorias/) (05/12 y 08/12; se mueven ahí en F0.4)

> ⚠️ **Puede estar desactualizado.** Antes de cada fase, revisa en la documentación oficial lo marcado con ⚠️: Next.js 16.5, .NET 11, PostgreSQL 18, Node 26, OWASP ASVS 5.0 y el reglamento de la Ley 29733 (D.S. 016-2024-JUS).

---

## Cambios respecto a la 1.0

| # | Tema | 1.0 | 1.1 | Referencia |
|---|---|---|---|---|
| 1 | Reglas de trabajo | Claude no escribe archivos ni ejecuta comandos | **Modo A con control**: Claude escribe solo en `codigo/`, no ejecuta nada sin permiso explícito, cada paso deja un `PASO.md` | ADR 0006 |
| 2 | Estructura | `/web`, `/api`, `/api.Tests`, `/db` | `backend/` (`MisionDeDiosPeru.sln`, 5 proyectos `MisionDeDiosPeru.*`), `frontend/mision-de-dios-peru-web/`, `database/`, `docs/`, `.github/` | §2.1 |
| 3 | Arquitectura del backend | Un proyecto `Mdp.Api` por funcionalidad | Clean Architecture + CQRS propio en 5 proyectos | ADR 0001 |
| 4 | .NET | 10 LTS | **11** (mismo fin de soporte, nov. 2028) | ADR 0002 |
| 5 | Pruebas .NET | xUnit 2 + VSTest, `Mdp.Api.Tests` | xUnit v3 + Microsoft.Testing.Platform; `Domain.UnitTests`, `Application.UnitTests`, `ArchitectureTests` (+ `IntegrationTests` en F1.19) | ADR 0002 |
| 6 | Node / npm | Node 24 | **Node 26 LTS**, **npm 11.20.0** fijado con `packageManager` + `engines` | ADR 0005 |
| 7 | Herramientas del frontend | — | TypeScript 6.0.3, ESLint 9.39.5, `eslint-config-next` 16.5.1 y `eslint-plugin-jsx-a11y` estricto. **Regla: versiones soportadas por el framework** | ADR 0005 |
| 8 | Autorización | "Un administrador"; F6.3 sin roles | RBAC por permisos con deny-by-default en dos capas; **un solo rol inicial: `administrador`** (opción A, 09/12) | ADR 0003 |
| 9 | SQL | Clases `*Queries` 🔶 | ✅ Clases `*Queries`; funciones de PostgreSQL solo con ADR y dentro de migraciones; se elimina `stored-procedures/` | ADR 0004 |
| 10 | Migrador | Proyecto `Mdp.Migrator` en F1.1 | `backend/tools/MisionDeDiosPeru.Migrator` en **F1.6** | §F1 |
| 11 | Repositorio | Rama `nextjs-dotnet` en el mismo repo | Igual, y además **en F0.3 el contenido de `codigo/` pasa a la raíz** de la rama `nextjs-dotnet` | §4 |
| 12 | Hallazgo "HEAD desacoplado" | Pendiente de arreglar | **Falso positivo**: `.git/HEAD` → `main` (F0.1) | trazabilidad G1 |
| 13 | Trazabilidad | Parte IV de este plan | `docs/trazabilidad.md` (auditorías + OWASP + ASVS + STRIDE) | F0.12 |
| 14 | Pasos nuevos | — | F0.13 pruebas de deny-by-default · F10.12 migración a .NET 12 LTS | §F0, §F10 |

---

## 📍 Registro de progreso (actualízalo tú)

| Campo | Valor |
|---|---|
| Fase actual | F0 — Fundamentos, repositorio y amenazas |
| Siguiente paso | Ejecutar `docs/pasos/GUION-FASE-0.md` → Fase 1 completa |
| Última actualización | 09/12/2026 |
| Rama de trabajo | `main` (HEAD **no** está desacoplado). `nextjs-dotnet` se crea en F0.3 |

### Cómo retomar después de un `/clear`
> "Soy el desarrollador de Misión de Dios Perú. Lee `codigo/docs/PLAN-DE-TRABAJO.md` y `codigo/docs/pasos/README.md` y continúa en el paso **F_._** con las reglas de la bitácora."

### Leyenda
- `[ ]` pendiente · `[~]` generado por Claude, falta tu verificación · `[x]` verificado por ti
- 🔶 por decidir · ✅ decidido · ⏳ dato pendiente
- **P#** tarea de la pista paralela de infraestructura

---

# Parte I — Marco del plan

## 1. Reglas de trabajo (ADR 0006)

1. **Modo A con control.** Claude escribe archivos **solo** dentro de `codigo/`.
2. **Comandos:** ninguno sin tu permiso explícito en ese mismo mensaje. **Nunca instalaciones globales.** Claude te da los comandos y tú los ejecutas.
3. **Cada paso** deja `codigo/docs/pasos/F_._-nombre/PASO.md` con: objetivo, por qué (con enlace oficial), seguridad OWASP/ASVS, comandos, tabla de archivos (nuevo/modifica), explicación por secciones, cómo verificar, ataque de prueba y commit sugerido.
4. **Patrón repetido:** la primera vez, el código completo. La segunda, solo especificación y firmas: lo implementas tú y Claude lo revisa.
5. **Bitácora:** Claude marca ⬜. **Solo tú** pasas un paso a ✅.
6. **Versiones (ADR 0005):** las estables que soporta oficialmente el framework, no la última publicada. Ningún fork con poca adopción sin ADR.
7. **⚠️** en todo lo que no se haya verificado en la documentación oficial.
8. **Si pegas un error:** primero la causa, después la corrección.
9. **Al cerrar cada fase:** checklist, 3 preguntas, hallazgos resueltos (`trazabilidad.md`), controles OWASP/ASVS con un ataque ejecutable y mensaje de commit.
10. **Nunca se inventan datos de la ONG.** Lo pendiente vale `null` y su sección no se muestra.
11. **Git siempre en una rama.**

## 2. Decisiones

| Tema | Decisión | Estado | ADR |
|---|---|---|---|
| Arquitectura | Monorepo + patrón BFF. La API es interna y no tiene CORS | ✅ | 0001 |
| Backend | Clean Architecture (Api, Application, Domain, Infrastructure, Shared) + CQRS propio | ✅ | 0001 |
| Acceso a datos | ADO.NET puro con Npgsql; SQL en clases `*Queries`; funciones de BD solo con ADR | ✅ | 0004 |
| .NET | 11 (STS, soporte hasta nov. 2028 ⚠️) | ✅ | 0002 |
| Pruebas .NET | xUnit v3 + Microsoft.Testing.Platform; Testcontainers para la BD | ✅ | 0002 |
| Autorización | RBAC por permisos, deny-by-default en dos capas | ✅ | 0003 |
| Roles iniciales | Solo `administrador`, con todos los permisos. Catálogo de permisos completo para crecer | ✅ | 0003 |
| Autenticación | Endpoints propios + `SignInManager` + `AddBearerToken`, sin `/register` | ✅ | — |
| Validación | Nativa de Minimal APIs | ✅ | — |
| Concurrencia optimista | Columna `version` | ✅ | — |
| Imágenes en .NET | SkiaSharp (MIT) | ✅ | — |
| Node / npm | Node 26 LTS / npm 11.20.0 | ✅ | 0005 |
| Frontend | Next.js 16.5.1, React 19.3.1, TypeScript 6.0.3, ESLint 9.39.5 + `eslint-config-next` | ✅ | 0005 |
| CSS | Propio (tokens + CSS Modules), sin Tailwind | ✅ | — |
| PostgreSQL | 18 ⚠️ (`uuidv7()` nativo) | ✅ | — |
| Contenido | Markdown renderizado en el servidor, sin HTML crudo | ✅ | — |
| Carrusel | Propio con CSS scroll-snap | ✅ | — |
| Consent Mode | v2 básico: nada de Google antes de aceptar | ✅ | — |
| Formulario sin JS | Honeypot + límite de envíos por IP | ✅ | — |
| Servicios | Cloudflare R2, Resend y Turnstile | ✅ | — |
| CSP | Lista de dominios y hashes en lo público, nonce en `/admin` | ✅ | — |
| Campañas finalizadas | Públicas | ✅ | — |
| VPS | Vultr Santiago o Hetzner EE. UU., según la Ley 29733 | ✅ | — |
| Despliegue temprano a staging | Al final de la Fase 3 | ✅ | — |
| Repositorio | Un solo repo; rama `nextjs-dotnet`; contenido de `codigo/` a la raíz en F0.3 | ✅ | — |
| DNS | Lo controla el desarrollador. Se mueve a Cloudflare (P1) | ✅ / 🔶 mover | — |
| Correo provisional | `[PENDIENTE]` | ⏳ antes de F8 | — |
| Alojamiento actual y MX del dominio | `[PENDIENTE]` | ⏳ antes de P1 | — |

### Por qué mover el DNS a Cloudflare
1. El dominio propio de R2 (`img.misiondediosperu.com`) **exige** que la zona esté en Cloudflare.
2. Turnstile y Resend se configuran con menos fricción.
3. Más adelante se puede activar el proxy de Cloudflare para tener caché y protección contra DDoS.
4. Permite emitir tokens para el reto DNS de Caddy.

### 2.1 Estructura del repositorio (rama `nextjs-dotnet`, desde F0.3)

```
/ (raíz del repositorio)
├── backend/
│   ├── MisionDeDiosPeru.sln
│   ├── global.json · Directory.Build.props · Directory.Packages.props · nuget.config
│   ├── src/
│   │   ├── MisionDeDiosPeru.Api/              presentación (Minimal APIs)
│   │   ├── MisionDeDiosPeru.Application/      casos de uso CQRS + autorización
│   │   ├── MisionDeDiosPeru.Domain/           reglas de negocio y permisos
│   │   ├── MisionDeDiosPeru.Infrastructure/   ADO.NET (*Queries), Identity, R2, Resend, Turnstile
│   │   └── MisionDeDiosPeru.Shared/           Result, Error
│   ├── tools/
│   │   └── MisionDeDiosPeru.Migrator/         (F1.6) migraciones y create-admin
│   └── tests/
│       ├── MisionDeDiosPeru.Domain.UnitTests/
│       ├── MisionDeDiosPeru.Application.UnitTests/
│       ├── MisionDeDiosPeru.ArchitectureTests/
│       └── MisionDeDiosPeru.IntegrationTests/  (F1.19)
├── frontend/mision-de-dios-peru-web/          Next.js
├── database/{scripts,migrations}/
├── deploy/                                    (F0.8) Compose y Caddy
├── docs/{adr,pasos,auditorias}/ + ARQUITECTURA, PLAN, threat-model, trazabilidad
├── legacy/                                    (F0.4) sitio estático; se elimina en el go-live
├── .github/{workflows/ci.yml,dependabot.yml}
├── .gitattributes · .editorconfig · .gitignore
└── README.md
```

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

- **Un solo repositorio** (el actual, `richard-osorio-rios/misiondediosperu`). `codigo/` **no** es un repositorio anidado. En F0.3 su contenido pasa a la raíz de `nextjs-dotnet` y el sitio estático a `legacy/` (F0.4). El historial se conserva porque todo ocurre en commits normales.
- **Conventional Commits:** `feat:`, `fix:`, `chore:`, `docs:`, `test:`, `ci:`, `refactor:`, `perf:`, `build:`. Ámbitos: `api`, `web`, `db`, `deploy`, `seguridad`.
- **PR de `feat/*` a `nextjs-dotnet`, aunque trabajes solo:** así el CI valida cada cambio. Se fusiona con *squash*.
- **Un tag por fase:** `v0.1.0` al terminar la Fase 1… El go-live es `v1.0.0`.

## 5. Entornos

| Entorno | Cómo corre | Para qué |
|---|---|---|
| Desarrollo | Postgres en Docker; API (Visual Studio / `dotnet watch`) y web (`npm run dev`) en tu máquina | Recarga en caliente |
| Integración local | `docker compose up` con los 4 servicios | Probar como en producción |
| CI | GitHub Actions con Testcontainers y Compose | Build, pruebas, auditoría de dependencias, secretos y ZAP |
| Staging | VPS, `staging.misiondediosperu.com`, `noindex` y autenticación básica | Despliegue temprano desde F3 |
| Producción | VPS, `www.misiondediosperu.com` | Go-live en F10 |

## 6. Definición de "terminado" (aplica a cada fase)

- [ ] Compila sin advertencias: `TreatWarningsAsErrors` en .NET; `npm run typecheck` + `npm run lint` en la web.
- [ ] Pruebas en verde, en local y en CI (incluye `ArchitectureTests`).
- [ ] Sin secretos en el repositorio (gitleaks).
- [ ] `npm audit` y `dotnet package list --vulnerable --include-transitive` sin hallazgos altos ni críticos.
- [ ] Recorrido con teclado de lo construido: foco visible y orden lógico.
- [ ] Decisiones nuevas registradas en `docs/adr/`.
- [ ] `docs/trazabilidad.md` y `docs/threat-model.md` actualizados.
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

**Cómo se logra:** páginas estáticas o ISR con revalidación por etiquetas · JS solo en "islas" · imágenes AVIF/WebP con `sizes` correctos · `next/font` con 2 o 3 pesos · un solo `NpgsqlDataSource`, `NpgsqlBatch` e índices desde la migración.

## 8. Robustez: cómo se degrada cada pieza

| Si falla… | Comportamiento |
|---|---|
| La API | Las páginas ISR siguen sirviendo la última versión válida. El formulario muestra WhatsApp. `/admin` muestra un error claro |
| Postgres | El health check `ready` falla y Compose reinicia el servicio. La API responde 503 con ProblemDetails, sin detalles |
| Resend | La solicitud ya está guardada. Se reintenta con un `BackgroundService` (outbox) |
| Turnstile | Falla de forma cerrada: rechaza con un mensaje amable y ofrece WhatsApp |
| R2 | La subida falla con 503 y no se publica sin portada válida |
| Doble envío del formulario | Clave de idempotencia + `UNIQUE` en la BD |
| Dos migraciones a la vez | `pg_advisory_lock` en el migrador |
| Dos ediciones a la vez | La columna `version` hace que la segunda reciba 409 y la interfaz ofrece recargar |
| Pérdida del VPS | Backups cifrados en R2 y un runbook de restauración probado |

**Timeouts:** `fetch` de Next.js a la API (3 s), comandos SQL (5 s) y `HttpClient` salientes (5 s, con reintentos acotados).

## 9. Lo dinámico: qué cambia sin redeploy

- **Campañas:** se publican, editan, despublican y finalizan, y quedan en línea en segundos con `revalidateTag`.
- **`site_config`:** los datos de la ONG se cargan desde `/admin` y su sección aparece sola (I1 e I2).
- **Sitemap y `llms.txt`:** se regeneran con las mismas etiquetas.

## 10. Estimación de esfuerzo

⚠️ Es una estimación. Se recalibra después de F1 con tu ritmo real.

| Fase | Horas |
|---|---|
| F0 Fundamentos y amenazas | 8–12 (≈ 60 % generado) |
| F1 API base y datos | 22–32 |
| F2 Web base | 22–32 |
| F3 SEO, GEO y staging temprano | 12–18 |
| F4 Dominio de campañas | 16–24 |
| F5 Campañas públicas | 10–16 |
| F6 Autenticación | 18–28 (un solo rol) |
| F7 Panel `/admin` | 26–36 |
| F8 Formulario | 12–18 |
| F9 Analítica | 8–12 |
| F10 Endurecimiento y go-live | 20–30 |
| **Total** | **≈ 180–260 h** |

## 11. Hitos

| Hito | Al terminar | Qué demuestra | Estado |
|---|---|---|---|
| H1 | F1 | API + BD + migraciones en local, con CI en verde | [ ] |
| H2 | F3 | Sitio público fijo con paridad respecto al actual y SEO, en staging | [ ] |
| H3 | F5 | Campañas públicas con datos de prueba (seed) | [ ] |
| H4 | F7 | Panel operativo: se puede publicar una campaña real | [ ] |
| H5 | F9 | Funcionalidad completa | [ ] |
| H6 | F10 | Go-live y Search Console | [ ] |

---

# Parte II — Pista paralela de infraestructura (P)

- [ ] **P1 — DNS a Cloudflare** *(antes del fin de F0)* ⏳ falta: alojamiento actual y registros MX
  - Inventariar los registros actuales (sitio, MX, TXT) · crear la zona y copiar los registros · bajar el TTL, cambiar los nameservers y verificar.
  - ✔ `dig NS misiondediosperu.com`; el sitio actual sigue funcionando.
- [ ] **P2 — R2** *(antes de F7 y F10)*: bucket `mdp-media` (público, `img.misiondediosperu.com`), `mdp-backups` (privado) y tokens limitados por bucket.
- [ ] **P3 — Resend** *(antes de F8)*: dominio con SPF, DKIM y DMARC; API key de solo envío.
- [ ] **P4 — Turnstile** *(antes de F8)*: widget con hostnames de producción y staging; claves de prueba en desarrollo.
- [ ] **P5 — GTM y GA4** *(antes de F9)*: revisar `GTM-M4WXFF25` y crear la propiedad GA4.
- [ ] **P6 — VPS** *(antes del fin de F3)*: Ubuntu LTS, claves SSH, endurecimiento básico y Docker.
- [ ] **P7 — Search Console** *(antes de F10)*: propiedad de dominio verificada por TXT.
- [ ] **P8 — Legal** *(antes de F8 y del go-live)* ⚠️: política de privacidad revisada, inscripción ante la ANPD si corresponde, flujo transfronterizo si el VPS está fuera de Perú.
- [ ] **P9 — Datos de la ONG** *(cuando lleguen)*: se cargan desde `/admin`.

---

# Parte III — Fases y pasos

Formato: **ID** — paso · *Entregable* · ✔ Verificación. Cada paso deja su `docs/pasos/F_._-nombre/PASO.md`.

## FASE 0 — Fundamentos, repositorio y amenazas
**Objetivo:** un repositorio sano, la estructura definitiva, decisiones registradas y un modelo de amenazas.
**Rama:** `main` hasta F0.2; `nextjs-dotnet` desde F0.3.

- [x] **F0.0** — Confirmar las decisiones · *Tabla cerrada* · ✔ "confirmo todo" (08/12)
- [~] **F0.1** — Diagnosticar git · *`docs/pasos/infra/F0.01-diagnostico-git`* · ✔ `git status` → `On branch main` (HEAD no está desacoplado; la auditoría tenía un falso positivo)
- [~] **F0.2** — Commit en `main` de lo pendiente: WhatsApp (`index.html`, `js/config.js`, `llms.txt`) y los documentos (auditorías, análisis y plan 1.0) · ✔ `git status` limpio salvo `codigo/`
- [~] **F0.3** — Crear `nextjs-dotnet`. **Mover el contenido de `codigo/` a la raíz**, agregar `.gitattributes` (`* text=auto eol=lf`), `.editorconfig` y `.gitignore` raíz, y renormalizar los fines de línea · ✔ Sin avisos LF/CRLF; `backend/`, `frontend/`, `docs/` en la raíz
- [~] **F0.4** — Mover el sitio estático a `legacy/` y las auditorías a `docs/auditorias/` · ✔ Abre desde `legacy/`
- [~] **F0.5** — Fijar las herramientas: `global.json` (SDK 11), `.nvmrc` (26), `engines` + `packageManager` (npm 11.20.0), `.npmrc` (`save-exact`, `engine-strict`) · ✔ `dotnet --version` 11.0.x, `node -v` 26.x, `npm -v` 11.20.0
- [~] **F0.6** — Estructura (§2.1) · ✔ El árbol coincide
- [~] **F0.7** — ADRs 0001–0006 y este plan en `docs/` · ✔ Cada ADR con contexto, decisión, alternativas y consecuencias
- [~] **F0.8** — Docker Compose, esqueleto en `deploy/`: `postgres` (health check y volumen), `api`, `web` y `caddy`. Redes por vecino: `edge` (caddy↔web), `app` **internal** (web↔api), `data` **internal** (api↔postgres) y `egress` (salida de la api). Solo Caddy publica puertos · ✔ `docker compose port` muestra solo Caddy
- [~] **F0.9** — Modelo STRIDE · *`docs/threat-model.md`* · ✔ Cada amenaza con control y fase
- [~] **F0.10** — Teoría: patrón BFF y flujo completo de una petición (incluye las dos capas de deny-by-default) · ✔ Preguntas de cierre
- [~] **F0.11** — CI mínimo · *`.github/workflows/ci.yml` + `dependabot.yml`* · ✔ El primer PR en verde (requiere F0.3)
- [~] **F0.12** — Matriz de trazabilidad · *`docs/trazabilidad.md`* · ✔ Todos asignados
- [~] **F0.13** — 🆕 Deny-by-default verificable: los handlers concretos son `internal` y no se registran solos; `HandlerAuthorizationTests` resuelve todos los handlers del contenedor real · ✔ 9 pruebas de arquitectura nuevas + 2 de política ambigua (33 en total)
- [~] **P1** — DNS a Cloudflare (inventario listo para ejecutar; migración cuando lo decidas)

**Ejecución:** toda la Fase 0 de una vez con `docs/pasos/GUION-FASE-0.md`.
**OWASP:** A06 (STRIDE) · A03 (versiones fijadas, Dependabot) · A02 (red interna, puertos) · A01 (deny-by-default).
**Commit de cierre:** `chore: estructura del monorepo, compose base, CI y modelo de amenazas`

## FASE 1 — API base y acceso a datos
**Objetivo:** una API segura y observable, migraciones con un migrador propio y la primera funcionalidad completa (`SiteConfig`).
**Rama:** `feat/f1-api-base`.

- [~] **F1.1** — Solución `MisionDeDiosPeru.sln` con los 5 proyectos y 3 proyectos de pruebas · ✔ `dotnet build` sin advertencias
- [~] **F1.2** — Gobierno de paquetes: `Directory.Build.props`, `Directory.Packages.props`, `nuget.config` con Source Mapping y lockfiles · ✔ `dotnet restore --locked-mode`
- [~] **F1.3** — Capas: `Shared/Results`, `Domain/{Security,Campaigns}`, `Application/{Abstractions,Authorization,Features}`, `Infrastructure/{Persistence,Identity,Storage,Email,Antibot,Images,Jobs}` (se crean con su primer archivo), `Api/{Endpoints,Security,Common}` · ✔ `ArchitectureTests` en verde
- [ ] **F1.4** — Configuración y secretos: Options con `ValidateOnStart`, `user-secrets` en desarrollo y secretos en Compose · ✔ La API no arranca si falta un secreto
- [ ] **F1.5** — Roles `mdp_owner`, `mdp_migrator` y `mdp_app`, con `ALTER DEFAULT PRIVILEGES` y `REVOKE` en `public` · *`database/scripts/00_roles.sql`* · ✔ `mdp_app` no puede hacer `CREATE TABLE`
- [ ] **F1.6** — `backend/tools/MisionDeDiosPeru.Migrator`: `migrations.schema_migrations` (versión, nombre, checksum SHA-256, fecha y duración), `pg_advisory_lock`, una transacción por script, `-- mdp:no-transaction` y error si cambia el checksum · ✔ Cambiar un script aplicado detiene el migrador
- [ ] **F1.7** — `database/migrations/0001_init.sql`: esquemas `app` y `migrations`, `site_config` y `audit_log` con `CHECK`, longitudes e índices · ✔ Se aplica en un contenedor nuevo
- [ ] **F1.8** — El migrador como servicio de Compose de ejecución única; la API arranca después (`service_completed_successfully`) · ✔ Arranque en orden
- [ ] **F1.9** — `NpgsqlDataSource` singleton en Infrastructure (`Application Name`, `Command Timeout`, pool, auto-preparado) · ✔ Log de arranque
- [ ] **F1.10** — Helper mínimo en `Infrastructure/Persistence`: `QueryListAsync`, `QuerySingleOrDefaultAsync`, `ExecuteAsync` e `InTransactionAsync`. Mapeo manual, **sin reflexión** · ✔ Pruebas del helper
- [ ] **F1.11** — Errores: `IExceptionHandler` + ProblemDetails. `SqlState` 23505 → 409, 23503 → 409, 23514 → 400 y 57014 → 503 · ✔ 23505 forzado → 409 limpio
- [ ] **F1.12** — Serilog en JSON, `X-Correlation-Id` (solo con API key válida) y política sin datos personales · ✔ Una petición se sigue por su ID
- [ ] **F1.13** — Esquema `ApiKey` con comparación en tiempo constante. Políticas `WebClient` y por permiso. **`FallbackPolicy` cerrada: capa 1 del deny-by-default** (la capa 2 es el decorador de F0.13) · ✔ Sin key → 401; endpoint no declarado → cerrado
- [ ] **F1.14** — IP real: `X-Client-IP` solo con API key válida · ✔ Pruebas con y sin key
- [ ] **F1.15** — Rate limiter nativo: `public-read`, `sponsor-submit` y `auth-login`, por IP real · ✔ Ráfaga → 429 con ProblemDetails
- [ ] **F1.16** — Health checks `/health/live` (ya existe) y `/health/ready` (BD), solo en la red interna · ✔ `healthy` en Compose
- [ ] **F1.17** — OpenAPI solo en desarrollo y archivos `.http` · ✔ En producción `/openapi` → 404
- [ ] **F1.18** — Primera funcionalidad completa: `GetSiteConfigQuery` (`[PublicRequest]`) + handler `internal` + `SiteConfigQueries` + endpoint `GET /site-config` + seed (pendientes en `NULL`) · ✔ 200 con `email: null`
- [ ] **F1.19** — `tests/MisionDeDiosPeru.IntegrationTests` con Testcontainers + migrador: checksum alterado, `site-config`, 401, 409 y 429 · ✔ Verde en local y en CI
- [ ] **F1.20** — Dockerfile de la API: multi-etapa, `aspnet:11.0` ⚠️, sin root y de solo lectura · ✔ `whoami` ≠ root

**Resuelve:** I2 y la base de I1.
**OWASP:** A01 · A02 · A03 · A05 · A08 · A09 · A10.
**Rendimiento:** p95 de `/site-config` ≤ 20 ms en local.
**Tag:** `v0.1.0` · **Hito H1**

## FASE 2 — Web base Next.js
**Objetivo:** layout, páginas fijas y componentes accesibles, consumiendo la API desde el servidor.
**Rama:** `feat/f2-web-base`. **Carpeta:** `frontend/mision-de-dios-peru-web/`.

- [~] **F2.1** — Proyecto Next.js 16.5 con TypeScript estricto + `noUncheckedIndexedAccess`, App Router, `src/`, sin Tailwind, `eslint-config-next` + jsx-a11y estricto · ✔ `npm run build`
- [ ] **F2.2** — Server y Client Components, `'use client'` y `server-only`. Estructura `src/app/(public)`, `src/app/admin`, `src/server/{api,auth}`, `src/lib`, `src/components` · ✔ Importar `server-only` en el cliente falla
- [ ] **F2.3** — Variables de entorno validadas con Zod al arrancar · *`src/server/env.ts`* · ✔ Sin `API_KEY` → error claro
- [ ] **F2.4** — Cliente HTTP del servidor: API key, `AbortSignal.timeout`, correlation ID, IP reenviada, respuesta validada con Zod y errores tipados · *`src/server/api/client.ts`* · ✔ API apagada → error controlado
- [ ] **F2.5** — Caché ⚠️ (Cache Components y etiquetas): `getSiteConfig()` con la etiqueta `site-config` · ✔ La segunda carga no llama a la API
- [~] **F2.6** — Tokens y CSS base del sitio actual · ✔ Mismos colores AA
- [~] **F2.7** — `next/font`: Plus Jakarta Sans alojada en el sitio, 3 pesos · ✔ Ninguna petición a `fonts.googleapis.com`
- [~] **F2.8** — Layout raíz: `lang="es"`, enlace para saltar al contenido, `<main id>` y `scroll-padding-top` · ✔ Tab muestra el enlace
- [ ] **F2.9** — Header + menú (I3): `<details>`/`<summary>` sin JS; con JS, foco atrapado, `inert`, scroll bloqueado y Escape · ✔ Navegable con JS desactivado
- [ ] **F2.10** — Footer con año dinámico (M5) y datos de `site-config` · ✔ Año actual
- [ ] **F2.11** — Patrón `<SiSeTiene>` (I1): no se renderiza cuando el dato es `null` · ✔ Sin "CONFIRMAR" en el HTML
- [ ] **F2.12** — Páginas fijas: Inicio, Nosotros, Qué hacemos, Becas SENATI, Preguntas frecuentes, Contacto, Patrocina (estructura) y Privacidad (borrador). Contenido tipado en `src/content` · ✔ 200 y contenido sin JS
- [ ] **F2.13** — Carrusel scroll-snap con pausa (WCAG 2.2.2) y `prefers-reduced-motion` · ✔ Sin JS se desliza
- [ ] **F2.14** — `next/image`: `sizes` y precarga solo de la imagen principal ⚠️ · ✔ LCP correcto
- [~] **F2.15** — `icon.svg` (hecho), `apple-icon.png` 180×180 y `manifest.ts` (M3) · ✔ Aparecen en `<head>`
- [ ] **F2.16** — `not-found.tsx`, `error.tsx` y `global-error.tsx` · ✔ `/no-existe` → 404 propia
- [ ] **F2.17** — Dockerfile web con `output: 'standalone'` (ya configurado) y sin root · ✔ Abre a través de Caddy
- [ ] **F2.18** — Línea base de rendimiento · *`docs/perf-baseline.md`* · ✔ Números registrados

**Resuelve:** I1 · I3 · M3 · M5 · I6 (sin CDN). **OWASP:** A05 · A02 · A10. **Tag:** `v0.2.0`

## FASE 3 — SEO técnico, GEO y LLM SEO, y staging temprano
**Rama:** `feat/f3-seo`.

- [ ] **F3.1** — Metadata API: `metadataBase`, plantilla de títulos, canonical, Open Graph y Twitter
- [ ] **F3.2** — `opengraph-image` generada en el build
- [ ] **F3.3** — `robots.ts` con la política de bots de IA; staging = `Disallow: /`
- [ ] **F3.4** — `sitemap.ts` con `lastModified` real (M4)
- [ ] **F3.5** — `llms.txt` como Route Handler desde `site-config`
- [ ] **F3.6** — Componente JSON-LD seguro: NGO, WebSite, BreadcrumbList y FAQPage solo en la página visible de preguntas frecuentes (M1)
- [ ] **F3.7** — GEO y LLM SEO: **reescribes Nosotros y Becas SENATI** y Claude revisa
- [ ] **F3.8** — Redirecciones 301 de las URLs antiguas
- [ ] **P6** — Crear el VPS
- [ ] **F3.9** — Staging: Compose en el VPS, Caddy con HTTPS, `noindex` y autenticación básica

**Resuelve:** M1 · M4. **OWASP:** A05 · A02. **Tag:** `v0.3.0` · **Hito H2**

## FASE 4 — Dominio de campañas en .NET
**Rama:** `feat/f4-campaigns-domain`.

- [ ] **F4.1** — `database/migrations/0002_campaigns.sql`: `campaign` (`uuidv7()`, `CHECK` de estado, fechas, `version`…), `campaign_slug` (PK global, `is_current`), `campaign_image` (`alt NOT NULL`), índices y `GRANT` · ✔ Las inserciones inválidas violan restricciones
- [ ] **F4.2** — `Domain/Campaigns/Slug` (value object): NFD, sin diacríticos, ñ→n, palabras reservadas. `[Theory]` · ✔ "Campaña de Salud 2027!" → `campana-de-salud-2027`
- [ ] **F4.3** — Unicidad concurrente: `UNIQUE` + reintento con sufijo ante 23505
- [ ] **F4.4** — `CampaignQueries` públicas: `status IN ('published','finished')` en el SQL, `NpgsqlBatch` campaña + galería · ✔ `EXPLAIN` usa índices
- [ ] **F4.5** — Comandos admin (primer patrón completo; los siguientes, solo especificación): crear, actualizar con `version`, cambiar slug, publicar, despublicar, finalizar y borrar · ✔ `version` vieja → 409
- [ ] **F4.6** — `audit_log` en la misma transacción
- [ ] **F4.7** — Endpoints `/campaigns` (`WebClient`) y `/admin/campaigns` (por permiso), DTOs y validación nativa
- [ ] **F4.8** — Autenticación falsa **solo en pruebas**
- [ ] **F4.9** — Pruebas de seguridad: borrador nunca público, slug antiguo, 409, 23505 y sin IDOR

**OWASP:** A01 · A04 · A05 · A06 · A09. **Tag:** `v0.4.0`

## FASE 5 — Páginas públicas de campañas
**Rama:** `feat/f5-campaigns-web`.

- [ ] **F5.1** — `/campanas` con la etiqueta `campaigns` y un estado vacío digno
- [ ] **F5.2** — `/campanas/[slug]`: `generateStaticParams`, `generateMetadata`, `notFound()` y `permanentRedirect()` ⚠️
- [ ] **F5.3** — Markdown en el servidor con `react-markdown`, sin HTML
- [ ] **F5.4** — Galería con `next/image` y `<dialog>`
- [ ] **F5.5** — JSON-LD por campaña (`Event` o `Article`) y BreadcrumbList
- [ ] **F5.6** — Sitemap y `llms.txt` con campañas
- [ ] **F5.7** — Playwright (solo desarrollo)

**OWASP:** A05 · A01 · A10. **Tag:** `v0.5.0` · **Hito H3**

## FASE 6 — Autenticación
**Rama:** `feat/f6-auth`.

- [ ] **F6.1** — `0003_identity.sql`: `app_user`, `role`, `permission`, `role_permission`, `user_role`, códigos de recuperación hasheados y clave TOTP protegida. **Seed (ADR 0003):** el catálogo completo de permisos y un solo rol, `administrador`, con todos
- [ ] **F6.2** — Stores ADO.NET (`IUserStore`, `IUserPasswordStore`, `IUserSecurityStampStore`, `IUserLockoutStore`, `IUserTwoFactorStore`, `IUserAuthenticatorKeyStore`, `IUserTwoFactorRecoveryCodeStore`, `IUserEmailStore`). Una prueba por interfaz
- [ ] **F6.3** — `AddIdentityCore`, contraseñas según ASVS ⚠️, bloqueo de 5 intentos durante 15 min, `AddBearerToken` con acceso corto y refresh que valida el security stamp. **Los permisos del usuario (unión de sus roles) se emiten como claims `perm`**. El código nunca consulta el nombre del rol (ADR 0003)
- [ ] **F6.4** — Llaves de Data Protection persistidas y protegidas
- [ ] **F6.5** — Comando `create-admin` en el Migrator (contraseña por entrada estándar); asigna el rol `administrador`
- [ ] **F6.6** — `/auth/login` (2FA o recuperación), `/auth/refresh`, `/auth/logout` (rota el stamp), `/auth/me` (devuelve los permisos) y configuración de 2FA. **Sin `/register`**
- [ ] **F6.7** — Rate limit por IP y por usuario, auditoría y alerta por correo
- [ ] **F6.8** — Next.js: login con Server Action y cookie `__Host-` cifrada (`jose` ⚠️)
- [ ] **F6.9** — `proxy.ts` como filtro de `/admin/*` + renovación del token
- [ ] **F6.10** — DAL: `requirePermission(permiso)` en cada Server Action y página de admin (capa 3)
- [ ] **F6.11** — Teoría: CSRF en las Server Actions
- [ ] **F6.12** — Ataques: fuerza bruta, sin token, token vencido, cookie manipulada, POST desde otro origen y permiso faltante → 403

**OWASP:** A07 · A04 · A01 (tres capas) · A09. **Tag:** `v0.6.0`

## FASE 7 — Panel `/admin`
**Rama:** `feat/f7-admin`.

- [ ] **F7.1** — Layout del admin: navegación según permisos, `noindex` y accesible
- [ ] **F7.2** — Listado de campañas con filtro por estado
- [ ] **F7.3** — Crear y editar: Server Action + Zod + `useActionState`, `version` oculta y 409
- [ ] **F7.4** — Slug generado por el servidor, editable, con historial
- [ ] **F7.5** — Editor Markdown con vista previa en el servidor
- [ ] **P2** — Buckets de R2
- [ ] **F7.6** — Subida de imágenes → API `/admin/media` (magic bytes, SkiaSharp, WebP sin EXIF, nombre UUID) → R2
- [ ] **F7.7** — Galería: orden, `alt` obligatorio, borrado y limpieza de huérfanas
- [ ] **F7.8** — Publicar, despublicar y finalizar con `revalidateTag` ⚠️ (`updateTag`)
- [ ] **F7.9** — Vista previa de borradores solo con sesión
- [ ] **F7.10** — Editor de `site_config`
- [ ] **F7.11** — Solicitudes de patrocinio (permiso `sponsors.read`)
- [ ] **F7.12** — Visor de `audit_log` (permiso `audit.read`)
- [ ] **F7.13** — Revisión de accesibilidad del panel
- ➖ **F7.14** — Gestión de usuarios y roles: **fuera del alcance** (ADR 0003, opción A). Si algún día hace falta un segundo rol, se agrega con un ADR nuevo junto con las reglas contra la escalada

**OWASP:** A08 · A01 · A06 · A09. **Tag:** `v0.7.0` · **Hito H4**

## FASE 8 — Formulario de patrocinio
**Rama:** `feat/f8-sponsors`.

- [ ] **F8.1** — `0004_sponsor_request.sql`: `consent_at`, `policy_version`, idempotencia, `notified_at`, `handled_at`, IP reducida o hasheada y retención
- [ ] **F8.2** — `SubmitSponsorRequestCommand` (`[PublicRequest]`), rate limit, Turnstile con `remoteip`, timeout y fallo cerrado
- [ ] **P3 / P4** — Resend y Turnstile
- [ ] **F8.3** — Resend por HTTP + outbox con `BackgroundService`
- [ ] **F8.4** — Formulario: `<form action>`, honeypot, Turnstile solo con JS, consentimiento y `/patrocina/gracias`
- [ ] **F8.5** — Política de privacidad con versión ⚠️ (P8)
- [ ] **F8.6** — Retención con `TimeProvider`
- [ ] **F8.7** — Pruebas: honeypot, sin consentimiento, 429, Turnstile inválido, doble envío y sin JS

**Resuelve:** I4 · I5 · C2 (política). **OWASP:** A06 · A04 · A09. **Tag:** `v0.8.0`

## FASE 9 — Analítica con consentimiento
**Rama:** `feat/f9-analytics`.

- [ ] **P5** — GTM y GA4
- [ ] **F9.1** — Teoría de Consent Mode v2 básico
- [ ] **F9.2** — Banner propio accesible ("Aceptar" y "Rechazar" con el mismo peso); decidir Google Maps (trazabilidad A4)
- [ ] **F9.3** — `<GoogleTagManager>` solo con consentimiento · ✔ **Cero peticiones a Google antes de aceptar**
- [ ] **F9.4** — GA4 dentro de GTM con comprobaciones de consentimiento
- [ ] **F9.5** — Eventos sin datos personales
- [ ] **F9.6** — Hash del script inline para la CSP (ADR)

**Resuelve:** C1 · C2. **OWASP:** A02 · A04. **Tag:** `v0.9.0` · **Hito H5**

## FASE 10 — Endurecimiento, CI completo y go-live
**Rama:** `feat/f10-hardening` → merge a `main`.

- [ ] **F10.1** — VPS endurecido (sin root, solo SSH con claves, firewall y la trampa de Docker con `ufw`)
- [ ] **F10.2** — Caddy: HTTPS, HSTS, compresión y cabeceras
- [ ] **F10.3** — CSP: lo público con lista y hashes, `/admin` con nonce. Primero Report-Only
- [ ] **F10.4** — Compose de producción: imágenes por digest, `read_only`, `cap_drop: ALL`, `no-new-privileges`, límites y secretos en archivos
- [ ] **F10.5** — Proxy de Cloudflare: Full (strict), `CF-Connecting-IP` (ADR)
- [ ] **F10.6** — Backups cifrados con `age` + **simulacro de restauración**
- [ ] **F10.7** — CI/CD completo: acciones fijadas por SHA, GHCR, ZAP baseline y despliegue a staging
- [ ] **F10.8** — Monitoreo y alertas
- [ ] **F10.9** — Runbooks: restaurar, rotar secretos, actualizar, incidentes y recuperación del 2FA del administrador
- [ ] **P7** — Search Console
- [ ] **F10.10** — Go-live: merge a `main` + `v1.0.0`, `legacy/` eliminado
- [ ] **F10.11** — Auditoría final: Lighthouse ≥ 90, ASVS (L1 público, L2 admin y API) y hallazgo por hallazgo · *`docs/auditoria-final.md`*
- [ ] **F10.12** — 🆕 Planificar la migración a .NET 12 LTS (nov. 2027) y revisar ESLint 10 / TypeScript 7 cuando `eslint-config-next` los soporte (ADR 0002 y 0005)

**Resuelve:** I6 y el resto. **OWASP:** A02 · A03 · A08. **Tag:** `v1.0.0` · **Hito H6**

---

# Parte IV — Trazabilidad

Se mueve a [`docs/trazabilidad.md`](trazabilidad.md) (F0.12): hallazgos de las dos auditorías, OWASP Top 10:2025, ASVS 5.0 ⚠️ y amenazas STRIDE.

---

# Parte V — Riesgos del proyecto

| Riesgo | Probabilidad | Impacto | Mitigación |
|---|---|---|---|
| Alcance demasiado grande para una sola persona | Alta | Alto | Hitos con valor propio; producción posible en H2 o H4; un solo rol (ADR 0003) |
| Cambios de API en Next.js (caché, `proxy`) | Media | Medio | Avisos ⚠️ por paso y ADRs con la versión usada |
| Depender solo del desarrollador | Alta | Alto | Runbooks, ADRs y dependencias mínimas |
| Requisitos legales (Ley 29733) | Media | Alto | P8 antes de F8 y del go-live |
| Corte del sitio al mover el DNS | Baja | Alto | Inventario, TTL bajo y verificación |
| Datos de la ONG que no llegan | Alta | Bajo | Secciones ocultas; se cargan desde `/admin` |
| 🆕 .NET 11 es STS | Media | Medio | F10.12: migrar a .NET 12 LTS antes de nov. 2028 |
| 🆕 ESLint 9 sin soporte | Media | Bajo | Solo en desarrollo y CI; Dependabot; ADR 0005 |
| 🆕 Herramientas globales que cambian otros proyectos | Baja | Medio | Regla: nunca instalaciones globales (ADR 0006) |

---

# Parte VI — Próxima acción

1. ✅ ADR 0003 decidido: opción A (09/12).
2. Ejecutar `docs/pasos/GUION-FASE-0.md` de una vez y pegar la transcripción.
3. Claude entrega la **Fase 1 completa** en un solo lote.
