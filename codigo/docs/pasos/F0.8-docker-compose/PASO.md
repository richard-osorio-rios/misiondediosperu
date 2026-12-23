# F0.8 — Docker Compose (esqueleto)

**Estado:** ⬜ generado (09/12/2026). Solo el desarrollador lo pasa a ✅.
**Requisitos previos:**
- F0.3 (`deploy/` en la raíz).
- Docker Desktop instalado y en marcha. ⚠️ Si no está instalado, es una instalación de sistema: decides tú.

## Objetivo
- Tener la topología de producción desde el día 1: `postgres`, `api`, `web` y `caddy`.
- Cuatro redes, y cada servicio ve **solo a su vecino**:
  - `edge`: caddy ↔ web
  - `app` (**internal**): web ↔ api
  - `data` (**internal**): api ↔ postgres
  - `egress`: solo la api, para salir a R2, Resend y Turnstile
- **Solo Caddy publica puertos.** Caddy no alcanza a la api ni a postgres, y web no alcanza a postgres.
- Corregido en la auditoría del 09/12: la versión anterior tenía una sola red `backend` compartida.
- Hoy arrancan solo `postgres` y `caddy`. `api` y `web` están en el perfil `app` hasta que existan sus Dockerfile (F1.20 y F2.17).

## Por qué
- Si la red y los puertos se diseñan desde el inicio, no hay que "cerrar" nada después.
- El override `compose.dev.yaml` expone Postgres solo en `127.0.0.1`, para la API que corre en Visual Studio.
- Referencias:
  - [Compose: redes (`internal`)](https://docs.docker.com/reference/compose-file/networks/#internal)
  - [Compose: secretos](https://docs.docker.com/compose/how-tos/use-secrets/)
  - [Compose: perfiles](https://docs.docker.com/compose/how-tos/profiles/)
  - [Imagen oficial de postgres](https://hub.docker.com/_/postgres)
  - [Caddyfile](https://caddyserver.com/docs/caddyfile)

## Seguridad (OWASP / ASVS)
| Control | Cómo | Amenaza |
|---|---|---|
| **A02: mínima exposición** | Solo Caddy tiene `ports`. Postgres no tiene `ports` en la base | T de FT2 en `threat-model.md` |
| **A02: secretos** | `POSTGRES_PASSWORD_FILE` + `secrets:`. La contraseña no aparece en `docker inspect` ni en variables de entorno | — |
| **A05: cabeceras** | Caddy quita `Server` y agrega `nosniff` y `Referrer-Policy`. La CSP llega en F10.3 | — |
| ⚠️ Pendiente para F10.4 | Imágenes por digest, `read_only`, `cap_drop: ALL`, `no-new-privileges` y límites | — |

## Comandos
```powershell
cd D:\ProyectosWeb\MisiondeDiosPeru
docker version

# 1. Secreto (ver deploy/secrets/README.md)
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes) | Set-Content -NoNewline -Encoding ascii deploy\secrets\postgres_password.txt
git status --short deploy                         # el .txt NO debe aparecer

# 2. Validar y levantar
docker compose -f deploy/compose.yaml config --quiet
docker compose -f deploy/compose.yaml -f deploy/compose.dev.yaml up -d
docker compose -f deploy/compose.yaml ps          # postgres (healthy), caddy (running)
curl.exe -i http://localhost:8080                 # 200 "en construcción", sin cabecera Server

# 3. Preparar el commit
git add deploy README.md
git status --short deploy                         # postgres_password.txt NO debe aparecer
```

> **⏸ Commit manual:** `deploy/` y `README.md`. Si ya entraron en el commit del monorepo (F0.3), no hay nada que confirmar.
> Mensaje sugerido: `chore(deploy): compose base con red interna, secretos y caddy (F0.8)`

## Archivos
| Archivo | Acción |
|---|---|
| `deploy/compose.yaml` | Nuevo |
| `deploy/compose.dev.yaml` | Nuevo: Postgres en `127.0.0.1:5432`, solo en desarrollo |
| `deploy/caddy/Caddyfile` | Nuevo |
| `deploy/secrets/README.md` | Nuevo (el resto de la carpeta está ignorado) |
| `README.md` | Modifica: sección para levantar Docker |

## Explicación por secciones
1. **`postgres`:**
   - `postgres:18-alpine` con health check `pg_isready`.
   - ⚠️ Desde la imagen 18, el volumen se monta en `/var/lib/postgresql`. Verifícalo en la documentación de la imagen: si se monta en `.../data`, como en versiones anteriores, Postgres no arranca.
   - Usuario `mdp_owner`. Los roles `mdp_migrator` y `mdp_app` llegan en F1.5.
2. **`api` y `web` con `profiles: ["app"]`:**
   - Compose los valida, pero no los construye ni los arranca sin `--profile app`.
   - `api` depende de `postgres` sano. En F1.8 también va a depender del migrador.
3. **Redes (segmentación por vecino):**
   - `app` y `data` tienen `internal: true`: sin salida a Internet ni acceso desde fuera.
   - Si se compromete `web`, el atacante llega a la API (que exige API key y permisos), pero **no a Postgres**.
   - Si se compromete `caddy`, solo llega a `web`.
   - `egress` da salida a la api. ⚠️ Restringir los destinos es tarea de F10.4.
   - `postgres` también tiene usuario `postgres` como superusuario de arranque. La app nunca lo usa: los roles propios llegan en F1.5.
4. **`caddy`:**
   - Usa el puerto 8080 en local.
   - En el VPS pasa a 80/443 con el dominio (F3.9). Hoy solo responde un texto fijo.
5. **`compose.dev.yaml`:**
   - Es un override separado, así el archivo base nunca publica Postgres.
   - Docker no publica puertos de un contenedor que solo está en redes `internal`. Por eso el override agrega una red puente `dev-host` solo en desarrollo.

## Cómo verificar
- [ ] `docker compose -f deploy/compose.yaml ps` muestra `postgres` como `healthy`.
- [ ] `docker compose -f deploy/compose.yaml port caddy 80` → `0.0.0.0:8080`.
- [ ] `docker compose -f deploy/compose.yaml port postgres 5432` (sin el override de desarrollo) → no muestra ningún puerto.
- [ ] `docker inspect misiondediosperu-postgres-1 --format '{{json .Config.Env}}'` no contiene la contraseña.

## Ataque de prueba
```powershell
# 1. La red data no tiene salida a Internet (debe FALLAR por timeout o error de red)
docker run --rm --network misiondediosperu_data alpine wget -T 5 -q -O- https://example.com

# 1b. Caddy no alcanza a Postgres (debe FALLAR: "bad address" o timeout)
docker compose -f deploy/compose.yaml exec caddy wget -T 3 -q -O- http://postgres:5432

# 2. Sin el override, Postgres no es alcanzable desde el host (debe dar TcpTestSucceeded : False)
docker compose -f deploy/compose.yaml up -d --force-recreate postgres
Test-NetConnection localhost -Port 5432 | Select-Object TcpTestSucceeded
docker compose -f deploy/compose.yaml -f deploy/compose.dev.yaml up -d   # volver al modo desarrollo
```

## ⏸ Commit manual
`chore(deploy): compose base con red interna, secretos y caddy (F0.8)`

## Correcciones
- **09/12/2026 (EVIDENCIA H11, regla R4):** se quitó `git commit` de los comandos. Ahora hay una pausa **⏸ Commit manual** y una comprobación de que el secreto no entra al índice.
