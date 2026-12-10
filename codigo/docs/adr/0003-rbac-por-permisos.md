# ADR 0003 — RBAC por permisos, con un solo rol inicial

**Estado:** Aceptado (opción A, decidida por el desarrollador el 09/12/2026) · **Fecha:** 09/12/2026

## Contexto
- El plan 1.0 decía: "Quién publica: solo el desarrollador, un administrador" y en F6.3 "`AddIdentityCore` sin roles".
- En F0.6 se agregó RBAC con dos roles (`administrador` y `editor`) y 11 permisos.
- Hoy el panel lo usará una sola persona. No hay un segundo usuario confirmado.

## Decisión
1. **El código autoriza por permiso, nunca por nombre de rol.** El catálogo `Permissions` (11 permisos `recurso.accion`) vive en Domain y se mantiene completo para poder crecer.
2. **Un solo rol inicial: `administrador`, con todos los permisos.** Se quitó `editor` de `SystemRoles` y sus pruebas. Una prueba (`Solo_existe_el_rol_administrador_ADR_0003`) obliga a escribir un ADR nuevo antes de agregar un rol.
3. **Deny-by-default en dos capas:**
   - API: `FallbackPolicy` (F1.13).
   - Casos de uso: decorador + `[RequiresPermission]`/`[PublicRequest]`, verificado sobre el contenedor real (F0.13).
4. **Permisos en la sesión:** viajan como claims `perm`, calculados desde `role_permission` al iniciar sesión (F6.3). El security stamp permite revocarlos.
5. **Las tablas `role`, `permission`, `role_permission` y `user_role` se crean igual en F6.1**, sembradas con un solo rol. Agregar un rol después es una migración, sin tocar endpoints ni handlers.
6. **Reglas contra la escalada** (no quitar el último administrador; nadie se asigna permisos a sí mismo): se implementan cuando exista la gestión de usuarios (antiguo F7.14, ahora fuera del alcance).

## Alternativas consideradas
| Alternativa | Por qué no |
|---|---|
| B. `administrador` + `editor` desde el inicio | No hay un segundo usuario (YAGNI). Agrega pantallas de usuarios y roles en F7, pruebas de escalada en F6 y casos de abuso en el modelo de amenazas |
| Autorizar por nombre de rol (`[Authorize(Roles = "admin")]`) | Agregar un rol obliga a tocar todos los endpoints, y es fácil olvidar uno |
| Sin roles: un booleano `IsAdmin` | No permite crecer sin reescribir la autorización |
| ABAC o políticas por recurso | Excesivo para el tamaño del proyecto |

## Consecuencias
- ➕ Autorizar es una sola pregunta: ¿tiene el permiso X?
- ➕ F6 y F7 son más pequeñas: un usuario, un rol y sin pantalla de gestión de usuarios.
- ➕ Crecer cuesta poco: un rol nuevo es una constante, un seed, sus pruebas de mínimo privilegio y un ADR.
- ➖ Riesgo residual: con un solo administrador, si se pierde el 2FA solo quedan los códigos de recuperación (runbook en F10.9).
- ➖ El día que haga falta un editor hay que escribir la gestión de usuarios y las reglas contra la escalada. Queda como trabajo futuro, no como deuda técnica.
