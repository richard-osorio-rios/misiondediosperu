# F0.9 — Modelo de amenazas STRIDE

**Estado:** ⬜ generado (09/12/2026). Solo el desarrollador lo pasa a ✅.

## Objetivo
Tener `docs/threat-model.md` con el diagrama de flujo de datos, las fronteras de confianza y las amenazas STRIDE por componente. También los casos de abuso pedidos en el plan (spam, robo de la cuenta del administrador, archivo malicioso, ocupación de slugs y fuga de datos de patrocinadores), cada uno con su control y su fase.

## Por qué
- Si las amenazas se piensan antes de escribir el código, los controles quedan en el diseño y no se agregan al final como parches.
- OWASP Top 10:2025 **A06 Diseño inseguro** pide un modelado de amenazas explícito.
- Referencias: [OWASP Threat Modeling Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Threat_Modeling_Cheat_Sheet.html) · [Microsoft STRIDE](https://learn.microsoft.com/azure/security/develop/threat-modeling-tool-threats).

## Seguridad (OWASP / ASVS)
- **A06**, ASVS V15 (arquitectura segura) ⚠️.
- Cada amenaza T01–T28 apunta a un control de A01–A10 y a un paso del plan.

## Comandos
Ninguno. Es un documento.

## Archivos
| Archivo | Acción |
|---|---|
| `codigo/docs/threat-model.md` | Nuevo |

## Explicación por secciones
1. **Diagrama y fronteras:** cinco fronteras de confianza (FT1–FT5). Cada vez que un dato cruza una frontera, se valida o se autentica.
2. **Tabla STRIDE:** cada fila tiene componente, letra STRIDE, amenaza, control, fase y categoría OWASP. Si una amenaza no tiene control, es un hueco del diseño.
3. **Casos de abuso:** escritos desde el punto de vista del atacante. Cada uno trae una **prueba de ataque** que se ejecutará en su fase.
4. **Riesgos residuales:** lo que se acepta conscientemente, y cuándo se revisa.

## Cómo verificar
- [ ] Toda fila de la tabla tiene control **y** fase.
- [ ] Están los 5 casos de abuso del plan (CA1–CA5), más CA6 y CA7.
- [ ] Cada fase del plan aparece al menos una vez en `trazabilidad.md` §4.

## Ataque de prueba
Ejercicio en papel: elige un endpoint que todavía no exista (por ejemplo, `DELETE /admin/campaigns/{id}`) y recorre STRIDE letra por letra. Si encuentras una amenaza que no esté en la tabla, agrégala con su control y su fase.

## Commit sugerido
`docs(seguridad): modelo de amenazas STRIDE con casos de abuso (F0.9)`
