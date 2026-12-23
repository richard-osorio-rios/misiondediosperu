# Correcciones previas al plan 1.1 (09/12/2026)

Los comandos los ejecutas tú, en **PowerShell**, en el orden indicado. Pega los resultados en el chat.

---

## 2. Entorno de npm

```powershell
npm install -g npm@11.20.0
npm --version                  # debe mostrar 11.20.0
```
- `package.json` ya tiene `"packageManager": "npm@11.20.0"` y `engines: { node: ">=26 <27", npm: ">=11.20.0 <12" }`.
- Con `engine-strict=true`, npm 12 rechaza la instalación.
- **`package-lock.json`:** sí se regenera, pero en el punto 6 (cambian las dependencias), con npm 11.20.0.

---

## 3. Repositorio único

### 3.1 Diagnóstico
```powershell
cd D:\ProyectosWeb\MisiondeDiosPeru
git rev-parse --show-toplevel
git -C codigo rev-parse --show-toplevel
Test-Path codigo\.git
git status --short --branch
git branch --all
```

**Resultado esperado**, según los archivos que leí (`.git/HEAD` y la ausencia de `codigo/.git`):
- Los dos `rev-parse` muestran `D:/ProyectosWeb/MisiondeDiosPeru`.
- `Test-Path` → `False`.
- `## main...origin/main`.

Es decir, **ya hay un solo repositorio**: `codigo/` no es un repositorio anidado, solo una carpeta sin seguimiento. Si tu resultado es distinto, pégamelo antes de seguir.

### 3.2 Propuesta (se ejecuta en F0.2–F0.4, cada paso con su PASO.md)
| Paso | Qué | Comandos clave |
|---|---|---|
| F0.2 | Commit en `main` de lo pendiente | `git add index.html js/config.js llms.txt` → **⏸ Commit manual** `feat: número de WhatsApp confirmado` · `git add AUDITORIA-2026-12-08.md ANALISIS-PLAN-NEXTJS.md PLAN-DE-TRABAJO.md` → **⏸ Commit manual** `docs: auditoría 08/12, análisis y plan 1.0` |
| F0.3 | Rama `nextjs-dotnet` y el contenido de `codigo/` a la raíz | `git switch -c nextjs-dotnet` · `Get-ChildItem -Force codigo \| Move-Item -Destination .` · `Remove-Item codigo` · `.gitattributes`, `.editorconfig` y `.gitignore` raíz · `git add --renormalize .` |
| F0.4 | Sitio estático a `legacy/` y auditorías a `docs/auditorias/` | `git mv index.html css js assets robots.txt sitemap.xml llms.txt legacy/` · `git mv AUDITORIA*.md ANALISIS-PLAN-NEXTJS.md docs/auditorias/` · `git rm PLAN-DE-TRABAJO.md` (la 1.0 queda en el historial; la vigente es `docs/PLAN-DE-TRABAJO.md`) |

- **Sin perder historial:** `main` no se reescribe. Todo es un commit nuevo en `nextjs-dotnet`, y `git mv` conserva el seguimiento de los archivos (`git log --follow`).
- **Sin HEAD desacoplado:** siempre se trabaja con `git switch` sobre una rama con nombre.
- **Después de F0.3**, la regla "Claude escribe solo en `codigo/`" pasa a ser "solo dentro del repositorio en la rama `nextjs-dotnet`, nunca en `legacy/`". Lo confirmas tú en ese paso.

---

## 4. Verificación del estado actual

```powershell
# Backend: restore actualiza packages.lock.json (cambiaron las referencias de ArchitectureTests)
cd D:\ProyectosWeb\MisiondeDiosPeru\codigo\backend
dotnet restore MisionDeDiosPeru.sln
dotnet build MisionDeDiosPeru.sln
dotnet test --solution MisionDeDiosPeru.sln
dotnet package list --vulnerable --include-transitive

# Frontend: después del punto 6
cd ..\frontend\mision-de-dios-peru-web
npm ci
npm run typecheck; npm run lint; npm run build
npm audit
```

**Resultado esperado:**
- Backend: compila con 0 advertencias. **33 pruebas**: Domain 13 (permisos 5 + estados 8; tras el ADR 0003 se quitaron los 7 casos del `editor` y se agregó 1) · Application 7 (5 + 2 de política ambigua) · Architecture 13 (las 4 anteriores + 9 de deny-by-default). Ver `docs/auditorias/AUDITORIA-ARQUITECTURA-2026-12-09.md`. 0 paquetes vulnerables.
- Frontend: tipos, lint y build en verde, y `found 0 vulnerabilities`.

**Qué puedes marcar ✅ en la bitácora según tu resultado:**
| Fila | Condición para ✅ |
|---|---|
| F0.1 | `git status` muestra `On branch main` |
| F0.5 | `dotnet --version` 11.0.x, `node -v` v26.x, `npm -v` 11.20.0 |
| F0.6 | El árbol coincide con el README de `codigo/` |
| F1.1 + F1.2 | Build sin advertencias y `dotnet restore --locked-mode` sin errores |
| F0.13 | Las 33 pruebas en verde |
| F2.1 | `npm run build` en verde con el lint nuevo |

---

## 5. Deny-by-default robusto — ya aplicado en el código

| Archivo | Acción |
|---|---|
| `backend/src/MisionDeDiosPeru.Application/DependencyInjection.cs` | Modifica: el handler concreto ya no se registra; se crea con `ActivatorUtilities` dentro de la fábrica del decorador |
| `backend/src/MisionDeDiosPeru.Application/MisionDeDiosPeru.Application.csproj` | Modifica: `InternalsVisibleTo` para ArchitectureTests (nunca para Api) |
| `backend/tests/MisionDeDiosPeru.ArchitectureTests/MisionDeDiosPeru.ArchitectureTests.csproj` | Modifica: referencia a Api (mismo contenedor que `Program.cs`) |
| `backend/tests/MisionDeDiosPeru.ArchitectureTests/Handlers/HandlerRegistrationAudit.cs` | Nuevo |
| `backend/tests/MisionDeDiosPeru.ArchitectureTests/Handlers/HandlerAuthorizationTests.cs` | Nuevo: 7 pruebas |
| `backend/tests/MisionDeDiosPeru.Application.UnitTests/Authorization/{Fakes,RequestAuthorizationTests}.cs` | Modifica: testigo `RegistroDeEjecucion`, porque el handler concreto ya no se puede resolver |

**F1.13 (FallbackPolicy) sigue en el plan** como capa 1 (`docs/PLAN-DE-TRABAJO.md`, Fase 1).

⚠️ No lo compilé: aplica tu regla de no ejecutar comandos. Si falla, pégame el error.

---

## 6. Versiones del frontend

`package.json` y `eslint.config.mjs` ya están cambiados (ADR 0005). Para regenerar el lock con npm 11.20.0:
```powershell
cd D:\ProyectosWeb\MisiondeDiosPeru\codigo\frontend\mision-de-dios-peru-web
npm --version                          # 11.20.0
Remove-Item -Recurse -Force node_modules
npm install                            # regenera package-lock.json con las dependencias nuevas
npm ls eslint typescript eslint-config-next eslint-plugin-jsx-a11y
npm ci
npm run typecheck; npm run lint; npm run build
npm audit
```
- **Esperado de `npm ls`:** `eslint@9.39.5`, `typescript@6.0.3` (una sola versión), `eslint-config-next@16.5.1` y `eslint-plugin-jsx-a11y@6.10.2`, sin `invalid`.
- ⚠️ `npm install` mostrará `deprecated eslint@9.39.5`. Es el riesgo aceptado en el ADR 0005.

---

## 7. SQL: eliminar `stored-procedures/`

```powershell
Remove-Item -Recurse -Force D:\ProyectosWeb\MisiondeDiosPeru\codigo\database\stored-procedures
```
`database/README.md` ya explica la regla (ADR 0004).
