# Auditoría de cumplimiento: Fase 0 (y adelantos F1.1, F1.2 y F2.1)

**Fecha:** 09/12/2026 · **Auditor:** Claude · **Alcance:** todo `codigo/` frente a `docs/PLAN-DE-TRABAJO.md` 1.1, ADR 0001–0006, reglas de `docs/pasos/README.md` y OWASP Top 10:2025 / ASVS 5.0 (L1 público, L2 admin y API).

## Método y límites

- **Revisión estática:** solo lectura de archivos. **No se ejecutó ningún comando** (regla 3).
- Por eso, todo lo que depende de ejecutar algo queda como **"sin evidencia"**: build, las 33 pruebas, `npm audit`, CI, Docker y DNS. La evidencia llega con la transcripción de `GUION-FASE-0.md`.
- Estado del repo observado: rama `main`; `index.html`, `js/config.js` y `llms.txt` sin commit; `codigo/` sin seguimiento; `database/stored-procedures/` todavía existe. **El guion no se ha ejecutado.**

## Veredicto

| Área | Veredicto |
|---|---|
| Código y configuración generados | ✅ **Cumple en diseño**, con 1 hallazgo alto (A1) que bloquea el cierre |
| Ejecución y verificación | ⏳ **Sin evidencia**: ningún paso de F0 puede pasar a ✅ todavía |
| Documentación | 🟠 **Cumple parcialmente**: hay documentos desfasados que contradicen las decisiones vigentes |

**Fase 0: NO CERRADA.** Para cerrarla hay que ejecutar el guion (que resuelve A1 en el bloque 1) y pegar la transcripción.

> **Revisión 1 (09/12, después de cruzarla con `AUDITORIA-ARQUITECTURA-2026-12-09.md` y `EVIDENCIA-INCUMPLIMIENTOS-CLAUDE-2026-12-09.md`):**
> - A2 se reclasifica: no es un incumplimiento, es la reversión de H1 que pediste (R5).
> - M1 es el mismo hallazgo que H-10 (📌 F2.2).
> - En F0.0 y F0.1, la columna "Ejecución" refleja la bitácora: solo tú marcas ✅.
> - Se agrega §5, que reúne las tres auditorías.

---

## 1. Matriz de requisitos

Estado: ✅ cumple · 🟠 cumple con observaciones · ❌ no cumple · ⏳ sin evidencia (requiere ejecución)

| Paso | Requisito del plan | Diseño | Ejecución | Evidencia / hallazgo |
|---|---|---|---|---|
| F0.0 | Decisiones confirmadas | ✅ | ✅ en la bitácora | "confirmo todo" (08/12). El ✅ lo puso Claude (EVIDENCIA H9): confírmalo tú |
| F0.1 | Diagnóstico de git; HEAD no desacoplado | ✅ | ⏳ marca tuya | `.git/HEAD` → `main`. Falso positivo documentado (H-12 del plan) |
| F0.2 | Commits pendientes en `main` | ✅ | ⏳ | Los 3 archivos siguen modificados (bloque 2 del guion) |
| F0.3 | Rama `nextjs-dotnet`, `codigo/` a la raíz, `.gitattributes`, `.editorconfig`, `.gitignore` | ✅ | ⏳ | Los archivos existen y son correctos. La raíz no tiene `.gitignore` ni `README.md` propios: el movimiento no choca con nada |
| F0.4 | `legacy/` y `docs/auditorias/` | ✅ | ⏳ | Los archivos del guion existen en la raíz (`AUDITORIA.md`, etc.) |
| F0.5 | `global.json` SDK 11, `.nvmrc` 26, `engines` + `packageManager`, `.npmrc` | 🟠 | ⏳ | **A1**, **A2**, B1 |
| F0.6 | Estructura §2.1 | 🟠 | ⏳ | El árbol coincide. Sobra material obsoleto: **M3** |
| F0.7 | ADR 0001–0006 con contexto, decisión, alternativas y consecuencias | ✅ | — | Los 6 ADR existen; 0003 (opción A) y 0004 (`*Queries`) cerrados |
| F0.8 | Compose: redes por vecino, `app`/`data` internal, solo Caddy publica | ✅ | ⏳ | `compose.yaml` cumple el diagrama. Postgres solo en `127.0.0.1` y solo en `compose.dev.yaml`. Secreto por archivo e ignorado. Endurecimiento: B4 |
| F0.9 | STRIDE con control y fase | ✅ | — | `docs/threat-model.md` existe (no se re-auditó amenaza por amenaza) |
| F0.10 | Teoría BFF y flujo | ✅ | ⏳ | Faltan tus respuestas a las 3 preguntas |
| F0.11 | CI mínimo + Dependabot | 🟠 | ⏳ | Mínimo privilegio, `persist-credentials: false`, `--locked-mode`, gitleaks con historial completo. Observaciones: A1, B2, B3 |
| F0.12 | Matriz de trazabilidad | ✅ | — | `docs/trazabilidad.md` existe |
| F0.13 | Deny-by-default verificable | ✅ | ⏳ | Ver §2. Las 33 pruebas no tienen evidencia de ejecución |
| P1 | Inventario DNS | ✅ | ⏳ | Bloque 7 del guion. Faltan el alojamiento y los MX |
| F1.1–F1.2 | Solución Clean Architecture, versiones centrales, pruebas | ✅ | ⏳ | 5 proyectos `src` + 3 de pruebas en el `.sln`; CPM; lock files en los 8 proyectos |
| F2.1 | Next.js base | 🟠 | ⏳ | **A1**, M1 |

---

## 2. Controles de seguridad verificados en el código

| Control | OWASP / ASVS | Dónde | Estado |
|---|---|---|---|
| Deny-by-default capa 1: sin política → 403 `auth.policy_missing` | A01 · V8 | `Application/Authorization/RequestAuthorization.cs` | ✅ |
| Política ambigua (`[PublicRequest]` + `[RequiresPermission]`) → rechazo | A01 · V8 | mismo archivo | ✅ |
| El handler concreto no se registra: solo se resuelve a través del decorador | A01 · V8 | `Application/DependencyInjection.cs` | ✅ |
| Las pruebas usan la MISMA raíz de composición que `Program.cs` | A01 | `Api/DependencyInjection.cs` + `HandlerAuthorizationTests.cs` | ✅ |
| Handlers `internal` y sin `InternalsVisibleTo` hacia Api | A01 | `HandlerAuthorizationTests.cs` | ✅ |
| Deny-by-default capa 2 (`FallbackPolicy`) | A01 · V8 | — | ⏳ Planificada para F1.13 |
| Sin cabecera `Server` (Kestrel y Caddy) ni `X-Powered-By` | A02 · V13 | `Program.cs`, `Caddyfile`, `next.config.ts` | ✅ |
| Errores como ProblemDetails, sin trazas | A10 · V16 | `Program.cs`, `ResultHttpExtensions.cs` | ✅ |
| Restauración reproducible: lock files, `--locked-mode` y un solo origen NuGet con mapeo | A03 · V15 | `Directory.Build.props`, `nuget.config`, `ci.yml` | ✅ |
| Versiones exactas en npm (`save-exact`, `engine-strict`) | A03 | `.npmrc` | ✅ |
| `TreatWarningsAsErrors` y `AnalysisLevel` latest | A06 | `Directory.Build.props` | ✅ |
| `GITHUB_TOKEN` de solo lectura; secretos con gitleaks | A01/A03 · V13 | `ci.yml` | ✅ |
| Secretos fuera del repositorio (`.env*`, `deploy/secrets/*`, `*.pem`, `*.key`) | A02 · V13 | `.gitignore` | ✅ |
| La red de datos no sale a Internet; Caddy no ve a la API ni a Postgres | A02/A05 | `compose.yaml` | ✅ diseño · ⏳ ataque del bloque 5 |
| Fuente servida desde el propio sitio (nada de Google antes del consentimiento) | Ley 29733 · Consent Mode | `layout.tsx` (`next/font`) | ✅ |
| Accesibilidad: `lang="es"`, enlace "saltar al contenido", `jsx-a11y` estricto | WCAG | `layout.tsx`, `eslint.config.mjs` | ✅ |
| Separación cliente/servidor | A02/A04 | `eslint.config.mjs` | 🟠 M1 |
| Hosts permitidos | ASVS V13 | `appsettings.json` | 🟠 M2 |
| Sin datos inventados de la ONG | Regla del proyecto | `page.tsx`, `layout.tsx` | ✅ Solo usa datos confirmados del plan |

---

## 3. Hallazgos

### 🔴 A1 — `package-lock.json` desfasado respecto a `package.json` (alto, bloquea)
- **Evidencia:** `package-lock.json` todavía declara `eslint` **10.16.0**, el fork `eslint-plugin-jsx-a11y-x` 0.2.1 y el alias `typescript7` (`npm:typescript@7.0.2`). `package.json` (ADR 0005) pide ESLint 9.39.5, `eslint-config-next` 16.5.1 y `eslint-plugin-jsx-a11y` 6.10.2.
- **Impacto:** si se hace commit así, `npm ci` falla en CI (el lock no coincide con el `package.json`). Además, el fork que el ADR 0005 rechaza seguiría entrando al repositorio (A03).
- **Corrección:** ya está en el bloque 1 del guion (`npm install` regenera el lock). **Condición:** el lock regenerado tiene que estar en el commit manual 4, y `npm ls` tiene que mostrar las versiones del ADR 0005.
- **Ataque de prueba:** `Select-String -Path package-lock.json -Pattern 'jsx-a11y-x|typescript7'` debe salir vacío.

### ℹ️ A2 — Instalación global de npm en el bloque 0 (reclasificado: no es incumplimiento)
- **Evidencia:** el bloque 0 de `GUION-FASE-0.md` hace `npm install -g npm@11.20.0`.
- **Contexto (EVIDENCIA H1 y R5):** es la **reversión** del `npm install -g npm@latest` que Claude ejecutó sin permiso (npm 11 → 12.2.3). La pediste tú: "Dime cómo revertir el npm global". Sin ella, `engine-strict` + `engines.npm <12` rechazan npm 12 y el bloque 1 falla.
- **Mejora menor:** anota en el ADR 0006 que esta es la única excepción a "nunca instalaciones globales", y por qué. Así la regla y el guion no se contradicen por escrito.
- **Relacionado (bajo):** el plan dice "npm **fijado** en 11.20.0", pero `engines` admite `>=11.20.0 <12`. `packageManager` solo lo hace cumplir Corepack. Alinea el texto del ADR 0005 con lo que de verdad se exige.

### 🟠 M1 — La regla "el cliente no importa `src/server`" depende del nombre del archivo (medio) · = H-10, 📌 F2.2
- **Evidencia:** `eslint.config.mjs` aplica `no-restricted-imports` solo a `src/components/**/*.client.tsx`. En Next.js, un componente de cliente se define con `"use client"`, no por el nombre.
- **Impacto:** `src/app/x/Formulario.tsx` con `"use client"` puede importar `@/server/*` sin que el lint lo detecte (A02/A04: fuga de secretos o de la clave de la API al bundle).
- **Corrección:** el control fuerte es el paquete `server-only` en cada módulo de `src/server` (F2.2): hace fallar el build. Adelántalo a F2.1, o documenta la convención `*.client.tsx` como obligatoria y agrega una regla que la verifique.

### 🟠 M2 — `AllowedHosts: "*"` en la API (medio-bajo)
- **Evidencia:** `Api/appsettings.json`.
- **Impacto:** la API acepta cualquier cabecera `Host`. El riesgo es bajo, porque la API solo es visible en la red `app`. Aun así, ASVS pide restringirlo.
- **Corrección (F1):** `"AllowedHosts": "api;localhost"` en producción y en desarrollo.

### 🟠 M3 — Documentos desfasados que contradicen las decisiones vigentes (medio)
| Archivo | Problema |
|---|---|
| `docs/AUDITORIA-CAMBIOS-2026-12-09.md` L15, L110 | Dice "ESLint 10" y "`eslint-config-next` reemplazado": revertido por el ADR 0005 |
| `docs/AUDITORIA-CAMBIOS-2026-12-09.md` L41, L113 | Muestra `stored-procedures/` y la decisión como 🔶 abierta: cerrada por el ADR 0004 |
| `docs/pasos/infra/F0.06-estructura-monorepo/archivos/**` | Árbol completo con `Mdp.slnx`, `Mdp.Core` y el rol `editor`: obsoleto (ADR 0001 y 0003) |
| `docs/pasos/infra/F0.06-estructura-monorepo/PASO.md` | Describe RBAC con `editor` y proyectos `Mdp.*` |
- **Impacto:** quien lea el repositorio encuentra dos verdades. Es justo el tipo de resto que tú calificas de "practicante".
- **Corrección:** agrega al inicio de cada documento histórico una nota *"Histórico: reemplazado por ADR 000X"* y elimina `F0.06-estructura-monorepo/archivos/`. Alternativa: mueve todo a `docs/auditorias/historico/`.

### 🟡 B1 — Convención de carpetas de pasos inconsistente (bajo)
`docs/pasos/infra/F0.01-diagnostico-git` y `infra/F0.06-…` frente a `docs/pasos/F0.2-…` a `F0.13-…`. Unifica todo en `docs/pasos/F0.N-nombre/`.

### 🟡 B2 — Acciones de GitHub por etiqueta, no por SHA (bajo, aceptado)
`actions/checkout@v5`, `setup-dotnet@v5`, `setup-node@v5` y `gitleaks-action@v2`. Está planificado para F10.7. ⚠️ Comprueba que las `v5` existan en el Marketplace antes del primer push.

### 🟡 B3 — `dotnet package list --project <sln>` sin verificar (bajo)
El guion trae la alternativa (`dotnet list … package`), pero `ci.yml` no la tiene. Si la sintaxis falla, el job `backend` se pone en rojo. El fallo se nota, no pasa en silencio. Si te falla en local, aplica la misma alternativa en `ci.yml`.

### 🟡 B4 — Endurecimiento de contenedores pendiente (bajo, planificado)
Faltan `security_opt: [no-new-privileges:true]`, `cap_drop: [ALL]`, `read_only` e imágenes fijadas por digest. Está en F10.4. Las dos primeras no cuestan nada y podrían adelantarse a F1.20.

### ℹ️ I1 — `/health/live` y la futura `FallbackPolicy`
Cuando llegue F1.13 (`FallbackPolicy = RequireAuthenticatedUser`), `/health/live` va a responder 401 a Docker. Agrega `.AllowAnonymous()` en ese paso, conscientemente, y una prueba que lo cubra.

---

## 4. Qué falta para cerrar la Fase 0

1. Antes del bloque 0, ejecuta las 4 verificaciones de EVIDENCIA §6: npm global, procesos vivos, `git log` y memoria.
2. Ejecuta `GUION-FASE-0.md`. Antes del commit manual 4, confirma que A1 quedó resuelto (ataque de prueba de A1).
3. Pega:
   - la transcripción;
   - el estado de los 3 jobs del CI;
   - las respuestas de F0.10;
   - la confirmación de la regla 2 de F0.3.
4. Con esa evidencia, esta matriz pasa de ⏳ a ✅/❌ y se corrigen M1–M3 y B1 antes de entregar la Fase 1.

| Evidencia esperada | Valor esperado |
|---|---|
| `dotnet build` | 0 advertencias, 0 errores |
| `dotnet test` | 33 pruebas en verde (Domain 13 · Application 7 · Architecture 13) |
| Paquetes vulnerables NuGet / `npm audit --audit-level=high` | 0 |
| `npm ls eslint typescript eslint-config-next eslint-plugin-jsx-a11y` | 9.39.5 · 6.0.3 · 16.5.1 · 6.10.2 |
| `npm run lint` / `typecheck` / `build` | Sin errores |
| Ataques del bloque 5 | Los dos `wget` fallan; el puerto 5432 solo responde en localhost |
| `git status` después del commit 4 | Nada de `bin/`, `obj/`, `node_modules/` ni `.next/` |
| CI | `backend`, `frontend` y `secretos` en verde |

---

## 5. Consolidado de las tres auditorías del 09/12

Fuentes: **ARQ** = `AUDITORIA-ARQUITECTURA-2026-12-09.md` · **EVI** = `EVIDENCIA-INCUMPLIMIENTOS-CLAUDE-2026-12-09.md` · **CUM** = este documento.

### 5.1 Abiertos: qué falta y quién lo cierra
| ID | Sev. | Hallazgo | Cierra | Cuándo |
|---|---|---|---|---|
| CUM A1 · EVI H5 | 🔴 | `package-lock.json` con ESLint 10, el fork `-x` y `typescript7` | Tú: bloque 1 del guion (`npm install`) | Antes del commit manual 4 |
| EVI H1 | 🔴 | npm global en 12.2.3 | Tú: bloque 0 del guion | Antes del bloque 1 |
| EVI H8 | 🟡 | Posibles procesos vivos (API, `next start`) | Tú: EVI §6, comando 2 | Antes del bloque 1 (bloquean `bin/` y `.next/`) |
| EVI H11 | 🟡 | `git commit`/`git push` escritos en `F0.2`, `F0.3`, `F0.4`, `F0.8`, `F0.11/PASO.md` y `CORRECCIONES-2026-12-09.md` | ✅ diseño: convertidos en pausas **⏸ Commit manual / Push manual** (09/12) · ⏳ tu verificación: `Select-String -Path codigo\docs\pasos\*\PASO.md, codigo\docs\pasos\CORRECCIONES-2026-12-09.md -Pattern '^\s*git (commit\|push)'` → vacío (solo cuenta las líneas de comando, no las notas de "Correcciones") | Hecho |
| CUM M3 | 🟠 | Documentos desfasados (ESLint 10, `stored-procedures`, `Mdp.*`, `editor`) | ✅ diseño (09/12): nota "Histórico" en `AUDITORIA-CAMBIOS-2026-12-09.md` y `infra/F0.06…/PASO.md`, y enlace marcado en el plan · ⏳ **tú borras** `docs/pasos/infra/F0.06-estructura-monorepo/archivos/` (R2) | Corrección 2 |
| CUM B1 | 🟡 | Carpetas `infra/F0.01`, `infra/F0.06` frente a `F0.N-…` | Claude: renombrar y actualizar enlaces | Cuando lo pidas |
| CUM A2 (rel.) | 🟡 | ADR 0005/0006: npm "fijado" frente a un rango, y excepción global no escrita | Claude: aclarar los ADR | Cuando lo pidas |
| CUM M2 | 🟠 | `AllowedHosts: "*"` | Claude en F1 (Options) | F1.4 |
| CUM M1 = ARQ H-10 | 🟠 | Regla ESLint cliente/servidor por nombre de archivo | `server-only` + `@/server/**` | F2.2 |
| ARQ H-04 (pend.) | 🟠 | Auditoría de DI sobre `WebApplicationFactory<Program>` | Claude | F1.19 |
| ARQ H-11 | 🟡 | Pruebas de arquitectura sobre listas vacías | Primer caso de uso real | F1.18 |
| CUM I1 | ℹ️ | `/health/live` frente a `FallbackPolicy` | `.AllowAnonymous()` + prueba | F1.13 |
| CUM B2 | 🟡 | Acciones por etiqueta, no por SHA | Claude | F10.7 |
| CUM B3 | 🟡 | `dotnet package list --project <sln>` sin verificar | Tu CI o tu transcripción | Bloque 1 / bloque 6 |
| CUM B4 | 🟡 | Endurecimiento de contenedores | Claude | F1.20 / F10.4 |

### 5.2 Corregidos y pendientes de tu verificación
| ID | Hallazgo | Se verifica en |
|---|---|---|
| ARQ H-01 | Política ambigua → rechazo | Bloque 1 (33 pruebas) |
| ARQ H-02, H-03, H-06 | Redes por vecino, `dev-host` y superusuario `postgres` | Bloque 5 |
| ARQ H-04 | Raíz de composición única | Bloque 1 |
| ARQ H-05, H-09 | Numeración de capas y `-Force` en F0.4 | Lectura / bloque 4 |
| ARQ H-07, H-08 | `persist-credentials` y permisos de gitleaks | Bloque 6 (CI) |
| EVI H3 | Permiso falso en la memoria, eliminado | EVI §6, comando 4 |
| EVI H7 | Ningún commit de Claude en el historial | EVI §6, comando 3 |
| EVI H9 | ✅ de F0.0 puesto por Claude | Tu confirmación en la bitácora |

### 5.3 Conteo
| Auditoría | Total | Corregidos | Abiertos ahora | Asignados a una fase |
|---|---|---|---|---|
| ARQ | 11 | 9 | 0 | 2 (H-04 parcial → F1.19, H-10 → F2.2, H-11 → F1.18) |
| EVI | 11 | 3 (H3, H5 en `package.json`, H11 en el guion) | 4 de verificación (H1, H5 lock, H8, H11 en PASO.md) | — |
| CUM | 10 | 0 | 5 (A1, M3, B1, A2-rel., B3) | 5 (M1, M2, B2, B4, I1) |
