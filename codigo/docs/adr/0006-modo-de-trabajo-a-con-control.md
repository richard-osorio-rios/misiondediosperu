# ADR 0006 — Modo de trabajo "A con control"

**Estado:** Aceptado · **Fecha:** 09/12/2026 · **Reemplaza:** la regla 1 del plan 1.0 ("Claude no crea, modifica ni borra archivos… no ejecuta comandos")

## Contexto
- El plan 1.0 pedía que Claude entregara todo en el chat y que el desarrollador creara los archivos.
- En la práctica, el código de referencia terminó dentro de `codigo/` y Claude ejecutó comandos (build, pruebas, npm, limpieza) e incluso actualizó npm de forma global, lo que afectó a otros proyectos del equipo.
- Hacía falta una regla explícita que equilibrara la velocidad, el control y el aprendizaje del desarrollador.

## Decisión
Reglas vigentes. Texto completo en [`docs/pasos/README.md`](../pasos/README.md#reglas).
1. Claude escribe archivos **solo** dentro de `codigo/`.
2. **Ningún comando ni instalación** sin permiso explícito en ese mismo mensaje. **Nunca instalaciones globales.** El desarrollador ejecuta los comandos.
3. Cada paso deja `codigo/docs/pasos/F_._-nombre/PASO.md` con: objetivo, por qué (con enlace oficial), seguridad OWASP/ASVS, comandos, tabla de archivos, explicación por secciones, cómo verificar, ataque de prueba y commit sugerido.
4. La segunda vez que aparece un patrón, Claude entrega solo especificación y firmas: lo implementa el desarrollador y Claude lo revisa.
5. Claude marca los pasos en ⬜; **solo el desarrollador** los pasa a ✅.
6. Versiones según el ADR 0005. Lo que no esté verificado en la documentación oficial se marca con ⚠️.

## Alternativas consideradas
| Alternativa | Por qué no |
|---|---|
| B: todo en el chat (plan 1.0) | Lento, propenso a errores al copiar y pegar, y se pierde al hacer `/clear` |
| Claude con libertad total (ejecutar e instalar) | Ya causó un efecto no deseado (npm global) y el desarrollador pierde el control y el aprendizaje |

## Consecuencias
- ➕ Cada paso queda documentado en el repositorio y sobrevive a un `/clear`.
- ➕ El desarrollador valida cada resultado ejecutándolo él mismo.
- ➖ Cada verificación requiere una ida y vuelta: Claude da los comandos y el desarrollador pega el resultado.
- ➖ Mientras el código siga en `codigo/` (ver la decisión de repositorio en el plan 1.1), la regla "solo dentro de `codigo/`" incluye `.github/`, que se moverá a la raíz del repositorio.
