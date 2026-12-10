# ADR 0005 — Versiones del frontend y regla de versiones soportadas

**Estado:** Aceptado · **Fecha:** 09/12/2026 · **Reemplaza:** la configuración del 09/12/2026 con ESLint 10, `eslint-plugin-jsx-a11y-x` y el alias `typescript7`

## Contexto
- Al pedir "las últimas versiones", se instalaron ESLint 10 y TypeScript 7.
- `eslint-config-next` 16.5.1 (la configuración oficial de Next.js) declara las dependencias peer `eslint >=9` y `typescript >=4.8.4 <6.1`, y sus plugins internos (`eslint-plugin-import`, `eslint-plugin-react`, `eslint-plugin-jsx-a11y`) solo admiten ESLint hasta la 9.
- Para usar ESLint 10 hubo que reemplazar `eslint-config-next` por piezas sueltas y un fork (`eslint-plugin-jsx-a11y-x`, unas 785 mil descargas semanales frente a 66 millones del plugin estándar).
- Para usar TypeScript 7 hubo que instalar dos TypeScript a la vez, con un alias.
- Las dos cosas aumentan la superficie de la cadena de suministro (OWASP A03) y el mantenimiento.

## Decisión
1. **Regla de versiones del proyecto:** se usan las versiones estables que soporta oficialmente el framework, no la última publicada. No se usa ningún fork con poca adopción sin un ADR.
2. **Versiones fijadas** (exactas, con `save-exact` y `package-lock.json`):

| Paquete | Versión |
|---|---|
| Node.js | 26 LTS (`engines: >=26 <27`, `.nvmrc`) |
| npm | 11.20.0 (`packageManager`, `engines: >=11.20.0 <12`, `engine-strict`) |
| next / react / react-dom | 16.5.1 / 19.3.1 / 19.3.1 |
| typescript | 6.0.3 (una sola versión) |
| eslint | 9.39.5 |
| eslint-config-next | 16.5.1 |
| eslint-plugin-jsx-a11y | 6.10.2 (reglas `strict` además de las de Next) |

3. **Se eliminan** `typescript7`, `eslint-plugin-jsx-a11y-x`, `typescript-eslint` como dependencia directa, `@eslint/js`, `@next/eslint-plugin-next` (directo) y `eslint-plugin-react-hooks` (directo). Todos llegan a través de `eslint-config-next`.
4. **Dependabot** propone las actualizaciones. Un salto de versión mayor de ESLint o TypeScript se acepta solo cuando `eslint-config-next` lo soporte.

## Alternativas consideradas
| Alternativa | Por qué no |
|---|---|
| ESLint 10 con configuración manual y el fork | Fuera del soporte oficial de Next.js; el fork tiene poca adopción |
| TypeScript 7 con alias | Dos compiladores y comportamiento distinto entre `tsc` y el lint; frágil |
| `--legacy-peer-deps` | Oculta incompatibilidades reales |

## Consecuencias
- ➕ La cadena de herramientas es la que Next.js prueba y documenta.
- ➕ Menos dependencias directas que mantener.
- ➖ ⚠️ **ESLint 9 ya no tiene soporte del equipo de ESLint** (npm lo marca como `deprecated`). Riesgo aceptado: solo se usa en desarrollo y CI y no llega a producción. Se revisa en cada versión menor de Next.js; Dependabot avisará cuando `eslint-config-next` admita ESLint 10.
- ➖ `npm outdated` mostrará `eslint` 10 y `typescript` 7: es lo esperado.
