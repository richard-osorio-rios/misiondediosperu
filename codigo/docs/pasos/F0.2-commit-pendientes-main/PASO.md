# F0.2 — Commit en `main` de lo pendiente

**Estado:** ⬜ generado (09/12/2026). Solo el desarrollador lo pasa a ✅.
**Requisito previo:** F0.1. `git status` debe mostrar `On branch main`.

## Objetivo
Dejar `main` limpio antes de crear `nextjs-dotnet` (F0.3). Lo único sin seguimiento debe ser `codigo/`, que entra recién en F0.3 y en la rama nueva.

Hoy hay pendiente:
- **Modificados:**
  - `index.html`, `js/config.js` y `llms.txt`: número de WhatsApp confirmado (+51 986 242 387).
- **Sin seguimiento:**
  - `AUDITORIA-2026-12-08.md`
  - `ANALISIS-PLAN-NEXTJS.md`
  - `PLAN-DE-TRABAJO.md` (1.0)
  - `codigo/`

## Por qué
- `nextjs-dotnet` debe partir de un `main` que refleje lo que está en producción, y sin cambios mezclados.
- **Dos commits separados:** uno de producto (WhatsApp) y otro de documentación. Así cada commit tiene un solo motivo y se puede revertir por separado.
- **`codigo/` no va a `main`:** `main` es el sitio estático en producción hasta el go-live (F10.10).
- Referencias: [git-switch](https://git-scm.com/docs/git-switch) · [Conventional Commits 1.0](https://www.conventionalcommits.org/es/v1.0.0/).

## Seguridad (OWASP / ASVS)
| Control | Cómo |
|---|---|
| **A02 / A08: nada sensible en el historial** | Antes de cada `git add`, revisar el diff con `git diff --staged`. Se agrega archivo por archivo, **nunca `git add .`**, para no subir `codigo/` ni algo inesperado |
| **Integridad del registro** | Se corrige el falso positivo "HEAD desacoplado" de la auditoría antes de guardarla, para no dejar en el historial una instrucción incorrecta (`git switch main` sobre una rama que ya es `main`) |

## Comandos (los ejecutas tú)

### 1. Corregir la auditoría (a mano, en tu editor)
En `AUDITORIA-2026-12-08.md`:
- **Línea 104:** reemplaza el texto por:
  > ~~El repositorio está en HEAD desacoplado.~~ **Falso positivo (verificado 09/12):** `.git/HEAD` apunta a `refs/heads/main`. El estado se leyó de un resumen que mostraba `HEAD`. No requiere acción.
- **Línea 144:** reemplaza el texto por:
  > 3. Hacer commit de los cambios pendientes (F0.2).

### 2. Commits (los haces tú, a mano)
```powershell
cd D:\ProyectosWeb\MisiondeDiosPeru
git status --short --branch               # ## main...origin/main

# Preparar el commit 1: producto
git diff -- index.html js/config.js llms.txt
git add index.html js/config.js llms.txt
git diff --staged --stat                  # solo los 3 archivos
```

> **⏸ Commit manual 1:** `index.html`, `js/config.js`, `llms.txt`
> Mensaje sugerido: `feat: número de WhatsApp confirmado (+51 986 242 387)`

```powershell
# Preparar el commit 2: documentación
git add AUDITORIA-2026-12-08.md ANALISIS-PLAN-NEXTJS.md PLAN-DE-TRABAJO.md
git diff --staged --stat                  # solo los 3 documentos
```

> **⏸ Commit manual 2:** `AUDITORIA-2026-12-08.md`, `ANALISIS-PLAN-NEXTJS.md`, `PLAN-DE-TRABAJO.md`
> Mensaje sugerido: `docs: auditoría 08/12, análisis Next.js y plan de trabajo 1.0`

```powershell
git status --short --branch               # solo debe quedar: ?? codigo/
git log --oneline -3
```

> **⏸ Push manual:** `main` hacia `origin`, **después** del ataque de prueba de este paso.

⚠️ **El push publica el número de WhatsApp en el sitio**, si el hosting despliega desde `main`. El número ya está confirmado por la ONG, así que es el comportamiento esperado. Si no quieres publicarlo todavía, deja el push para antes de F0.3.

## Archivos
| Archivo | Acción |
|---|---|
| `AUDITORIA-2026-12-08.md` (raíz) | Modifica (tú): líneas 104 y 144 |
| `index.html`, `js/config.js`, `llms.txt` | Commit (ya estaban modificados) |
| `AUDITORIA-2026-12-08.md`, `ANALISIS-PLAN-NEXTJS.md`, `PLAN-DE-TRABAJO.md` | Commit (nuevos en el repo) |
| `codigo/docs/pasos/F0.2-commit-pendientes-main/PASO.md` | Nuevo (este archivo; se versiona en F0.3) |

## Explicación por secciones
1. **Revisar antes de agregar:** `git diff` antes del `add` muestra exactamente qué entra. `--staged --stat` confirma que no se coló nada más.
2. **Rutas explícitas en `git add`:** `git add .` subiría `codigo/` a `main`, y deshacerlo después ensucia el historial.
3. **PLAN 1.0 en `main`:** queda como registro histórico. La versión vigente es `codigo/docs/PLAN-DE-TRABAJO.md` (1.1), y en F0.4 la 1.0 se retira con `git rm`. Sigue en el historial.
4. **`AUDITORIA.md` (05/12):** no aparece en `git status`, o sea que ya está versionada. No se toca.

## Cómo verificar
- [ ] `git status --short --branch` → `## main...origin/main` y solo `?? codigo/`.
- [ ] `git log --oneline -3` muestra los 2 commits nuevos sobre `ba171e3`.
- [ ] `git show --stat HEAD~1` → solo los 3 archivos del sitio.
- [ ] En el sitio publicado, el botón de WhatsApp abre `wa.me/51986242387`.

## Ataque de prueba
Verifica que no subiste secretos ni rutas locales:
```powershell
git show HEAD~1 HEAD | Select-String -Pattern 'password|secret|apikey|api_key|token|D:\\'
```
**Resultado esperado: ninguna coincidencia.** Si aparece algo, **no hagas el push**: corrige el commit a mano mientras siga siendo local.

## ⏸ Commit manual
Los dos de la sección de comandos:
- `feat: número de WhatsApp confirmado (+51 986 242 387)`
- `docs: auditoría 08/12, análisis Next.js y plan de trabajo 1.0`

## Correcciones
- **09/12/2026 (EVIDENCIA H11, regla R4):** se quitaron `git commit` y `git push` de los comandos. Ahora hay pausas **⏸ Commit manual** y **⏸ Push manual**.
