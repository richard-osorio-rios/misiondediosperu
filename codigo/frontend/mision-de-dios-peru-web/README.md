# mision-de-dios-peru-web

Sitio público y panel `/admin` en Next.js. Es la **única** pieza que habla con la API del backend, y lo hace solo desde el servidor (patrón BFF).

## Primera vez (desde esta carpeta)

```powershell
npm ci
```

Instala exactamente las versiones de `package-lock.json`.

**Regla de versiones (ADR 0005):** las estables que soporta oficialmente Next.js, no la última publicada.

| Paquete | Versión | Por qué esta |
|---|---|---|
| Node.js | 26 LTS | `.nvmrc` + `engines` |
| npm | 11.20.0 | `packageManager` + `engines` (`engine-strict`) |
| Next.js / React | 16.5.1 / 19.3.1 | Estables actuales |
| ESLint | 9.39.5 | La que soporta `eslint-config-next` 16.5.1 (sus plugins no admiten ESLint 10) ⚠️ ESLint 9 ya no tiene soporte del equipo de ESLint: riesgo aceptado en ADR 0005 |
| TypeScript | 6.0.3 | `eslint-config-next` exige `<6.1` |
| eslint-config-next | 16.5.1 | Configuración oficial de Next.js |
| eslint-plugin-jsx-a11y | 6.10.2 | Plugin estándar: accesibilidad en modo estricto |

`npm outdated` mostrará `eslint` 10 y `typescript` 7 como disponibles. No se actualizan hasta que `eslint-config-next` los soporte (Dependabot avisa).

**Revisar actualizaciones:** `npm outdated`. **Revisar vulnerabilidades:** `npm audit`.

## Ejecutar

| Acción | Comando |
|---|---|
| Desarrollo | `npm run dev` → http://localhost:3000 |
| Build de producción | `npm run build` |
| Lint | `npm run lint` |
| Tipos | `npm run typecheck` |

## Estructura de `src/`

Las carpetas se crean con su primer archivo, en el paso del plan que les corresponde.

| Carpeta | Contenido |
|---|---|
| `app/` | Rutas (App Router): `layout.tsx`, `page.tsx` |
| `styles/` | `tokens.css` (colores AA) y `globals.css` |
| `server/` | ⛔ Solo servidor: cliente de la API y sesión/permisos (F2.2) |
| `lib/` | Compartido sin secretos: esquemas Zod |
| `components/` | `ui/`, `layout/`, `public/`, `admin/` (islas cliente: `*.client.tsx`) |

## Reglas

1. **Server Components por defecto.** `'use client'` solo donde haga falta estado o eventos del navegador.
2. **`src/server/**` nunca se importa desde el cliente** (ESLint lo bloquea; `server-only` desde F2.2).
3. **Sin `dangerouslySetInnerHTML`**, salvo el componente JSON-LD.
4. **Sin CDN:** fuentes con `next/font` e imágenes con `next/image`.
5. **Dependencias con versión exacta** y `package-lock.json` versionado.
