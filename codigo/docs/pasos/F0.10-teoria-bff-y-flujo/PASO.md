# F0.10 — Teoría: patrón BFF y flujo completo de una petición

**Estado:** ⬜ generado (09/12/2026). Solo el desarrollador lo pasa a ✅, después de responder las preguntas de cierre.

## Objetivo
Entender, antes de escribir F1, **por qué** el navegador nunca habla con la API .NET y **qué pasa exactamente** en cada salto de una petición: lectura pública, envío del formulario y acción de admin.

## Por qué
- Cada decisión de F1 a F10 (API key, `X-Client-IP`, cookies `__Host-`, `revalidateTag`, red interna) se deriva de este flujo. Si no está claro, esas decisiones parecen arbitrarias.
- Referencias:
  - [Next.js: Backend for Frontend](https://nextjs.org/docs/app/guides/backend-for-frontend) ⚠️ (verifica la ruta en la documentación de 16.5)
  - [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
  - [ASP.NET Core: FallbackPolicy](https://learn.microsoft.com/aspnet/core/security/authorization/secure-data#require-authenticated-users)

## Seguridad (OWASP / ASVS)
- **A01:** deny-by-default en tres capas.
- **A02:** la API no es pública.
- **A07:** la sesión vive en una cookie del BFF, nunca en `localStorage`.
- **A10:** `fetch` solo hacia URLs fijas del servidor.

## Comandos
Ninguno.

## Archivos
| Archivo | Acción |
|---|---|
| `docs/pasos/F0.10-teoria-bff-y-flujo/PASO.md` | Nuevo (este archivo) |

## Explicación por secciones

### 1. El patrón BFF
```
Navegador ──HTTPS──► Caddy ──► Next.js (BFF) ──HTTP + API key──► API .NET ──► PostgreSQL
                    (edge)      (edge + app)      (red app,       (app + data   (data, internal)
                                                   internal,       + egress)
                                                   sin CORS)
```
- **El navegador solo conoce a Next.js.** La API no tiene puerto publicado, ni CORS, ni cookies.
- **Next.js es el único cliente de la API.** Se autentica con una API key (esquema `ApiKey`, F1.13) que nunca sale del servidor (`server-only`, F2.2).
- **Ventajas:**
  - Superficie de ataque mínima.
  - Los tokens del administrador nunca llegan a JavaScript del navegador.
  - Una sola política de CORS: ninguna.
  - La API puede cambiar sin romper clientes externos, porque no los hay.
- **Costo:** un salto de red más, que es interno, en la misma máquina y de menos de 1 ms. Además, Next.js tiene que reenviar la IP real del visitante (`X-Client-IP`, F1.14). La API solo la acepta si viene con una API key válida.

### 2. Flujo A: lectura pública (`/campanas/salud-2027`)
1. **Caddy:** termina TLS y agrega cabeceras.
2. **Next.js:**
   - Busca la página en su caché ISR (etiqueta `campaigns`).
   - Si está, responde sin tocar la API. Es el caso normal, en menos de 200 ms.
   - Si no está, `getCampaign(slug)` en el servidor llama a `GET /campaigns/{slug}` con API key, timeout de 3 s y correlation ID.
3. **API:**
   - Autenticación `ApiKey` → política `WebClient`.
   - La query tiene `[PublicRequest]` y el decorador la deja pasar.
   - `CampaignQueries` filtra `status IN ('published','finished')` **en el SQL**.
4. **Respuesta:**
   - Zod valida el DTO en Next.js.
   - Se renderiza la página y se guarda en caché.
   - Un slug viejo → 301. Un borrador → 404, igual que si no existiera.

### 3. Flujo B: formulario de patrocinio (sin sesión)
1. `<form action>` con una Server Action. Funciona sin JS: honeypot y, si hay JS, Turnstile.
2. La Server Action valida con Zod y llama a `POST /sponsor-requests` con la API key, `X-Client-IP` y una clave de idempotencia.
3. La API aplica:
   - Rate limit por IP real.
   - Verificación de Turnstile (con fallo cerrado).
   - Comando `[PublicRequest]`.
   - Inserción con `UNIQUE(idempotency_key)`.
   - Outbox de correo.
4. Next.js redirige a `/patrocina/gracias` (patrón PRG).

### 4. Flujo C: acción de admin (publicar una campaña), con deny-by-default en tres capas
Numeración común a ADR 0003, ARQUITECTURA y plan. La tabla está **en el orden en que la petición las atraviesa**:

| Orden | Capa | Dónde | Qué niega |
|---|---|---|---|
| 1.º | **Capa 3: BFF / DAL de Next.js** (F6.10) | `requirePermission('campaigns.publish')` en la Server Action y en la página | Usuario sin sesión o sin el permiso: no sale ninguna petición |
| 2.º | **Capa 1: API, `FallbackPolicy`** (F1.13) | Middleware de autorización | Endpoint sin política declarada, token ausente o vencido → 401/403 |
| 3.º | **Capa 2: casos de uso, decorador** (F0.13) | `AuthorizedCommandHandler` + `[RequiresPermission]` | Handler sin atributo → `PolicyMissing`; atributos contradictorios → `AmbiguousPolicy`; claim `perm` ausente → 403. Ya está **probado** sobre el contenedor real |

Las capas 1 y 2 son la fuente de verdad, porque viven en la API. La capa 3 es experiencia de usuario y defensa en profundidad.

Pasos del flujo:
1. La cookie `__Host-` cifrada contiene el access token y el refresh.
2. `proxy.ts` filtra `/admin/*` y renueva el token si está por vencer.
3. La Server Action pasa por la capa 3 (DAL) y llama a `POST /admin/campaigns/{id}/publish` con el **bearer token del usuario**, además de la API key.
4. La API pasa por la capa 1 (`FallbackPolicy` y la política del endpoint) y luego por la capa 2 (decorador).
5. El handler ejecuta la regla de dominio (`CampaignStatusRules`): `version` vieja → 409.
6. Se escribe en `audit_log` dentro de la misma transacción.
7. Next.js llama a `revalidateTag('campaigns')` y la página pública se actualiza en segundos.

**Regla:** la capa 3 (BFF) es solo experiencia de usuario y defensa en profundidad. **La API es la fuente de verdad**: aunque alguien salte el BFF, las capas 1 y 2 siguen negando.

### 5. Qué pasa si algo falla
Ver el §8 del plan, "Robustez". Por ejemplo: con la API caída, el ISR sigue sirviendo y el formulario ofrece WhatsApp.

## Cómo verificar: preguntas de cierre
Respóndelas en el chat con tus palabras:
1. Si mañana alguien publica por error el puerto de la API en Compose, ¿qué controles siguen protegiendo `/admin/campaigns`, y cuál deja de servir?
2. ¿Por qué `X-Client-IP` solo se acepta cuando la API key es válida? ¿Qué ataque evita?
3. Un handler nuevo sin `[RequiresPermission]` ni `[PublicRequest]`: ¿qué devuelve en tiempo de ejecución? ¿Qué prueba lo detecta **antes** de llegar a producción?

## Ataque de prueba
Ejercicio en papel. Recorre el flujo C como un atacante que robó la API key pero no tiene una sesión de administrador. ¿En qué capa lo frenan? Respuesta esperada: en la capa 1 (`FallbackPolicy` / política del endpoint), porque no tiene un bearer token válido.

## Commit sugerido
`docs(pasos): teoría BFF y flujo de una petición (F0.10)`
