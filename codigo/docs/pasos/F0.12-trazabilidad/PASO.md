# F0.12 — Matriz de trazabilidad

**Estado:** ⬜ generado (09/12/2026). Solo el desarrollador lo pasa a ✅.

## Objetivo
Tener `docs/trazabilidad.md` con cada hallazgo de las dos auditorías, cada control OWASP Top 10:2025 y cada capítulo ASVS asignados a una fase y con su estado.

## Por qué
- Sin esta matriz, un hallazgo de la auditoría puede quedar sin resolver sin que nadie lo note.
- La definición de "terminado" del plan exige marcarla al cerrar cada fase.
- Referencia: [OWASP ASVS](https://owasp.org/www-project-application-security-verification-standard/).

## Seguridad (OWASP / ASVS)
- Cubre A01–A10.
- ASVS: objetivo L1 en lo público y L2 en admin y API.
- ⚠️ Los números de capítulo de ASVS 5.0 están por verificar en la versión oficial.

## Comandos
Ninguno.

## Archivos
| Archivo | Acción |
|---|---|
| `codigo/docs/trazabilidad.md` | Nuevo |

## Explicación por secciones
1. **Hallazgos:** C1–C2, I1–I6 y M1–M6 (auditoría del 08/12), más A1–A7 (auditoría del 05/12, los que siguen vigentes para la reconstrucción) y G1–G5 (git).
   - **G1 "HEAD desacoplado" es un falso positivo:** `.git/HEAD` apunta a `main`. Hay que corregirlo en `AUDITORIA-2026-12-08.md`.
2. **OWASP:** el control principal de cada categoría y su paso.
3. **ASVS:** los capítulos con sus pasos.
4. **STRIDE:** qué amenazas de `threat-model.md` cierra cada fase.

## Cómo verificar
- [ ] Todo hallazgo tiene fase.
- [ ] Ningún estado está en ✅ sin que lo hayas verificado tú.
- [ ] Los hallazgos de la sección "Para la reconstrucción" de la auditoría del 08/12 (C2, I1–I6, M1, M3, M4, M5) están todos.

## Ataque de prueba
Abre el `index.html` actual y busca "CONFIRMAR". Cada aparición debe estar cubierta por I1 (F1.18, F2.11 y F7.10).

## Commit sugerido
`docs(seguridad): matriz de trazabilidad de auditorías, OWASP y ASVS (F0.12)`
