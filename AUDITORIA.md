# Auditoría funcional — Sitio web Misión de Dios Perú

**Fecha:** 5 de diciembre de 2026
**Alcance:** `index.html`, `css/`, `js/`, `robots.txt`, `sitemap.xml`, `llms.txt`, `assets/`
**Método:** revisión del código fuente (sin pruebas en navegador)

---

## Resumen ejecutivo

El sitio es una **landing page estática de una sola página**. No tiene servidor propio, base de datos, analítica ni cookies propias. El visitante puede leer, navegar entre secciones, ver un carrusel de fotos y llenar un formulario, pero **el formulario no envía nada a la ONG**. Lo único que sale del navegador son peticiones a servicios de Google y al CDN jsDelivr.

| Área | Valoración |
|---|---|
| Presentación del contenido | 🟢 Bien |
| Navegación móvil | 🟠 Hay que probarla en un dispositivo |
| Recibir patrocinadores (el objetivo del sitio) | 🔴 No funciona: no hay forma activa de contacto salvo YouTube |
| Datos personales | 🟡 Sin riesgo hoy, con el riesgo del envío por GET si falla el JS; antes de conectar el formulario hacen falta aviso de privacidad y consentimiento |
| Seguridad | 🟢 Superficie mínima; falta fijar o servir Swiper localmente y añadir CSP |

---

## 1. Qué funciones tiene

| Función | Qué hace | Estado |
|---|---|---|
| **Menú móvil** (`js/modules/Nav.js`) | Abre y cierra el menú a pantalla completa con ☰ / ✕. Se cierra al elegir un enlace o con Escape, y actualiza `aria-expanded`. | ⚠️ Probablemente se ve mal: `backdrop-filter` en el header encierra el menú dentro del header. |
| **Carrusel del inicio** (`js/modules/HeroSlider.js`) | Carga Swiper 12 desde jsDelivr. Muestra 5 fotos con transición de fundido, avanza solo cada 6 s y vuelve al inicio al terminar. Tiene flechas, puntos y control por teclado. | ✅ Funciona. Con "reducir movimiento" activado no avanza solo. |
| **Contador de años** (`js/main.js`) | Calcula año actual − 2011 con el reloj del visitante. En 2026 muestra 15. | ✅ Funciona |
| **Formulario de patrocinio** (`js/modules/PatrocinarForm.js`) | Comprueba que los 4 campos estén llenos y que el correo sea válido. Luego **solo escribe los datos en la consola del navegador del propio visitante**, muestra un aviso y desactiva el botón 0,8 s. | ❌ No envía nada a la ONG |
| **Mapa** | Mapa de Google del distrito de Independencia, cargado solo al acercarse a esa parte de la página. | ✅ Funciona, pero muestra el distrito y no la dirección exacta. |
| **Video** | Recuadro con "CONFIRMAR". | ❌ Sin video |
| **Contacto** | Solo funciona el enlace a YouTube. WhatsApp, correo y dirección dicen "CONFIRMAR". | ❌ Incompleto |
| **Cifras de impacto** | 1 de 4 es real (los años). Las otras 3 dicen "CONFIRMAR". | ❌ Incompleto |
| **SEO y visibilidad en IA** | Metaetiquetas, JSON-LD (`NGO`, `WebSite`, `FAQPage`), `robots.txt` que permite todos los bots, `sitemap.xml` y `llms.txt`. | ✅ Funciona, pero el FAQ promete que el formulario sirve para contactar. |

---

## 2. Datos personales

- **Qué se recoge:** nombre, empresa, correo y mensaje.
- **Dónde terminan hoy:** en ningún lado. No se guardan ni se envían; solo aparecen en la consola del navegador de quien llena el formulario.
- **Ley 29733 (Perú):** la ley de protección de datos personales pide informar para qué se usan los datos y obtener consentimiento. Hoy no se transmite nada, pero cuando se conecte el formulario harán falta un aviso de privacidad y una casilla de consentimiento.
- **Riesgo escondido:** el formulario no tiene `action` ni `method`. Si el JavaScript no carga (CDN bloqueado, error o JS desactivado), el navegador lo envía por GET. Los datos quedarían en la URL: `index.html?nombre=…&correo=…&mensaje=…`. Así terminan en el historial del navegador y en los registros del hosting. Conviene poner `method="post"` y un `action` real, o evitar el envío si no hay JS.

---

## 3. Conexiones a terceros en cada visita

| Servicio | Para qué | Qué recibe |
|---|---|---|
| `fonts.googleapis.com` / `fonts.gstatic.com` | Tipografía Plus Jakarta Sans | IP y navegador del visitante |
| `cdn.jsdelivr.net` (3 recursos) | Bootstrap Icons y el CSS y JS de Swiper | IP del visitante |
| `google.com/maps` (al llegar al mapa) | Mapa | IP y la URL de la página; Google puede poner cookies propias |
| YouTube y SENATI | Solo enlaces; no cargan nada hasta que se hace clic | Nada |

El sitio no tiene cookies propias ni usa `localStorage` o analítica. Aun así, Google Maps y Google Fonts pueden contar como cookies o seguimiento de terceros según la normativa que se aplique.

---

## 4. Seguridad

- ✅ **No hay superficie de XSS:** nada de lo que escribe el usuario se muestra en la página. El aviso del formulario usa `textContent` con un texto fijo.
- ✅ Los enlaces externos usan `rel="noopener noreferrer"`.
- ⚠️ **Se ejecuta código de terceros sin verificación.** `swiper@12` acepta cualquier versión 12.x y no tiene SRI (`integrity`). Si jsDelivr o el paquete se comprometieran, ese código correría en el sitio. Recomiendo descargar Swiper al proyecto y servirlo desde aquí.
- ⚠️ **No hay CSP (Content Security Policy).** Se puede añadir con un `<meta>` o con cabeceras del hosting.
- ⚠️ **Cuando se conecte el formulario,** habrá que añadir protección contra spam: un campo trampa (honeypot) o reCAPTCHA/Turnstile.

---

## 5. Comportamiento ante fallos

- **Los módulos se ejecutan en cadena** (`js/main.js`, líneas 15-18). `Nav.js` no comprueba si existen los elementos; si falla, ya no se activan el carrusel ni el formulario. En ese caso el formulario cae en el envío por GET de la sección 2.
- **Sin JavaScript:**
  - El menú móvil queda inaccesible, porque está fuera de la pantalla y nadie lo abre. En móvil no se podría navegar por el menú.
  - El carrusel queda fijo en la primera foto.
  - El contador muestra "15", que está escrito en el HTML.
- **Si el CDN de Swiper falla,** el error se registra en consola y se añade la clase `hero-swiper--fallback`. Esa clase no tiene estilos, así que no hace nada.

---

## 6. Accesibilidad del comportamiento

- ❌ **El carrusel no se puede pausar.** Avanza solo cada 6 s y `disableOnInteraction: false` hace que siga aunque el usuario lo toque. Las pautas WCAG (criterio 2.2.2) piden un botón de pausa para contenido que se mueve solo más de 5 s.
- ⚠️ **El menú móvil cerrado sigue siendo navegable.** El teclado y los lectores de pantalla pasan por sus enlaces aunque no se vean. Además, con el menú abierto el foco puede salir de él y el fondo sigue haciendo scroll.
- ⚠️ **Algunos colores no tienen suficiente contraste.** El dorado oscuro `#c6822a` sobre blanco da 3,9:1 y el mínimo AA para texto pequeño es 4,5:1. Afecta a los títulos pequeños de sección y al botón principal al pasar el ratón.
- ✅ Hay enlace "Saltar al contenido", foco visible, etiquetas en todos los campos y respeto a "reducir movimiento".

---

## 7. Otros hallazgos técnicos

- **Los enlaces del menú quedan tapados por el header fijo.** Falta `scroll-padding-top` en `html`, así que el título de cada sección queda escondido debajo del header.
- **Las imágenes pesan unos 2,9 MB.** `hero-03.jpg` pesa 852 KB y es vertical (1920×2880), aunque se usa en un carrusel horizontal. No hay WebP/AVIF ni `srcset`.
- **Hay una imagen duplicada:** `hero/hero-04.jpg` y `talleres/becas-senati.jpg` son el mismo archivo.
- **El título principal está oculto.** El `<h1>` es invisible y el título que se ve es un `<h2>`.
- **El proyecto no tiene control de versiones:** la carpeta no es un repositorio git.

---

## Acciones recomendadas, en orden

1. **Conectar el formulario y poner los contactos reales** (WhatsApp, correo, dirección), junto con el aviso de privacidad y la casilla de consentimiento.
2. **Poner `method="post"` al formulario** y protegerlo para cuando falle el JS.
3. **Añadir un botón de pausa al carrusel.**
4. **Corregir el menú móvil:** que se vea a pantalla completa, bloquear el fondo, mantener el foco dentro y que no sea navegable cuando está cerrado.
5. **Servir Swiper desde el proyecto** con versión exacta, y añadir CSP.
6. **Completar los datos pendientes:** cifras de impacto y video destacado.
7. **Optimizar las imágenes** y eliminar el duplicado.
8. **Iniciar un repositorio git.**
