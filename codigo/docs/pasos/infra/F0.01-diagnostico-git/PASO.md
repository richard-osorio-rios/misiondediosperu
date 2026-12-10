# F0.1 — Diagnosticar y arreglar HEAD desacoplado sin perder commits

## 1. Objetivo
Confirmar en qué rama está el repositorio, que no hay commits perdidos y que está sincronizado con GitHub antes de crear ramas nuevas.

## ⚠️ Corrección importante: el repositorio NO está en HEAD desacoplado

Antes de generar este paso leí los archivos internos de git (sin ejecutar comandos):

| Archivo | Contenido | Significado |
|---|---|---|
| `.git/HEAD` | `ref: refs/heads/main` | **Estás en la rama `main`.** Si HEAD estuviera desacoplado, contendría un hash y no `ref: …` |
| `.git/refs/heads/main` | `ba171e3…` | `main` apunta al commit "se agrega tagmaneger2" |
| `.git/refs/remotes/origin/main` | `ba171e3…` | GitHub (`origin`) apunta al **mismo commit**: estás sincronizado |
| `.git/logs/HEAD` (reflog) | Nunca hubo un `checkout` a un commit suelto | En la historia nunca hubo HEAD desacoplado |

**El diagnóstico de "HEAD desacoplado" de la auditoría del 8/12 y del plan estaba equivocado.** Se basó en un resumen automático del estado del repositorio que mostraba `Current branch: HEAD`; ese dato no era fiable y no lo verifiqué. Te pido disculpas.

Este paso pasa de "arreglar" a **verificar**. Si ves lo que esperamos, no hay nada que arreglar. Si ves otra cosa, la sección 6 cubre ese caso.

Dos cosas que te tocan, porque yo no puedo editar fuera de `/codigo`:
- En `AUDITORIA-2026-12-08.md`, sección "Repositorio git", el primer punto (HEAD desacoplado) es incorrecto. Puedes tacharlo o borrarlo.
- En `PLAN-DE-TRABAJO.md`, F0.1 puede quedar como "Verificar el estado de git".

### Otros datos que vi en el reflog
- **Existió una rama `fix/auditoria`.** Se creó y se abandonó sin commits: el reflog muestra que entraste y saliste al instante. Ya no existe, y no se perdió nada.
- **Las fechas de los commits retroceden.** "se agrega tagmaneger2" tiene una fecha **anterior** a su commit padre ("se agrega tagmaneger"): el 6/12 frente al 7/12. Esto suele pasar cuando el reloj de Windows se cambió a mano o no está sincronizado. No rompe nada, pero desordena el historial. Lo revisas en el paso 7 de los comandos.

## 2. Por qué
Antes de crear la rama `nextjs-dotnet` (F0.3), hay que estar seguros de partir de `main` y de que no hay commits sin rama que se puedan perder: git los borra con el tiempo (`gc`). También hay que confirmar que tu copia local y GitHub coinciden.
- Qué es HEAD: https://git-scm.com/book/es/v2/Ramificaciones-en-Git-%C2%BFQu%C3%A9-es-una-rama%3F
- HEAD desacoplado: https://git-scm.com/docs/git-checkout#_detached_head
- `git fsck`: https://git-scm.com/docs/git-fsck

## 3. Seguridad
- **A08 (integridad del software y los datos):** `git fsck` verifica que los objetos del repositorio no estén corruptos.
- **A02 (configuración):** confirmar a qué remoto se suben los cambios. El repositorio de GitHub va a contener documentación de arquitectura y seguridad, así que conviene saber si es **público o privado** (paso 6 de los comandos).

## 4. Requisitos previos
- F0.0 ✅ (decisiones confirmadas).

## 5. Comandos (ejecútalos en orden, en PowerShell, desde la raíz del proyecto)

Ninguno de estos comandos cambia nada: solo leen.

```powershell
# 1. ¿En qué rama estoy? Debe decir "On branch main".
git status

# 2. Ramas locales y su relación con GitHub.
#    Esperado: "* main ba171e3 [origin/main] se agrega tagmaneger2"
git branch -vv

# 3. Traer el estado actual de GitHub (no modifica tus archivos).
git fetch origin

# 4. ¿Hay diferencias con GitHub? Esperado: "0	0" (0 commits por delante y 0 por detrás).
git rev-list --left-right --count main...origin/main

# 5. ¿Hay commits huérfanos o objetos dañados?
#    Esperado: ninguna línea "dangling commit" ni errores.
#    ("dangling blob" puede aparecer y es inofensivo: son archivos que preparaste con add y nunca confirmaste.)
git fsck --no-reflogs

# 6. ¿A qué repositorio se sube? Después revisa en GitHub si es público o privado.
git remote -v

# 7. Historial con fechas, para ver el problema del reloj.
git log --format="%h %ad %s" --date=iso
```

**Para el reloj de Windows:** Configuración → Hora e idioma → Fecha y hora → activa "Establecer la hora automáticamente" y pulsa "Sincronizar ahora".

## 6. Si NO ves lo esperado

| Lo que ves | Qué significa | Qué hacer |
|---|---|---|
| `HEAD detached at …` en el paso 1 | HEAD está suelto | Antes de nada, guarda el commit actual: `git branch rescate-head` y luego `git switch main`. **Pégame la salida antes de seguir** |
| `dangling commit <hash>` en el paso 5 | Hay un commit sin rama | No lo borres: `git show <hash> --stat` y pégame la salida. Si sirve, se rescata con `git branch rescate <hash>` |
| En el paso 4, un número distinto de 0 | Local y GitHub están desincronizados | Pégame la salida antes de hacer `push` o `pull` |
| Un error de `fsck` (`missing`, `broken`) | Objetos dañados | No hagas nada más y pégame la salida |

## 7. Tabla de archivos

Este paso no crea ni modifica archivos.

| Archivo en /archivos | Destino real | Acción | Qué hacer |
|---|---|---|---|
| — | — | — | — |

## 8. Explicación por secciones
- **`.git/HEAD`:** es un archivo de texto. Normalmente dice `ref: refs/heads/<rama>`, una referencia simbólica a la rama actual. Con HEAD desacoplado contiene directamente un hash, y los commits que hagas ahí no quedan en ninguna rama.
- **`git rev-list --left-right --count A...B`:** cuenta los commits que tiene A y no B (izquierda) y los que tiene B y no A (derecha). Es la forma exacta de saber si estás por delante o por detrás de GitHub.
- **`git fsck --no-reflogs`:** sin `--no-reflogs`, los commits que solo aparecen en el reflog no cuentan como huérfanos. Con la opción, sí: así ves lo que está realmente en riesgo de perderse.

## 9. Cómo verificar
✔ `git status` dice **`On branch main`**, el paso 4 da **`0	0`** y `fsck` no muestra `dangling commit`.

## 10. Ataque de prueba
No aplica.

## 11. Commit sugerido
Este paso no genera commit, porque no cambia archivos. El commit de los archivos pendientes llega en **F0.2**.

---

## Correcciones
*(vacío)*
