# Matriz de trazabilidad

**Versión:** 1.0 · 09/12/2026 · **Paso:** F0.12 · **Actualización:** al cerrar cada fase (definición de "terminado")

Estado: ⬜ pendiente · 🟡 en curso · ✅ resuelto y verificado por el desarrollador · ➖ no aplica

## 1. Hallazgos de las auditorías

Fuentes: [`AUDITORIA.md`](auditorias/AUDITORIA.md) (05/12/2026) y [`AUDITORIA-2026-12-08.md`](auditorias/AUDITORIA-2026-12-08.md) (08/12/2026).

| Código | Hallazgo | Fuente | Fase / paso | Estado |
|---|---|---|---|---|
| C1 | GTM roto | 08/12 | F9.3, F9.4 | ⬜ |
| C2 | Analítica sin aviso ni consentimiento | 08/12 | F8.5, F9.2, F9.3 | ⬜ |
| I1 | "CONFIRMAR" visible en producción | 08/12 | F1.18, F2.11, F7.10 | ⬜ |
| I2 | Número de WhatsApp repetido en 5 sitios | 08/12 | F1.18, F2.10 | ⬜ |
| I3 | Menú sin JS | 08/12 | F2.9 | ⬜ |
| I4 | Formulario sin JS hace POST a una página estática | 08/12 | F8.4 | ⬜ |
| I5 | Sin consentimiento ni protección contra spam | 05/12 y 08/12 | F8.2, F8.4 | ⬜ |
| I6 | Código de terceros sin verificar (Swiper sin versión fija, sin SRI ni CSP) | 05/12 y 08/12 | F2 (sin CDN), F2.13, F10.3 | ⬜ |
| M1 | FAQPage en JSON-LD no visible | 08/12 | F3.6 | ⬜ |
| M2 | `X-UA-Compatible` obsoleto | 08/12 | F2.8 (desaparece) | ⬜ |
| M3 | Favicon emoji, sin `apple-touch-icon` | 08/12 | F2.15 (`icon.svg` ya creado en F2.1) | 🟡 |
| M4 | `sitemap.xml` sin `lastmod` | 08/12 | F3.4 | ⬜ |
| M5 | Año del copyright fijo | 08/12 | F2.10 | ⬜ |
| M6 | Mapa sin dirección exacta | 08/12 | F7.10 (cuando llegue la dirección) | ⬜ |
| A1 | Datos personales por GET si falla el JS | 05/12 | Resuelto en el sitio actual (`method="post"`); en Next.js, F8.4 | ⬜ |
| A2 | Sin conexión directa con la ONG (formulario) | 05/12 | F8 | ⬜ |
| A3 | Google Fonts carga desde Google (IP del visitante) | 05/12 | F2.7 (`next/font`, alojada en el sitio) | 🟡 |
| A4 | Google Maps sin consentimiento | 05/12 | F9.2 (cargar con consentimiento o enlace) ⚠️ falta decidir | ⬜ |
| A5 | Imágenes pesadas, sin `srcset` | 05/12 | F2.14 (`next/image`) | ⬜ |
| A6 | Contraste del dorado | 05/12 | F2.6 (tokens AA ya portados) | 🟡 |
| A7 | Carrusel sin pausa (WCAG 2.2.2) | 05/12 | F2.13 | ⬜ |
| G1 | "HEAD desacoplado" | 08/12 | F0.1: **falso positivo**. `.git/HEAD` = `ref: refs/heads/main` (verificado en F0.1) | ⬜ el desarrollador corrige la auditoría |
| G2 | 3 archivos sin commit (WhatsApp) | 08/12 | F0.2 | ⬜ |
| G3 | Fines de línea LF/CRLF | 08/12 | F0.3 (`.gitattributes`) | ⬜ |
| G4 | Mensajes de commit poco descriptivos | 08/12 | Conventional Commits desde F0.2 | ⬜ |
| G5 | Fechas de commit desordenadas (reloj del equipo) | F0.1 | Revisar la hora del sistema antes de F0.2 | ⬜ |

## 2. Controles OWASP Top 10:2025

| OWASP | Control principal | Paso | Estado |
|---|---|---|---|
| A01 Control de acceso roto | Deny-by-default en dos capas, RBAC por permisos, pruebas de arquitectura | F1.1 (decorador), F1.13, F4.9, F6.10 | 🟡 |
| A02 Mala configuración de seguridad | Sin `Server`/`X-Powered-By`, OpenAPI solo en desarrollo, red interna, CSP | F1.17, F0.8, F10.2, F10.3 | 🟡 |
| A03 Cadena de suministro | Versiones exactas, lock files, Source Mapping, Dependabot, auditoría | F0.5, F0.11, F10.7 | 🟡 |
| A04 Fallos criptográficos | Cookie cifrada, Data Protection, backups con `age`, TLS | F6.4, F6.8, F10.6 | ⬜ |
| A05 Inyección | Parámetros tipados, Markdown seguro, JSON-LD escapado | F1.10, F3.6, F5.3 | ⬜ |
| A06 Diseño inseguro | STRIDE, rate limit, restricciones en la BD | F0.9, F1.15, F4.1 | 🟡 |
| A07 Fallos de autenticación | 2FA, bloqueo, revocación por stamp | F6 | ⬜ |
| A08 Integridad de software y datos | Checksums de migraciones, validación de imágenes | F1.6, F7.6 | ⬜ |
| A09 Logging y alertas | Correlation ID, `audit_log`, sin PII, alertas | F1.12, F4.6, F6.7, F10.8 | ⬜ |
| A10 Manejo de condiciones excepcionales | ProblemDetails, `Result`/`Error`, fallo cerrado | F1.11, F1.1 | 🟡 |

## 3. Requisitos ASVS 5.0 ⚠️

Objetivo: **L1** en lo público y **L2** en admin y API (plan, F10.11). ⚠️ Los números de capítulo corresponden a ASVS 5.0 según lo que conozco; verifícalos en la [versión oficial](https://owasp.org/www-project-application-security-verification-standard/) antes de F10.11.

| Capítulo ASVS 5.0 ⚠️ | Tema | Pasos | Estado |
|---|---|---|---|
| V1 | Codificación y sanitización | F1.10, F3.6, F5.3 | ⬜ |
| V2 | Validación y lógica de negocio | F4.1, F4.7, F8.2 | ⬜ |
| V3 | Seguridad del frontend web (CSP, cookies) | F6.8, F10.3 | ⬜ |
| V4 | API y servicios web | F1.11, F1.13, F1.15 | ⬜ |
| V5 | Manejo de archivos | F7.6 | ⬜ |
| V6 | Autenticación | F6.3, F6.6, F6.7 | ⬜ |
| V7 | Gestión de sesiones | F6.3, F6.8, F6.9 | ⬜ |
| V8 | Autorización | F1.1, F1.13, F4.9, F6.10 | 🟡 |
| V11 | Criptografía | F6.4, F10.6 | ⬜ |
| V12 | Comunicación segura | F3.9, F10.2 | ⬜ |
| V13 | Configuración | F1.4, F10.4 | ⬜ |
| V14 | Protección de datos | F8.1, F8.6 | ⬜ |
| V15 | Arquitectura segura y dependencias | F0.9, F0.11 | 🟡 |
| V16 | Logging y manejo de errores | F1.11, F1.12 | ⬜ |

## 4. Amenazas del modelo STRIDE

Cada amenaza T01–T28 y cada caso de abuso CA1–CA7 de [`threat-model.md`](threat-model.md) tiene su paso asignado allí. Al cerrar cada fase se marcan aquí:

| Fase | Amenazas que cierra |
|---|---|
| F0 | T24 (parcial), T25, T26 |
| F1 | T06, T07, T09, T10, T12, T13, T14, T15, T16 |
| F4 | T08, T11, CA4, CA6 |
| F5 | T02 (parcial) |
| F6 | T01, T04, T05, T18, T19, T20, CA2 |
| F7 | T21, T22, T23, CA3 |
| F8 | T28, CA1, CA5 (parcial) |
| F9 | T27 |
| F10 | T02, T17, T24, CA5 |
