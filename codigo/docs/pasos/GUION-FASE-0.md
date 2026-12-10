# Guion único: cierre de la Fase 0

**Un solo recorrido, de arriba abajo, en PowerShell.** El detalle de cada bloque está en su PASO.md.

**Reglas del recorrido:**
- Si un comando falla, **detente** y pega el error. No sigas al bloque siguiente.
- Al final pegas **un solo archivo** (la transcripción) y yo marco qué pasa a ✅.
- **Los commits y los push los haces tú, a mano.** El guion no tiene ningún `git commit` ni `git push`. Donde hace falta uno verás una pausa **⏸ Commit manual** con los archivos y el mensaje sugerido. Haz el commit a tu manera y sigue al bloque siguiente. Las pausas no se pueden saltar: los bloques siguientes dependen de ese commit.

```powershell
Start-Transcript -Path "$env:USERPROFILE\Desktop\fase0-transcripcion.txt"
```

---

## Bloque 0: herramientas (corrección 2 y F0.5)
```powershell
npm install -g npm@11.20.0      # reversión pedida por ti; es la única instalación global, y la apruebas tú
dotnet --version                # 11.0.1xx
node -v                         # v26.x
npm -v                          # 11.20.0
git --version
docker version                  # solo si vas a hacer el bloque 5
```

## Bloque 1: verificación del código, todavía en `codigo/` (correcciones 4, 5, 6 y 7)
Cierra Visual Studio y VS Code antes de empezar.
```powershell
cd D:\ProyectosWeb\MisiondeDiosPeru\codigo

# 7. SQL: eliminar stored-procedures
Remove-Item -Recurse -Force database\stored-procedures

# Backend
dotnet restore backend\MisionDeDiosPeru.sln
dotnet build backend\MisionDeDiosPeru.sln --no-restore
dotnet test --solution backend\MisionDeDiosPeru.sln --no-build      # 33 pruebas en verde
dotnet package list --project backend\MisionDeDiosPeru.sln --vulnerable --include-transitive

# Frontend: regenera package-lock.json con npm 11.20.0 (ADR 0005)
cd frontend\mision-de-dios-peru-web
Remove-Item -Recurse -Force node_modules, .next -ErrorAction SilentlyContinue
npm install
npm ls eslint typescript eslint-config-next eslint-plugin-jsx-a11y
npm ci
npm run typecheck
npm run lint
npm run build
npm audit
cd D:\ProyectosWeb\MisiondeDiosPeru
```
⚠️ Si `dotnet package list --project` no acepta un `.sln` en tu SDK, usa `dotnet list backend\MisionDeDiosPeru.sln package --vulnerable --include-transitive`.

## Bloque 2: F0.2, lo pendiente en `main`
**Antes:** edita a mano las líneas 104 y 144 de `AUDITORIA-2026-12-08.md`. El texto de reemplazo está en `F0.2-commit-pendientes-main/PASO.md`.
```powershell
git switch main
```

> **⏸ Commit manual (2 commits en `main`)**
> | # | Archivos | Mensaje sugerido |
> |---|---|---|
> | 1 | `index.html`, `js/config.js`, `llms.txt` | `feat: número de WhatsApp confirmado (+51 986 242 387)` |
> | 2 | `AUDITORIA-2026-12-08.md`, `ANALISIS-PLAN-NEXTJS.md`, `PLAN-DE-TRABAJO.md` | `docs: auditoría 08/12, análisis Next.js y plan de trabajo 1.0` |
>
> **No incluyas `codigo/`**: entra en el bloque 3, en otra rama.

```powershell
git status --short --branch     # después de tus commits, solo: ?? codigo/
```

## Bloque 3: F0.3, rama `nextjs-dotnet` y monorepo en la raíz
```powershell
git switch -c nextjs-dotnet
Get-ChildItem -Force codigo | Move-Item -Destination .
Remove-Item codigo

git add .gitattributes .editorconfig .gitignore
git add --renormalize .
```

> **⏸ Commit manual 3:** lo que dejó en el índice `--renormalize`, más los tres archivos de configuración.
> Mensaje sugerido: `chore: normalizar fines de línea con .gitattributes y .editorconfig`

```powershell
git add backend frontend database deploy docs .github README.md
git status --short | Select-String -Pattern '/(bin|obj|node_modules|\.next)/'   # debe salir vacío
```

> **⏸ Commit manual 4:** `backend/`, `frontend/`, `database/`, `deploy/`, `docs/`, `.github/` y `README.md`.
> Mensaje sugerido: `feat: monorepo Next.js + ASP.NET Core (backend, frontend, database, deploy, docs, CI)`
> **Antes de confirmar**, comprueba que no entra nada de `bin/`, `obj/`, `node_modules/` ni `.next/` (el `Select-String` de arriba debe salir vacío).

## Bloque 4: F0.4, `legacy/` y auditorías
```powershell
New-Item -ItemType Directory -Force legacy, docs\auditorias | Out-Null
git mv index.html css js assets robots.txt sitemap.xml llms.txt legacy/
if (git ls-files .vscode) { git mv .vscode legacy/ } else { Move-Item .vscode legacy\ }
git mv AUDITORIA.md AUDITORIA-2026-12-08.md ANALISIS-PLAN-NEXTJS.md docs/auditorias/
git rm PLAN-DE-TRABAJO.md
git ls-files | Where-Object { $_ -notmatch '^(backend|frontend|database|deploy|docs|legacy|\.github)/' }
```

> **⏸ Commit manual 5:** los movimientos de `git mv` y el borrado de `PLAN-DE-TRABAJO.md` (ya están en el índice).
> Mensaje sugerido: `chore: sitio estático a legacy/ y auditorías a docs/auditorias/`

```powershell
# Comprobación: después de mover, el backend compila igual
dotnet build backend\MisionDeDiosPeru.sln
```

## Bloque 5: F0.8, Docker Compose (sáltalo si no tienes Docker)
```powershell
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes) | Set-Content -NoNewline -Encoding ascii deploy\secrets\postgres_password.txt
git status --short deploy                          # el .txt NO aparece

docker compose -f deploy/compose.yaml config --quiet
docker compose -f deploy/compose.yaml -f deploy/compose.dev.yaml up -d
Start-Sleep -Seconds 20
docker compose -f deploy/compose.yaml ps
curl.exe -i http://localhost:8080

# Ataques (los dos deben FALLAR): la red data no sale a Internet; caddy no ve a postgres
docker run --rm --network misiondediosperu_data alpine wget -T 5 -q -O- https://example.com
docker compose -f deploy/compose.yaml exec caddy wget -T 3 -q -O- http://postgres:5432
Test-NetConnection localhost -Port 5432 | Select-Object TcpTestSucceeded     # True (override de desarrollo)
```

## Bloque 6: publicar y primer CI (F0.11)
> **⏸ Push manual:** sube `main` y después `nextjs-dotnet` (la primera vez, con seguimiento del remoto).

Luego, en GitHub, mira la pestaña **Actions**: el push a `nextjs-dotnet` ejecuta los jobs `backend`, `frontend` y `secretos`.

## Bloque 7: P1, inventario DNS (solo lectura)
```powershell
$d = 'misiondediosperu.com'
Resolve-DnsName $d -Type NS;  Resolve-DnsName $d -Type A;  Resolve-DnsName "www.$d" -Type CNAME
Resolve-DnsName $d -Type MX;  Resolve-DnsName $d -Type TXT; Resolve-DnsName "_dmarc.$d" -Type TXT
Resolve-DnsName $d -Type DS -ErrorAction SilentlyContinue
```

```powershell
Stop-Transcript
```

---

## Qué pegar
1. El archivo `Desktop\fase0-transcripcion.txt` completo. Si es muy largo, pega desde el primer error, o los resultados de los bloques 1, 5 y 7.
2. El estado de los 3 jobs del CI: ✅ o ❌, y el log del que falle.
3. Tus respuestas a las 3 preguntas de F0.10.
4. Tu confirmación de la nueva regla 2 (F0.3): *"Claude escribe solo dentro del repositorio, rama `nextjs-dotnet`, nunca en `legacy/`"*.

Con eso:
- Creo `docs/pasos/P1-dns-cloudflare/inventario.md`.
- Te digo exactamente qué filas de la bitácora puedes pasar a ✅.
- Entrego la **Fase 1 completa de una vez**, con el mismo formato.
