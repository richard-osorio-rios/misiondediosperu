# Análisis del plan de reconstrucción en Next.js — Misión de Dios Perú

**Fecha:** 8 de diciembre de 2026
**Estado:** previo a la Fase 0. Faltan las decisiones de la sección 4.
**Relacionado:** [`AUDITORIA.md`](AUDITORIA.md) (5/12/2026) y [`AUDITORIA-2026-12-08.md`](AUDITORIA-2026-12-08.md)

> ⚠️ **Puede estar desactualizado.** Este análisis se basa en conocimiento disponible hasta mediados de 2026. Las versiones y APIs mencionadas (Next.js 16, Prisma 7, Better Auth, Consent Mode v2, condiciones de Vercel, reglamento de la Ley 29733) pueden haber cambiado. Antes de decidir, revisa el [blog de Next.js](https://nextjs.org/blog) y la documentación oficial de cada herramienta.

---

## 1. Datos de la ONG

| Dato | Valor | Estado |
|---|---|---|
| WhatsApp | +51 986 242 387 | ✅ Confirmado |
| YouTube | https://www.youtube.com/@MISIONDEDIOS2012 | ✅ Confirmado |
| Año de fundación | 2011 | ✅ Confirmado |
| Correo institucional | — | ⏳ Pendiente |
| Dirección exacta | — | ⏳ Pendiente |
| Jóvenes becados | — | ⏳ Pendiente |
| Campañas médicas realizadas | — | ⏳ Pendiente |
| Empresas patrocinadoras | — | ⏳ Pendiente |
| ID del video destacado | — | ⏳ Pendiente |

**Regla:** en el módulo de configuración, los datos pendientes valen `null` y sus secciones no se muestran (auditoría I1).

---

## 2. Valoración general

El plan es bueno. Las fases tienen un orden lógico, cada una está ligada a hallazgos de la auditoría y las restricciones tienen sentido: sin CMS, con mínimas dependencias y funcionando sin JavaScript. Pero hay **cuatro contradicciones internas** que conviene resolver antes de empezar, no en la Fase 7 o la 9.

---

## 3. Hallazgos del análisis

### 🔴 3.1 Contradicciones que hay que resolver

#### a) Turnstile frente a "funciona sin JavaScript" (I4 frente a I5)
Turnstile necesita JS para generar el token, así que un formulario sin JS no puede pasarlo. Opciones:

- **Recomendada:** sin JS, el servidor acepta el envío solo con honeypot y límite de envíos por IP. Con JS, se exige además Turnstile.
- **Alternativa:** sin JS, se muestra solo el enlace a WhatsApp.

#### b) CSP con nonce frente a páginas estáticas e ISR (I6 frente a "en segundos sin redeploy")
- En Next.js, una CSP con nonce obliga a **renderizar cada página en cada visita**. Se pierden las páginas estáticas, el ISR y la caché de CDN.
- Para un sitio de poco tráfico, el costo de rendimiento es aceptable. En Vercel, en cambio, se paga más cómputo.
- La alternativa es una CSP por lista de dominios, sin nonce. Es más débil frente a XSS, pero mantiene la caché.
- **Se decide junto con el hosting.**

#### c) "Nada se dispara antes del consentimiento" frente a Consent Mode v2
Consent Mode tiene dos modos:

| Modo | Comportamiento |
|---|---|
| **Básico** | GTM no carga ninguna etiqueta de Google hasta que el visitante acepta. Se pierden los datos de quien no acepta. |
| **Avanzado** | Las etiquetas cargan desde el inicio y envían pings sin cookies. Google modela los datos que faltan. |

El requisito "nada antes del consentimiento" corresponde al **modo básico**. Hay que elegirlo de forma consciente, porque cambia cómo se verifica en la Fase 8.

#### d) Usar `middleware` para proteger /admin
- En Next.js 16 el archivo `middleware.ts` pasó a llamarse **`proxy.ts`**.
- La regla de validar también dentro de cada Server Action es correcta y se mantiene. La [guía oficial de autenticación](https://nextjs.org/docs/app/guides/authentication) dice que el proxy solo sirve para comprobaciones rápidas y no debe ser la única barrera.

### 🟠 3.2 Cambios propuestos

| Tema | Propuesta |
|---|---|
| **Auth.js o Better Auth** | Aquí no hay mucho que decidir: el equipo de Auth.js se unió a Better Auth en 2025, y Auth.js ahora solo recibe parches. Better Auth ya trae correo y contraseña, sesiones y **límite de intentos**, lo que resuelve parte de la Fase 5. Se desactiva el registro y el único administrador se crea con el seed. *(Revisar su estado actual.)* |
| **Draft Mode para la vista previa** | Draft Mode está pensado para un CMS externo que necesita saltarse la caché. Como el administrador ya está autenticado, basta una ruta `/admin/campanas/[id]/vista-previa` que reutilice el mismo componente de la página pública. Tiene menos piezas móviles. Draft Mode queda como opción si se quiere aprender. |
| **Slugs anteriores** | No guardarlos como arreglo dentro de `Campaign`, sino en una tabla `CampaignSlug` con **unicidad global**. Si no, un slug nuevo puede chocar con uno antiguo que todavía redirige. |
| **Orden de fases** | El sitemap y `llms.txt` se generan desde la BD, pero la BD llega en la Fase 3. Propuesta: la Fase 2 cubre el SEO de las páginas fijas y la parte de campañas se completa en la Fase 4. |
| **Páginas** | Añadir **Preguntas frecuentes** como página visible: así el JSON-LD `FAQPage` es legítimo (M1). Separar **Becas SENATI** como página propia, porque es la búsqueda con más intención ("becas SENATI Independencia"). Talleres puede ir en "Qué hacemos". |
| **llms.txt** | Se hace porque cuesta poco. Pero no hay evidencia sólida de que los grandes motores lo usen. Lo que de verdad hace que una IA cite una página es el contenido claro y comprobable, junto con el HTML renderizado en el servidor. |
| **El carrusel en sí** | Los carruseles de portada convierten poco y la mayoría de visitantes solo ve la primera diapositiva. Para captar patrocinadores, una imagen fuerte con un llamado claro suele funcionar mejor. No es obligatorio quitarlo, pero conviene pensarlo. |

### 🟡 3.3 Lo que falta en el plan

1. **El formato del contenido de las campañas:** Markdown o editor visual. Ver la decisión E.
2. **Copias de seguridad de la BD** y limpieza de las imágenes que quedan huérfanas al borrar una campaña o una foto.
3. **Páginas `not-found` y `error` propias**, y la accesibilidad del propio panel /admin.
4. **Entornos:** cómo probar un cambio sin tocar producción (despliegues de vista previa o un staging).
5. **Pruebas mínimas:** el generador de slugs (pruebas unitarias) y el envío del formulario (una prueba de punta a punta).
6. **El dominio y su DNS:** Resend y Search Console exigen verificar el dominio. Hay que saber quién controla `misiondediosperu.com`.
7. **El destino del correo:** el correo institucional está pendiente, así que hace falta otro destinatario mientras tanto.
8. **La nueva normativa de la Ley 29733:** el nuevo reglamento (D.S. 016-2024-JUS) entró en vigor en 2025. ⚠️ Revisar la versión vigente o consultarlo con alguien de derecho antes de la Fase 7.
9. **Lighthouse ≥ 90:** en rendimiento, con GTM y GA4 cargados después de aceptar, es alcanzable pero no está garantizado. Se medirá con y sin consentimiento.
10. **El repositorio:** decidir entre el mismo repositorio en una rama nueva o uno nuevo. El repositorio actual está en HEAD desacoplado y hay que arreglarlo antes de empezar.

---

## 4. Decisiones antes de la Fase 0

### A. Hosting (decidir primero: condiciona todo lo demás)

| | **Vercel** | **VPS propio** (Docker) |
|---|---|---|
| Configuración | Ninguna: `git push` y queda desplegado | Dockerfile, `output: 'standalone'`, proxy inverso, HTTPS y actualizaciones |
| ISR y revalidación | Global y gestionada por Vercel | Caché en disco. Funciona bien con **una sola instancia** |
| `next/image` | Optimización gestionada, con cuota por plan | La hace `sharp` en el servidor, sin cuota |
| Postgres | Externo (Neon, Supabase…) | En el mismo VPS, pero los backups son tuyos |
| CSP con nonce | Más cómputo, que se cobra | Sin costo extra |
| Costo | Hobby es gratis pero **solo para uso no comercial**: revisar si una ONG que recibe patrocinios califica. Pro cuesta unos 20 USD al mes | 5 a 10 USD al mes |
| Aprendizaje | Se aprende Next.js sin ruido | Encaja con la experiencia en DevOps, pero agrega trabajo que no es Next.js |

**Recomendación:** Vercel mientras se aprende, empezando con Hobby y revisando sus condiciones. El código queda portable para pasar a un VPS después.

### B. ORM

| | **Prisma** | **Drizzle** |
|---|---|---|
| Modelo mental | Muy parecido a **EF Core**: un archivo `schema.prisma` y un cliente generado | Más cerca de **Dapper con tipos**: el esquema es TypeScript y las consultas se parecen a SQL |
| Migraciones | Muy maduras (`migrate dev` y `migrate deploy`) | `drizzle-kit`. Funciona bien, aunque es un poco menos guiado |
| Peso y dependencias | Mayor, con un paso de generación de código. La versión 7 eliminó el motor en Rust y mejoró mucho | Mínimo, sin paso de generación |
| Consultas complejas | A veces hay que bajar a `$queryRaw` | Natural para quien domina SQL |
| Better Auth | Tiene adaptador | Tiene adaptador |

**Inclinación:** Drizzle, por el perfil SQL y la regla de mínimas dependencias. Prisma es igual de válido si se prefiere la comodidad de un EF Core. **La elección es del desarrollador.**

### C. Almacenamiento de imágenes

| | **Cloudinary** | **Cloudflare R2** | **Vercel Blob** |
|---|---|---|---|
| Qué es | Almacenamiento con transformaciones de imagen | Almacenamiento compatible con S3 | Almacenamiento integrado en Vercel |
| Ventaja | Recortes, formatos y CDN incluidos | **Sin costo de salida de datos**, muy barato y sin dependencia de un proveedor | Lo más simple si se aloja en Vercel |
| Desventaja | Duplica lo que ya hace `next/image`. Sus créditos gratis se acaban rápido y ata a su API | Hay que configurar las subidas firmadas y el CORS | Cobra la salida de datos y ata a Vercel |
| Dependencias | Su SDK | El SDK de S3, o firmas con `fetch` | `@vercel/blob` |

**Recomendación:** con Vercel, Vercel Blob para empezar rápido o R2 si se quiere poder migrar después. Con un VPS, R2. Cloudinary no aporta aquí: `next/image` ya genera AVIF, WebP y los tamaños responsivos.

### D. Carrusel

| | **Swiper por npm, versión exacta** | **Carrusel propio con CSS `scroll-snap`** |
|---|---|---|
| Sin JS | Se queda en la primera foto | **Se puede deslizar sin JS**: mejora progresiva real |
| Peso | Unos 40 KB o más | Casi 0. El JS solo controla autoplay, pausa y puntos |
| Fundido | Sí | Lo natural es deslizar; el fundido requiere más JS |
| Aprendizaje | Envolver una librería del DOM en React (`useEffect`) | Client Component, refs y `prefers-reduced-motion` |

**Recomendación:** carrusel propio con `scroll-snap`. También se puede prescindir del carrusel (ver 3.2).

### E. Formato del contenido de las campañas

| | **Markdown en un `<textarea>`** | **Editor visual** (por ejemplo, Tiptap) |
|---|---|---|
| Uso | Fácil de escribir y de versionar | Más cómodo para alguien no técnico |
| Seguridad | Se renderiza en el servidor sin HTML crudo, así que no hay XSS | Hay que limpiar el HTML que se guarda |
| Dependencias | Una librería para renderizar Markdown | Una librería grande |

**Recomendación:** Markdown. **Pregunta clave:** ¿quién va a publicar campañas, solo el desarrollador o también alguien de la ONG?

### F. Decisiones rápidas

| Decisión | Recomendación |
|---|---|
| Autenticación | **Better Auth** |
| Correo | **Resend** con dominio verificado. Su capa gratis alcanza de sobra |
| Postgres | **Neon** en Vercel, o el mismo VPS si se elige VPS |
| Consent Mode | **Básico**, si se mantiene "nada antes del consentimiento" |
| Formulario sin JS | Honeypot + límite de envíos por IP, sin Turnstile |
| CSP | Según el hosting: con nonce si es VPS, por lista de dominios si es Vercel |
| Repositorio | Mismo repositorio, rama `nextjs`. El sitio estático sigue en línea en `main` hasta el cambio |

---

## 5. Decisiones pendientes de respuesta

| # | Decisión | Respuesta |
|---|---|---|
| 1 | Hosting: Vercel o VPS | ⏳ |
| 2 | ORM: Prisma o Drizzle | ⏳ |
| 3 | Almacenamiento de imágenes | ⏳ |
| 4 | Carrusel: propio, Swiper o ninguno | ⏳ |
| 5 | Formato del contenido y quién publica | ⏳ |
| 6 | Consent Mode: básico o avanzado | ⏳ |
| 7 | Formulario sin JS: qué pasa con Turnstile | ⏳ |
| 8 | Lista final de páginas | ⏳ |
| 9 | Correo provisional de destino y quién controla el DNS | ⏳ |
| 10 | Repositorio: el mismo en una rama o uno nuevo | ⏳ |

La Fase 0 empieza cuando estén respondidas y el desarrollador escriba **"siguiente"**.
