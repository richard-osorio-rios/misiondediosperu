# F0.6 — Estructura del monorepo

> **⚠️ Histórico: no aplicar.** Lo reemplazan:
> - **ADR 0001** y `docs/ARQUITECTURA.md`: Clean Architecture en 5 proyectos `MisionDeDiosPeru.*` y `MisionDeDiosPeru.sln`. Se descartan `Mdp.slnx`, `Mdp.Core`, `Mdp.Api` y `Mdp.Migrator`.
> - **ADR 0003:** un solo rol, `administrador`. Se descarta `editor`.
> - **ADR 0004:** SQL en clases `*Queries`.
> - **Plan 1.1, §2.1:** la estructura vigente del repositorio.
>
> La carpeta `archivos/` de este paso está obsoleta y debe borrarse. **La borras tú** (regla R2).
>
> Se conserva solo como registro (regla R15).

> **Generado fuera de orden**, a pedido tuyo, antes de verificar F0.1–F0.5. Puedes leerlo y estudiarlo ya, pero **aplícalo después de F0.3**, en la rama `nextjs-dotnet`. Si lo aplicas en `main`, mezclas el sitio estático en producción con la reconstrucción.
>
> **Actualizado:** de este paso solo se aplican la raíz y `docs/`. F0.06a y F0.06b quedaron **reemplazados**: los proyectos `backend/` (con `Mdp.slnx` en su raíz) y `frontend/` se crean en **F1.01** y **F2.01**. Donde este texto dice `api/`, `api.Tests/`, `db/` o `web/`, léelo como `backend/`, `backend/tests/`, `backend/db/` y `frontend/`.

## 1. Objetivo
Definir y crear la estructura profesional del monorepo: carpetas, responsabilidades, reglas de dependencia, modelo RBAC y mapa de OWASP. Es el plano que siguen todas las fases.

## 2. Por qué
Una estructura decidida al principio evita lo más caro de corregir después: dependencias cruzadas, secretos que llegan al cliente y autorización repartida sin control. El documento `docs/arquitectura.md` se vuelve la referencia que se revisa en cada PR.
- Organización de proyectos en Next.js: https://nextjs.org/docs/app/getting-started/project-structure
- Minimal APIs organizadas por grupos: https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/route-handlers#route-groups
- Autorización basada en políticas: https://learn.microsoft.com/aspnet/core/security/authorization/policies
- ⚠️ Next.js 16 renombró `middleware.ts` a `proxy.ts`. .NET 10 crea las soluciones en formato `.slnx`. Verifícalo con tus versiones instaladas.

## 3. Seguridad
| Control | Cómo lo aplica la estructura |
|---|---|
| **A01 Broken Access Control** | RBAC **por permiso** con aplicación en 3 capas y la API como fuente de verdad (sección 7 de `arquitectura.md`). Reglas contra la escalada de privilegios |
| **A02 Security Misconfiguration** | Solo Caddy expone puertos; la API va en una red interna, sin CORS ni OpenAPI en producción |
| **A04 Cryptographic Failures** | `web/src/server/**` con `server-only`: los secretos no pueden terminar en el bundle del navegador |
| **A05 Injection** | Todo el SQL vive en las clases `*Queries` y pasa por `Db.cs`, que solo acepta parámetros |
| **A06 Insecure Design** | Límites de negocio en `Mdp.Core` y en `CHECK` de la BD |
| **ASVS V8 (Authorization)** ⚠️ (numeración de ASVS v5) | Mínimo privilegio, deny-by-default y autorización en el servidor |

## 4. Requisitos previos
- **F0.3** (rama `nextjs-dotnet` creada).
- **F0.4** (sitio estático movido a `/legacy`). Si todavía no lo moviste, la raíz tendrá `index.html`, `css/` y `js/` mezclados con la estructura nueva. Funciona igual, pero queda desordenado.

## 5. ⚠️ Cambio de decisión: RBAC
Pediste RBAC. El plan tenía confirmado "un solo administrador, sin roles" (🔶 #11). **Lo cambié a RBAC por permisos** con dos roles del sistema: `administrador` y `editor`.

Mi opinión sincera: con una sola persona administrando, RBAC no da seguridad extra hoy. Su valor aparece el día que alguien de la ONG ayude a redactar campañas sin poder ver datos de patrocinadores ni publicar. Hacerlo ahora cuesta poco (4 tablas y una política); agregarlo después obligaría a tocar cada endpoint. **Me parece una buena decisión.**

**Qué cambia en el plan** (tú lo editas, porque yo no puedo tocar `PLAN-DE-TRABAJO.md`):
| Dónde | Cambio |
|---|---|
| Sección 2, decisión "Quién publica" | `RBAC por permisos: roles administrador y editor` ✅ |
| F6.1 | `admin_user` → `app_user` + tablas `role`, `permission`, `role_permission` y `user_role` |
| F6.3 | Fábrica de claims con permisos (`perm`) + `PermissionPolicyProvider` |
| F6.5 | El comando `create-admin` asigna el rol `administrador` |
| F7 | Nuevo paso **F7.14: gestión de usuarios y roles** (con `users.manage`) |
| F0.7 | Un ADR más: "RBAC por permisos" |

Revisa la **matriz de roles** (sección 7.3 de `arquitectura.md`): la propuse yo y **la decides tú**.

## 6. Comandos (PowerShell, desde la raíz del proyecto, en la rama `nextjs-dotnet`)

```powershell
# Confirmar la rama antes de crear nada.
git branch --show-current     # debe decir: nextjs-dotnet

# Carpetas de la raíz (deploy y docs). .gitkeep hace que git versione la carpeta vacía.
New-Item -ItemType Directory -Force deploy, docs\adr, docs\runbooks | Out-Null
New-Item -ItemType File -Force deploy\.gitkeep, docs\adr\.gitkeep, docs\runbooks\.gitkeep | Out-Null

# Ver el resultado
Get-ChildItem -Directory | Select-Object Name
```

Los comandos de `api/`, `api.Tests/` y `db/` están en **F0.06a**. Para `web/` lee **F0.06b**: no se crea nada todavía, y hay una razón.

## 7. Tabla de archivos

| Archivo en /archivos | Destino real | Acción | Qué hacer |
|---|---|---|---|
| `README.md` | `README.md` | NUEVO | Crear con este contenido |
| `docs/arquitectura.md` | `docs/arquitectura.md` | NUEVO | Crear con este contenido |
| — | `deploy/.gitkeep` | NUEVO | Lo crea el comando |
| — | `docs/adr/.gitkeep` | NUEVO | Lo crea el comando |
| — | `docs/runbooks/.gitkeep` | NUEVO | Lo crea el comando |

## 8. Explicación por secciones de `docs/arquitectura.md`

| Sección | Por qué está escrita así |
|---|---|
| **1. Principios** | Son la regla para decidir cuando el plan no cubre un caso. Por ejemplo, "¿instalo esta librería?" se responde con el principio 5 |
| **2. Contenedores** | La red `backend` es `internal: true`, así que nada en ella sale a internet. La API necesita salir a R2, Resend y Turnstile, por eso va también en una red `egress` sin puertos publicados. Postgres nunca sale |
| **4.1 Tres proyectos .NET** | `Mdp.Core` sin dependencias permite probar las reglas (slugs, permisos) en milisegundos. El `Migrator` separado corre con otro usuario de BD (`mdp_migrator`) y no carga el código web, lo que reduce la superficie |
| **4.3 Cortes verticales** | Cada funcionalidad tiene juntos sus endpoints, consultas y contratos. Para cambiar "campañas" se abre una sola carpeta. Es lo opuesto a las capas horizontales (Controllers/, Services/, Repositories/), que obligan a tocar 4 carpetas por cambio |
| **4.4 Orden del pipeline** | El rate limiter va **después** de la autenticación porque necesita la IP real, que solo se acepta con una API key válida. Si fuera antes, particionaría por la IP del contenedor de Next.js: todos los visitantes compartirían un solo límite |
| **5.1 `src/server/`** | Una carpeta "solo servidor" con `import 'server-only'` convierte un error de seguridad (filtrar la API key al navegador) en un **error de compilación** |
| **5.1 `(public)` y `(panel)`** | Los grupos de rutas permiten layouts distintos sin cambiar la URL. `(panel)` aplica `requireSession()` una vez para todo el panel, y `login` queda fuera |
| **5.1 `api/admin/media/route.ts`** | Las Server Actions tienen un límite de cuerpo de 1 MB por defecto. Las fotos lo superan, así que se suben por un Route Handler en streaming |
| **6.1 Esquema `migrations`** | `mdp_app` no puede leer ni alterar el historial de migraciones. Si alguien compromete la API, no puede ocultar ni reescribir cambios de esquema |
| **7. RBAC por permiso** | El código pregunta por permisos (`campaigns.publish`) y no por roles. Así, cambiar lo que puede hacer un `editor` es un cambio de datos, no de código |
| **7.5 Revocación** | Los permisos viajan en el token para no consultar la BD en cada petición (rendimiento). Para no perder seguridad, el token dura poco y el security stamp invalida el refresh |
| **7.6 Último administrador** | Sin esta regla, un error o un ataque puede dejar el sistema sin nadie que lo administre |

## 9. Cómo verificar
✔ En la raíz existen `deploy/`, `docs/adr/`, `docs/runbooks/`, `README.md` y `docs/arquitectura.md`. Junto con F0.06a, también `api/`, `api.Tests/` y `db/`.

```powershell
git status   # deben aparecer como archivos nuevos (untracked)
```

## 10. Ataque de prueba
Todavía no aplica: es solo estructura. Los ataques de RBAC (un `editor` que intenta publicar → 403, un `editor` que intenta asignarse un rol → 403, quitar el último administrador → 409) se ejecutan en F6.12.

## 11. Commit sugerido (uno para F0.06 + F0.06a + F0.06b)
```
docs(infra): estructura del monorepo y arquitectura con RBAC por permisos
```

---

## Correcciones
*(vacío)*
