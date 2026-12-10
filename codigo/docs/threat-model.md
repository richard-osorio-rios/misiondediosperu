# Modelo de amenazas (STRIDE) — Misión de Dios Perú

**Versión:** 1.0 · 09/12/2026 · **Paso:** F0.9 · **Revisión:** al cerrar cada fase y antes del go-live (F10.11)

## 1. Diagrama de flujo de datos y fronteras de confianza

```
                     FT1: Internet ─────────────────────────────────────────────
 [Visitante] ──HTTPS──┐
 [Administrador] ─────┤        ┌──────────── VPS (red Docker) ────────────────┐
                      ▼        │                                              │
               (Cloudflare DNS)│  ┌───────┐  edge   ┌────────────────────┐    │
                      └───────────▶ Caddy ├────────▶ Next.js (BFF)      │    │
                               │  └───────┘         │ cookie __Host-     │    │
                               │      FT2: borde ───▶ Server Actions     │    │
                               │                    └─────────┬──────────┘    │
                               │                  backend     │ API key + token
                               │               (internal) FT3 ▼               │
                               │                    ┌────────────────────┐    │
                               │                    │ MisionDeDiosPeru.Api│   │
                               │                    └──┬──────────┬──────┘    │
                               │                FT4    │          │           │
                               │              ┌────────▼───┐      │           │
                               │              │PostgreSQL 18│     │           │
                               │              └────────────┘      │           │
                               └──────────────────────────────────┼───────────┘
                                       FT5: servicios externos    ▼
                               Cloudflare R2 · Resend · Turnstile · Google (GTM/GA4, con consentimiento)
```

| Frontera | Entre | Qué cruza |
|---|---|---|
| FT1 | Internet → Caddy | Todo el tráfico público y del administrador |
| FT2 | Caddy → Next.js | HTTP con la IP real del cliente |
| FT3 | Next.js → API | API key, token del usuario, `X-Client-IP`, `X-Correlation-Id` |
| FT4 | API → PostgreSQL | SQL parametrizado con el rol `mdp_app` |
| FT5 | API/Next.js → terceros | Imágenes (R2), correos (Resend), verificación antibot (Turnstile), analítica (Google) |

**Datos sensibles:** datos de patrocinadores (nombre, empresa, correo, mensaje; Ley 29733) · credenciales y TOTP del administrador · API key · llaves de Data Protection · backups.

## 2. Amenazas por componente (STRIDE)

S = Suplantación · T = Manipulación · R = Repudio · I = Divulgación de información · D = Denegación de servicio · E = Elevación de privilegios

| ID | Componente | STRIDE | Amenaza | Control | Fase | OWASP |
|---|---|---|---|---|---|---|
| T01 | Next.js | S | Robo de la cookie de sesión | Cookie `__Host-`, `HttpOnly`, `Secure`, `SameSite=Lax`, cifrada | F6.8 | A07 |
| T02 | Next.js | T | XSS con contenido de campañas | Markdown sin HTML, sin `dangerouslySetInnerHTML`, CSP | F5.3, F10.3 | A05 |
| T03 | Next.js | I | La API key llega al navegador | `server-only`, `src/server/**` bloqueado por ESLint, variables sin `NEXT_PUBLIC_` | F2.2, F2.3 | A02 |
| T04 | Next.js | E | Server Action invocada sin sesión | `requirePermission()` en cada acción y página de admin | F6.10 | A01 |
| T05 | Next.js | T | CSRF sobre Server Actions | Verificación de origen de Next.js + `SameSite` ⚠️ | F6.11 | A01 |
| T06 | API | S | Llamadas directas a la API saltándose el BFF | Red `backend` internal, API key con comparación en tiempo constante | F0.8, F1.13 | A01 |
| T07 | API | E | Endpoint nuevo sin autorización | `FallbackPolicy` + decorador deny-by-default + `HandlerAuthorizationTests` | F1.13, F1.1 | A01 |
| T08 | API | E | IDOR: leer o editar un recurso ajeno por id | Consultas filtradas por permiso; pruebas de IDOR | F4.9 | A01 |
| T09 | API | T | Inyección SQL | Parámetros tipados, sin concatenación (ADR 0004) | F1.10 | A05 |
| T10 | API | I | Detalles internos en los errores | ProblemDetails sin stack ni SQL; `SqlState` mapeado | F1.11 | A10 |
| T11 | API | R | El administrador niega haber publicado o borrado | `audit_log` en la misma transacción, con usuario e IP | F4.6 | A09 |
| T12 | API | D | Ráfagas contra endpoints públicos | Rate limiter por IP real (`public-read`, `sponsor-submit`, `auth-login`) | F1.15 | A06 |
| T13 | API | S | IP falsa en `X-Client-IP` para evadir el rate limit | Se acepta solo con API key válida | F1.14 | A01 |
| T14 | API | I | Datos personales en los logs | Política de logging sin PII; correlation ID | F1.12 | A09 |
| T15 | PostgreSQL | E | La API ejecuta DDL o lee tablas que no necesita | Rol `mdp_app` con DML mínimo; `REVOKE` en `public` | F1.5 | A01 |
| T16 | PostgreSQL | T | Una migración aplicada se modifica | Checksum SHA-256 + `pg_advisory_lock` | F1.6 | A08 |
| T17 | PostgreSQL | I | Robo de backups | `pg_dump` cifrado con `age`, bucket privado | F10.6 | A04 |
| T18 | Autenticación | S | Fuerza bruta o credential stuffing | Bloqueo tras 5 intentos durante 15 min, rate limit por IP y usuario, alerta por correo | F6.3, F6.7 | A07 |
| T19 | Autenticación | S | Robo de la contraseña del administrador | 2FA TOTP obligatorio, códigos de recuperación hasheados | F6.1, F6.6 | A07 |
| T20 | Autenticación | E | El token sigue siendo válido tras revocar | Acceso corto + refresh que valida el security stamp; logout rota el stamp | F6.3, F6.6 | A07 |
| T21 | Medios | T | Archivo malicioso (ejecutable renombrado, polyglot) | Magic bytes, tamaño y dimensiones, re-codificación con SkiaSharp a WebP, nombre UUID | F7.6 | A08 |
| T22 | Medios | I | EXIF con GPS en las fotos publicadas | Re-codificación sin metadatos | F7.6 | A04 |
| T23 | Medios | D | Llenar R2 con imágenes huérfanas | Límite de tamaño + limpieza diaria de huérfanas | F7.7 | A06 |
| T24 | Infraestructura | I | Puertos de la BD o la API expuestos | Solo Caddy publica puertos; `ufw` + trampa de Docker | F0.8, F10.1 | A02 |
| T25 | Infraestructura | T | Dependencia comprometida (npm/NuGet) | Versiones exactas, lock files, Source Mapping, Dependabot, auditoría en CI | F0.5, F0.11 | A03 |
| T26 | Infraestructura | I | Secretos en el repositorio | gitleaks en CI; secretos en archivos de Compose | F0.11, F10.4 | A02 |
| T27 | Terceros | I | Analítica antes del consentimiento | Consent Mode v2 básico: cero peticiones a Google antes de aceptar | F9.3 | A04 |
| T28 | Terceros | D | Turnstile o Resend caídos | Turnstile falla cerrado; Resend con outbox y reintentos | F8.2, F8.3 | A10 |

## 3. Casos de abuso

| ID | Caso de abuso | Amenazas | Controles | Fase | Prueba de ataque |
|---|---|---|---|---|---|
| CA1 | **Spam** masivo en el formulario de patrocinio | T12, T28 | Turnstile con `remoteip`, honeypot, rate limit más estricto sin token, idempotencia `UNIQUE` | F8.2, F8.4 | 50 POST en 10 s → 429; honeypot lleno → descartado |
| CA2 | **Robo de la cuenta del administrador** | T18, T19, T20, T01 | 2FA, bloqueo, alerta, cookie `__Host-`, revocación por stamp | F6 | 6 intentos fallidos → bloqueo + alerta; cookie robada tras el logout → 401 |
| CA3 | **Archivo malicioso** subido como imagen | T21, T22 | Magic bytes, re-codificación, sin EXIF, nombre UUID | F7.6 | `.exe` renombrado a `.jpg` → 400; foto con GPS → publicada sin EXIF |
| CA4 | **Ocupación de slugs** (registrar el slug de una campaña futura u ofensivo) | T08 | Slugs generados por el servidor, palabras reservadas, `UNIQUE` global e historial | F4.2, F4.3 | Dos inserciones en paralelo con el mismo título → slugs distintos |
| CA5 | **Fuga de datos de patrocinadores** | T08, T14, T15, T17 | Permiso `sponsors.read`, sin PII en logs, rol mínimo, backups cifrados, retención | F1.12, F8.6, F10.6 | Token sin `sponsors.read` → 403; buscar el correo en los logs → no aparece |
| CA6 | **Ver borradores** por la vía pública | T08 | `status IN ('published','finished')` en el SQL público | F4.4, F4.9 | `GET /campanas/<slug-borrador>` → 404 |
| CA7 | **Endpoint olvidado** sin autorización | T07 | FallbackPolicy + decorador + prueba de arquitectura | F1.13 | Endpoint nuevo sin política → 401; handler registrado sin decorador → la prueba falla |

## 4. Riesgos residuales aceptados

| Riesgo | Por qué se acepta | Revisión |
|---|---|---|
| ESLint 9 sin soporte (ADR 0005) | Solo se usa en desarrollo y CI | En cada versión menor de Next.js |
| .NET 11 es STS (ADR 0002) | Mismo fin de soporte que .NET 10 LTS | Migración a .NET 12 LTS (nov. 2027) |
| Un solo administrador (ADR 0003, aceptado) | Si se pierde el 2FA, solo quedan los códigos de recuperación | Runbook de recuperación (F10.9) |
