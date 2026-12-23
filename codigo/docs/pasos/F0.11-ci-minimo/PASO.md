# F0.11 — CI mínimo

**Estado:** ⬜ generado (09/12/2026). Solo el desarrollador lo pasa a ✅.
**Requisito previo:** F0.3 (rama `nextjs-dotnet` con el contenido de `codigo/` movido a la raíz). Antes de eso, GitHub no encuentra `.github/` en la raíz y el CI no se ejecuta.

## Objetivo
En cada PR y en cada push a `main` o `nextjs-dotnet`:
- **Backend:** restauración en modo bloqueado, build Release, pruebas y paquetes vulnerables.
- **Frontend:** `npm ci`, tipos, lint, build y `npm audit`.
- **Secretos:** gitleaks sobre todo el historial.
- **Dependabot:** actualizaciones semanales de NuGet, npm y GitHub Actions.

## Por qué
- "Pasa en mi máquina" no es una garantía. El CI ejecuta lo mismo, limpio, en cada cambio.
- Referencias: [GitHub Actions](https://docs.github.com/actions) · [Dependabot](https://docs.github.com/code-security/dependabot/working-with-dependabot/dependabot-options-reference) · [gitleaks-action](https://github.com/gitleaks/gitleaks-action) · [setup-dotnet](https://github.com/actions/setup-dotnet).

## Seguridad (OWASP / ASVS)
| Control | Dónde |
|---|---|
| **A03 Cadena de suministro** | `--locked-mode`, `npm ci`, `npm audit`, `dotnet package list --vulnerable` y Dependabot |
| **A02 Secretos** | gitleaks con `fetch-depth: 0` |
| **A01 Mínimo privilegio** | `permissions: contents: read` |
| ⚠️ Pendiente para F10.7 | Fijar las acciones por SHA de commit |

## Comandos (los ejecutas tú, después de F0.3)
```powershell
# 1. Generar los lock files de NuGet si no están en el repositorio (locked mode los exige)
cd backend
dotnet restore MisionDeDiosPeru.sln
cd ..

# 2. Preparar el commit
git add .github backend
git status --short | Select-String -Pattern '/(bin|obj)/'   # debe salir vacío
```

> **⏸ Commit manual:** `.github/` y los `packages.lock.json` de `backend/`. Si ya entraron en el commit del monorepo (F0.3), no hay nada que confirmar.
> Mensaje sugerido: `ci: CI mínimo con build, pruebas, gitleaks y dependabot (F0.11)`
>
> **⏸ Push manual:** `nextjs-dotnet` hacia `origin`. La primera vez, con seguimiento del remoto.

Luego abre un PR de prueba en GitHub hacia `nextjs-dotnet`.

## Archivos
| Archivo | Acción |
|---|---|
| `codigo/.github/workflows/ci.yml` | Nuevo (va a la raíz del repo en F0.3) |
| `codigo/.github/dependabot.yml` | Nuevo (va a la raíz del repo en F0.3) |

## Explicación por secciones
1. **`permissions` y `concurrency`:** token de solo lectura, y se cancelan las ejecuciones viejas de la misma rama.
2. **Job `backend`:**
   - `global-json-file`: el CI usa el mismo SDK que tu `global.json`.
   - `--locked-mode`: falla si alguien cambió una versión sin actualizar `packages.lock.json`.
   - Pruebas con `dotnet test --solution`, que es la sintaxis de Microsoft.Testing.Platform.
   - ⚠️ El filtro de vulnerables busca "High/Critical" en la salida. Verifica el formato en tu primer PR.
3. **Job `frontend`:**
   - Node desde `.nvmrc`.
   - Se instala npm 11.20.0 **en el runner**, que es efímero: no afecta a ningún equipo. Lo exige `engines` + `engine-strict`.
   - Luego `npm ci`, tipos, lint, build y audit con nivel `high`.
4. **Job `secretos`:** gitleaks sobre todo el historial. ⚠️ Es gratis en cuentas personales; en una organización hace falta una licencia.
5. **Dependabot:**
   - Agrupa Microsoft, pruebas y Next/React.
   - **Ignora los saltos mayores de ESLint, TypeScript y @types/node** por el ADR 0005.

## Cómo verificar
- [ ] Un PR de prueba muestra 3 checks en verde: `backend`, `frontend` y `secretos`.
- [ ] En *Insights → Dependency graph → Dependabot* aparecen los 3 ecosistemas.

## Ataque de prueba
1. En una rama descartable, agrega a cualquier archivo una línea con una clave falsa con formato real, por ejemplo `AWS_SECRET_ACCESS_KEY=AKIA` seguido de 16 caracteres en mayúsculas.
2. Abre el PR: el job **secretos debe fallar**.
3. Después borra la rama. **No la fusiones:** el secreto quedaría en el historial.

## ⏸ Commit manual
`ci: CI mínimo con build, pruebas, gitleaks y dependabot (F0.11)`

## Correcciones
- **09/12/2026 (EVIDENCIA H11, regla R4):** se quitaron `git commit` y `git push` de los comandos. Ahora hay pausas **⏸ Commit manual** y **⏸ Push manual**.
