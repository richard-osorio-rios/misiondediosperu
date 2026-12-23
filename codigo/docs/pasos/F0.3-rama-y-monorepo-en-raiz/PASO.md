# F0.3 — Rama `nextjs-dotnet`, contenido de `codigo/` a la raíz y normalización

**Estado:** ⬜ generado (09/12/2026). Solo el desarrollador lo pasa a ✅.
**Requisitos previos:**
- F0.2 hecho: `main` limpio, salvo `?? codigo/`.
- Verificaciones de `CORRECCIONES-2026-12-09.md` §4 en verde. Así los `packages.lock.json` y el `package-lock.json` que se versionan ya están actualizados.

## Objetivo
- Crear la rama de integración `nextjs-dotnet` desde `main`.
- Mover `backend/`, `frontend/`, `database/`, `deploy/`, `docs/`, `.github/`, `README.md`, `.gitattributes`, `.editorconfig` y `.gitignore` a la **raíz** del repositorio, que es la estructura del §2.1 del plan.
- Normalizar los fines de línea a LF.

## Por qué
- GitHub solo ejecuta los workflows que están en `/.github/workflows` de la raíz. Además, `ci.yml` y `dependabot.yml` usan rutas desde la raíz.
- `codigo/` era una carpeta de trabajo, no parte de la arquitectura.
- `.gitattributes` elimina los avisos `LF will be replaced by CRLF` y los diffs que cambian todas las líneas entre Windows y el CI de Linux.
- Referencias:
  - [gitattributes: eol](https://git-scm.com/docs/gitattributes#_eol)
  - [`git add --renormalize`](https://git-scm.com/docs/git-add#Documentation/git-add.txt---renormalize)
  - [EditorConfig](https://editorconfig.org)
  - [Workflows en `.github/workflows`](https://docs.github.com/actions/writing-workflows/about-workflows)

## Seguridad (OWASP / ASVS)
| Control | Cómo |
|---|---|
| **A02: secretos fuera del repo** | El `.gitignore` raíz ignora `.env*` (salvo `.env.example`), `deploy/secrets/*`, `*.pfx`, `*.key` y `*.pem` |
| **A08: integridad** | Sin `--force` y sin reescribir `main`; todo son commits nuevos en la rama |
| **Revisión antes del commit** | `git status` y `git diff --staged --stat` deben mostrar que no entra `bin/`, `obj/`, `node_modules/` ni `.next/` |

## Comandos
**Antes de empezar:** cierra Visual Studio, VS Code y `npm run dev`. Si algún archivo está abierto, `Move-Item` falla.
```powershell
cd D:\ProyectosWeb\MisiondeDiosPeru
git switch main
git status --short --branch                       # ## main...origin/main  +  ?? codigo/
git switch -c nextjs-dotnet

# 1. Mover el contenido de codigo/ a la raíz (incluye ocultos: .github, .gitignore, .gitattributes, .editorconfig)
Get-ChildItem -Force codigo | Move-Item -Destination .
Get-ChildItem -Force codigo                        # debe estar vacía
Remove-Item codigo

# 2. Preparar el commit de normalización (solo afecta a los archivos ya versionados: el sitio estático)
git add .gitattributes .editorconfig .gitignore
git add --renormalize .
git status --short
```

> **⏸ Commit manual 1:** lo que dejó en el índice `--renormalize`, más `.gitattributes`, `.editorconfig` y `.gitignore`.
> Mensaje sugerido: `chore: normalizar fines de línea con .gitattributes y .editorconfig`

```powershell
# 3. Preparar el commit del monorepo
git add backend frontend database deploy docs .github README.md
git status --short | Select-String -Pattern '/(bin|obj|node_modules|\.next)/'   # debe salir vacío
git diff --staged --stat | Select-Object -Last 1
```

> **⏸ Commit manual 2:** `backend/`, `frontend/`, `database/`, `deploy/`, `docs/`, `.github/` y `README.md`.
> Mensaje sugerido: `feat: monorepo Next.js + ASP.NET Core (backend, frontend, database, deploy, docs, CI)`
> **Antes de confirmar:** el `Select-String` de arriba debe salir vacío.

## Archivos
| Archivo | Acción |
|---|---|
| `.gitattributes` | Nuevo: LF, CRLF para `.ps1`/`.cmd`/`.bat`/`.sln` y binarios marcados |
| `.editorconfig` | Nuevo: solo formato, **sin severidades** (ver §2) |
| `.gitignore` | Nuevo (raíz): secretos, .NET, Node y sistema operativo |
| `backend/`, `frontend/`, `database/`, `deploy/`, `docs/`, `.github/`, `README.md` | Se mueven desde `codigo/` |

## Explicación por secciones
1. **`.gitattributes`:**
   - `* text=auto eol=lf` guarda todo en LF.
   - `.sln` y los scripts de Windows van en CRLF, porque es lo que esperan Visual Studio y `cmd`.
   - Los binarios se marcan para que Git no intente convertirlos.
2. **`.editorconfig` sin severidades:** con `TreatWarningsAsErrors`, una regla `dotnet_diagnostic.*.severity = warning` rompería el build. Endurecer el estilo de código requiere su propio ADR.
3. **Dos `.gitignore`:**
   - El raíz cubre lo transversal, sobre todo los secretos.
   - Los de `backend/` y `frontend/` quedan como red de seguridad local.
4. **Dos commits:** si la normalización y la estructura van juntas, el diff de la normalización queda escondido entre cientos de archivos nuevos.
5. **El historial no se pierde:** `main` queda igual y la rama parte de su último commit.

## Cómo verificar
- [ ] `git branch --show-current` → `nextjs-dotnet`.
- [ ] `Test-Path codigo` → `False`. `backend\MisionDeDiosPeru.sln` abre en Visual Studio.
- [ ] `git add --renormalize .` seguido de `git status` no deja cambios pendientes.
- [ ] `git ls-files | Select-String '/(bin|obj|node_modules)/'` → vacío.
- [ ] `dotnet build backend/MisionDeDiosPeru.sln` sigue en verde: las rutas `..\docs` de la solución no cambian.

## Ataque de prueba
Simula un secreto accidental:
```powershell
"POSTGRES_PASSWORD=prueba" | Set-Content .env
git status --short            # .env NO debe aparecer
Remove-Item .env
```

## ⏸ Commit manual
Los dos de la sección de comandos.

## Correcciones
- **09/12/2026 (EVIDENCIA H11, regla R4):** se quitaron los `git commit` de los comandos. Ahora hay pausas **⏸ Commit manual**. La rama `nextjs-dotnet` la creas tú con `git switch -c`.

## Cambio de regla (te toca confirmarlo)
Desde este paso `codigo/` ya no existe. Propuesta para la regla 2:

> Claude escribe archivos **solo dentro del repositorio, en la rama `nextjs-dotnet`, y nunca en `legacy/`**.

Hasta que la confirmes, sigo sin escribir fuera de lo que me autorices.
