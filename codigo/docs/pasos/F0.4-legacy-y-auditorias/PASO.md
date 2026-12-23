# F0.4 — Sitio estático a `legacy/` y auditorías a `docs/auditorias/`

**Estado:** ⬜ generado (09/12/2026). Solo el desarrollador lo pasa a ✅.
**Requisito previo:** F0.3, en la rama `nextjs-dotnet`.

## Objetivo
Que en la raíz de `nextjs-dotnet` quede solo la arquitectura nueva:
- El sitio actual (`index.html`, `css/`, `js/`, `assets/`, `robots.txt`, `sitemap.xml`, `llms.txt` y `.vscode/` de Live Server) pasa a `legacy/`, como referencia para la paridad de F2 y F3.
- Las auditorías y el análisis pasan a `docs/auditorias/`.
- El plan 1.0 se retira. La versión vigente es `docs/PLAN-DE-TRABAJO.md` 1.1.

## Por qué
- Si el sitio viejo queda mezclado en la raíz, no se distingue qué es producción y qué es la reconstrucción.
- `git mv` conserva la trazabilidad de cada archivo (`git log --follow legacy/index.html`).
- `main` no cambia: sigue sirviendo el sitio en producción desde la raíz hasta el go-live (F10.10).
- Referencia: [git-mv](https://git-scm.com/docs/git-mv).

## Seguridad (OWASP / ASVS)
| Control | Cómo |
|---|---|
| **A05: superficie mínima** | `legacy/` nunca se despliega desde `nextjs-dotnet`. Ningún Dockerfile ni Caddyfile apunta a esa carpeta |
| **Trazabilidad** | `docs/trazabilidad.md` ya enlaza `auditorias/AUDITORIA*.md` |

## Comandos
```powershell
cd D:\ProyectosWeb\MisiondeDiosPeru
git branch --show-current                         # nextjs-dotnet

New-Item -ItemType Directory -Force legacy, docs\auditorias | Out-Null   # docs\auditorias ya trae la auditoría de arquitectura
git mv index.html css js assets robots.txt sitemap.xml llms.txt legacy/
git ls-files .vscode                              # si muestra algo, está versionada:
git mv .vscode legacy/                            # (omite esta línea si no mostró nada)

git mv AUDITORIA.md AUDITORIA-2026-12-08.md ANALISIS-PLAN-NEXTJS.md docs/auditorias/
git rm PLAN-DE-TRABAJO.md

# En la raíz solo debe quedar esto:
git ls-files | Where-Object { $_ -notmatch '^(backend|frontend|database|deploy|docs|legacy|\.github)/' }
#   .editorconfig  .gitattributes  .gitignore  README.md
```

> **⏸ Commit manual:** los movimientos de `git mv` y el borrado de `PLAN-DE-TRABAJO.md` (ya están en el índice).
> Mensaje sugerido: `chore: sitio estático a legacy/ y auditorías a docs/auditorias/`
Si la carpeta `.vscode` no estaba versionada, muévela a mano: `Move-Item .vscode legacy\`.

## Archivos
| Archivo | Acción |
|---|---|
| `legacy/{index.html,css,js,assets,robots.txt,sitemap.xml,llms.txt,.vscode}` | Se mueve |
| `docs/auditorias/{AUDITORIA.md,AUDITORIA-2026-12-08.md,ANALISIS-PLAN-NEXTJS.md}` | Se mueve |
| `PLAN-DE-TRABAJO.md` (1.0) | Se elimina (queda en el historial y en `main`) |

## Explicación por secciones
1. **Una sola llamada a `git mv` con varios orígenes:** cuando el último argumento es una carpeta que existe, Git mueve todo adentro.
2. **`.vscode/`:** solo configura el puerto de Live Server (5501) del sitio viejo. Por eso va con él.
3. **El plan 1.0:** se borra en lugar de moverse, para que no haya dos planes en la rama. Sigue en el historial.

## Cómo verificar
- [ ] Abrir `legacy/index.html` con Live Server: carga con estilos e imágenes. Las rutas son relativas (`./css`, `./assets`), así que no se rompen.
- [ ] `git log --follow --oneline legacy/index.html` muestra los commits de `main`.
- [ ] El filtro de `git ls-files` devuelve solo los 4 archivos raíz.

## Ataque de prueba
Confirma que nada del despliegue nuevo publica `legacy/`:
```powershell
Select-String -Path deploy\*.yaml, deploy\caddy\Caddyfile -Pattern 'legacy'
```
**Resultado esperado:** ninguna coincidencia.

## ⏸ Commit manual
`chore: sitio estático a legacy/ y auditorías a docs/auditorias/`

## Correcciones
- **09/12/2026 (EVIDENCIA H11, regla R4):** se quitó `git commit` de los comandos. Ahora hay una pausa **⏸ Commit manual**.
