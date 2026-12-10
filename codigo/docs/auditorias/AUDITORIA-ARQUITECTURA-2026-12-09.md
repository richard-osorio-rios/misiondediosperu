# Auditoría de arquitectura: cambios del 09/12/2026

| Campo | Valor |
|---|---|
| Fecha | 09/12/2026 |
| Alcance | Todo lo generado o modificado el 09/12: backend (autorización, DI, pruebas), Compose, CI, archivos raíz (F0.3), frontend (ADR 0005) y documentación (ADR, plan 1.1, PASO.md) |
| Método | Lectura del código fuente archivo por archivo, contrastada con los ADR 0001–0006, `threat-model.md`, OWASP Top 10:2025 y ASVS ⚠️ |
| Limitación | **Nada fue compilado ni ejecutado** (regla de trabajo: el desarrollador ejecuta). Los hallazgos son de diseño y de lectura; la confirmación final la da `GUION-FASE-0.md` |
| Auditor | Claude (revisión del propio trabajo: hay sesgo de autor; por eso cada hallazgo incluye cómo verificarlo) |

**Leyenda de severidad:** 🔴 alta (seguridad o rompe el build) · 🟠 media (contradice la arquitectura o un ADR) · 🟡 baja (robustez o mantenibilidad) · ℹ️ informativo.
**Estado:** ✅ corregido en esta auditoría · 📌 se resuelve en el paso indicado · ⚠️ sin verificar.

---

## 1. Vista de la arquitectura actual

```
                         ┌───────────────────── backend/ (.NET 11) ─────────────────────┐
Navegador ─► Caddy ─► Next.js (BFF) ─► Api ─► Application ─► Domain ─► Shared
             edge     edge + app      app/data/egress   │
                                       │                └─ Authorization: decorador + atributos (deny-by-default)
                                       └─► Infrastructure (ADO.NET/Npgsql, F1.9) ─► PostgreSQL (data, internal)
```

| Regla | Cómo se garantiza | Verificación automática |
|---|---|---|
| Dependencias hacia adentro (Clean Architecture) | Referencias de proyecto | `DependencyRuleTests` (4) |
| Un caso de uso no se ejecuta sin autorización | El handler concreto solo existe dentro del decorador; es `internal`; sin `InternalsVisibleTo` hacia Api | `HandlerAuthorizationTests` (9) |
| Cada caso de uso declara exactamente una política | `[PublicRequest]` XOR `[RequiresPermission]` | ✅ nueva prueba en esta auditoría |
| El código autoriza por permiso, no por rol | `ICurrentUser.HasPermission`; un solo rol (ADR 0003) | `PermissionsCatalogTests` |
| La API no es pública | Red `app` internal, sin `ports` | ✅ corregido en esta auditoría (H-04) |

**Veredicto general:** la arquitectura es coherente con los ADR y el modelo de amenazas. Esta auditoría encontró **2 hallazgos altos, 4 medios y 5 bajos**. Se corrigieron 9; quedan 2 asignados a su fase.

---

## 2. Hallazgos

### 🔴 H-01: Política ambigua resuelta a favor de "público" ✅
- **Dónde:** `Application/Authorization/RequestAuthorization.cs`.
- **Problema:**
  - Un comando con `[PublicRequest]` **y** `[RequiresPermission]` a la vez se trataba como público, porque `IsPublic` se evaluaba primero.
  - Un error de copiar y pegar, como marcar `[PublicRequest]` en un comando de admin, abría la operación a anónimos **sin ningún aviso**.
  - Contradice el principio de fallo cerrado (OWASP A01).
- **Corrección:**
  - Nuevo campo `IsAmbiguous`, que se evalúa antes que todo lo demás, y nuevo error `AuthorizationErrors.AmbiguousPolicy` (403).
  - Pruebas: `Un_comando_publico_y_con_permiso_a_la_vez_se_rechaza_siempre` (con y sin sesión).
  - Prueba de arquitectura `Todo_caso_de_uso_declara_exactamente_una_politica_de_acceso`: detecta en el **CI** tanto la falta de declaración como la ambigüedad. Antes, la falta de declaración solo se detectaba en ejecución (`PolicyMissing`).

### 🔴 H-02: Segmentación de red insuficiente en Compose ✅
- **Dónde:** `deploy/compose.yaml`.
- **Problema:**
  - Había una sola red `backend` compartida por `web`, `api` y `postgres`, y la `api` también estaba en `edge` junto con Caddy.
  - Consecuencias:
    1. **`web` (el servicio más expuesto) alcanzaba Postgres directamente.**
    2. **Caddy alcanzaba la API.** Contradice el patrón BFF (ADR 0001) y la frontera FT2 del modelo de amenazas, que dicen que la API no es pública.
- **Corrección:** redes por vecino:
  - `edge`: caddy ↔ web.
  - `app` (internal): web ↔ api.
  - `data` (internal): api ↔ postgres.
  - `egress`: solo la api.
  - Se agregó un ataque de prueba que demuestra que Caddy no alcanza a Postgres.
- **Verificar:** bloque 5 de `GUION-FASE-0.md`.

### 🟠 H-03: El override de desarrollo no habría publicado Postgres ✅ ⚠️
- **Dónde:** `deploy/compose.dev.yaml`.
- **Problema:** Docker no publica puertos de un contenedor que solo está en redes `internal`. La API en Visual Studio no habría podido conectarse, y el error no habría sido evidente.
- **Corrección:** el override agrega a `postgres` una red puente `dev-host`, solo en desarrollo, y publica en `127.0.0.1:5432`.
- **Verificar:** `Test-NetConnection localhost -Port 5432` → `True`. ⚠️ Comportamiento por confirmar en tu versión de Docker.

### 🟠 H-04: La prueba de deny-by-default revisaba una copia de la composición ✅
- **Dónde:** `ArchitectureTests/Handlers/HandlerAuthorizationTests.cs` y `Api/Program.cs`.
- **Problema:**
  - `RealContainer()` repetía a mano `AddPresentation().AddApplication().AddInfrastructure()`.
  - Si mañana alguien registra un handler directamente en `Program.cs` (`builder.Services.AddScoped<...>()`), la prueba seguiría en verde y el agujero llegaría a producción.
- **Corrección:**
  - Nueva raíz de composición **única**, `AddMisionDeDiosPeru()`, en `Api/DependencyInjection.cs`. La usan `Program.cs` y la prueba.
  - Regla documentada en el código: nada se registra directo en `Program.cs`.
- **Además:** la auditoría construye el contenedor con `ValidateScopes = true`, así que un singleton que capture `ICurrentUser` (scoped) falla en la prueba y no en producción.
- **Pendiente 📌 F1.19:** cuando exista `IntegrationTests`, conviene repetir la auditoría sobre `WebApplicationFactory<Program>`, que es el host real con su configuración, porque F1.4 agrega Options con `ValidateOnStart`.

### 🟠 H-05: Numeración inconsistente de las capas de deny-by-default ✅
- **Dónde:** `F0.10/PASO.md` frente a ADR 0003, ARQUITECTURA y el plan (F1.13 y F6.10).
- **Problema:** F0.10 llamaba "capa 1" al DAL de Next.js, mientras que el ADR y el plan llaman capa 1 a la `FallbackPolicy`, capa 2 al decorador y capa 3 al DAL. En una revisión de seguridad, una numeración ambigua lleva a malentendidos.
- **Corrección:** F0.10 usa la numeración del ADR y muestra aparte el orden en que la petición recorre las capas.

### 🟠 H-06: Superusuario de Postgres con el nombre de un rol de la aplicación ✅
- **Dónde:** `deploy/compose.yaml` (`POSTGRES_USER: mdp_owner`).
- **Problema:** la imagen crea `POSTGRES_USER` como **superusuario**. Llamarlo `mdp_owner` mezclaba el superusuario de arranque con el dueño del esquema que define F1.5 (que debe ser `NOLOGIN` y no superusuario). Es una invitación a que la app termine conectándose como superusuario (OWASP A01/A02).
- **Corrección:** `POSTGRES_USER: postgres`, solo para el arranque. Los roles `mdp_owner` (NOLOGIN), `mdp_migrator` y `mdp_app` siguen en F1.5. También se actualizó `deploy/secrets/README.md`.

### 🟡 H-07: El CI dejaba el token en `.git/config` ✅
- **Dónde:** `.github/workflows/ci.yml`.
- **Problema:** `actions/checkout` guarda por defecto el `GITHUB_TOKEN` en la configuración de git. Cualquier paso posterior, incluidas dependencias de npm con scripts `postinstall`, podría leerlo (A03, cadena de suministro).
- **Corrección:** `persist-credentials: false` en los tres jobs.

### 🟡 H-08: gitleaks en PR con permisos insuficientes ✅ ⚠️
- **Dónde:** job `secretos`.
- **Problema:** con `permissions: contents: read`, gitleaks-action no puede listar los commits del PR ni comentar. El job habría fallado en el primer PR.
- **Corrección:** `pull-requests: read` a nivel del job y `GITLEAKS_ENABLE_COMMENTS: "false"`.
- ⚠️ Confirmar con el primer PR (bloque 6 del guion).

### 🟡 H-09: Choque de carpetas en el guion de F0.4 ✅
- **Problema:** `New-Item -ItemType Directory docs\auditorias` falla si la carpeta ya existe, y existe porque esta auditoría vive ahí.
- **Corrección:** `-Force` en el guion y en `F0.4/PASO.md`.

### 🟡 H-10: La regla ESLint "cliente no importa `src/server`" es débil 📌 F2.2
- **Dónde:** `frontend/.../eslint.config.mjs`.
- **Problema:**
  - Solo aplica a archivos `*.client.tsx`, pero en Next.js un Client Component se define por la directiva `'use client'`, no por el nombre del archivo. Un componente cliente con otro nombre no queda cubierto.
  - ⚠️ El patrón `@/server/*` podría no cubrir rutas de más de un nivel (`@/server/api/client`). Falta verificarlo contra la semántica de `no-restricted-imports`.
- **Decisión:** la regla queda como refuerzo. **El control real es el paquete `server-only`** en cada módulo de `src/server`, que se agrega en F2.2: el build falla si se importa desde el cliente. En F2.2 se amplía el patrón a `@/server/**` y se agrega un ataque de prueba.

### 🟡 H-11: Pruebas que hoy pasan sin probar nada ℹ️ 📌 F1.18
- **Dónde:** `Todo_handler_concreto…`, `Los_handlers_concretos…internal`, `Todo_caso_de_uso_declara…` y `Todo_permiso_declarado…`.
- **Problema:** todavía no existen handlers ni casos de uso en Application, así que estas pruebas iteran sobre una lista vacía.
- **Mitigación ya presente:** las pruebas "trampa" (`La_auditoria_detecta_…`) demuestran que el detector funciona.
- **📌 F1.18:** con `GetSiteConfigQuery`, las pruebas dejan de estar vacías. Verificar entonces que fallan si se quita el atributo, como ataque de prueba.

---

## 3. Revisión por área (sin hallazgos nuevos)

| Área | Resultado |
|---|---|
| **Regla de dependencias** | Correcta. ArchitectureTests referencia Api solo para la composición, y la regla "Application no referencia Api" sigue probada. ⚠️ Una prueba con Microsoft.Testing.Platform es un ejecutable que referencia otro ejecutable (Api, SDK Web): está soportado, pero hay que confirmarlo en el build |
| **Decorador de autorización** | Correcto: la caché estática por tipo evita reflexión en cada petición, y `ICurrentUser` es scoped. El handler interno se crea con `ActivatorUtilities`, así que si le falta una dependencia, falla al resolverlo. La prueba resuelve todos los handlers, por lo que eso se detecta en el CI y no en producción |
| **`HttpCurrentUser`** | Correcto: sin sesión devuelve `false` y los permisos se leen solo del claim `perm` |
| **ADR 0003 (un rol)** | Aplicado en el código y en las pruebas. Agregar un rol obliga a escribir un ADR, porque una prueba lo exige |
| **Archivos raíz (F0.3)** | `.gitattributes` y `.editorconfig` correctos. El `.editorconfig` no sube severidades, así que no rompe `TreatWarningsAsErrors`. El `.gitignore` bloquea `.env*`, `deploy/secrets/*` y claves |
| **Caddy** | Esqueleto correcto: quita `Server` y agrega `nosniff` y `Referrer-Policy`. CSP y HSTS quedan para F10 |
| **Frontend (ADR 0005)** | Las versiones coinciden con lo que soporta `eslint-config-next` 16.5.1. ⚠️ `jsxA11y.flatConfigs.strict` está pendiente de confirmar con `npm run lint` |
| **Documentación** | Plan 1.1, ADR, bitácora y guion son coherentes entre sí después de esta auditoría (conteo de pruebas, redes y capas) |

---

## 4. Archivos modificados por esta auditoría

| Archivo | Hallazgo |
|---|---|
| `backend/src/MisionDeDiosPeru.Application/Authorization/RequestAuthorization.cs` | H-01 |
| `backend/src/MisionDeDiosPeru.Application/Authorization/AuthorizationErrors.cs` | H-01 |
| `backend/tests/MisionDeDiosPeru.Application.UnitTests/Authorization/Fakes.cs` | H-01 |
| `backend/tests/MisionDeDiosPeru.Application.UnitTests/Authorization/RequestAuthorizationTests.cs` | H-01 |
| `backend/src/MisionDeDiosPeru.Api/DependencyInjection.cs` | H-04 |
| `backend/src/MisionDeDiosPeru.Api/Program.cs` | H-04 |
| `backend/tests/MisionDeDiosPeru.ArchitectureTests/Handlers/HandlerAuthorizationTests.cs` | H-01 y H-04 |
| `backend/tests/MisionDeDiosPeru.ArchitectureTests/Handlers/HandlerRegistrationAudit.cs` | H-04 |
| `deploy/compose.yaml` | H-02 y H-06 |
| `deploy/compose.dev.yaml` | H-03 |
| `deploy/secrets/README.md` | H-06 |
| `.github/workflows/ci.yml` | H-07 y H-08 |
| `docs/pasos/F0.8-docker-compose/PASO.md` | H-02 y H-03 |
| `docs/pasos/F0.10-teoria-bff-y-flujo/PASO.md` | H-02 y H-05 |
| `docs/pasos/F0.4-legacy-y-auditorias/PASO.md` y `docs/pasos/GUION-FASE-0.md` | H-02 y H-09 |
| `docs/PLAN-DE-TRABAJO.md` y `docs/pasos/CORRECCIONES-2026-12-09.md` | Conteo de pruebas (33) y redes |

**Pruebas del backend: 29 → 33.** Domain 13, Application 7 y Architecture 13.

## 5. Cómo verificar esta auditoría
Está incluido en `docs/pasos/GUION-FASE-0.md`:
- **Bloque 1:** build sin advertencias y **33 pruebas** en verde. Cubre H-01 y H-04.
- **Bloque 5:** los ataques de red. Cubre H-02, H-03 y H-06.
- **Bloque 6:** los 3 jobs del CI en verde. Cubre H-07 y H-08.

**Ataque de prueba de H-01**, en una rama descartable:
1. Agrega `[PublicRequest]` a un comando que ya tenga `[RequiresPermission]`.
2. `dotnet test` debe fallar en `Todo_caso_de_uso_declara_exactamente_una_politica_de_acceso`.

## 6. Commit sugerido
`fix(seguridad): fallo cerrado ante políticas ambiguas, raíz de composición única y segmentación de red (auditoría 09/12)`
