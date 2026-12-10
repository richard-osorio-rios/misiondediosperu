# Auditoría — Sitio web Misión de Dios Perú (2.ª revisión)

**Fecha:** 8 de diciembre de 2026
**Alcance:** `index.html`, `css/`, `js/`, `robots.txt`, `sitemap.xml`, `llms.txt`, `assets/`, repositorio git
**Método:** revisión del código fuente (sin pruebas en navegador)
**Auditoría anterior:** [`AUDITORIA.md`](AUDITORIA.md) (5 de diciembre de 2026)

---

## Resumen ejecutivo

| Área | Estado | Cambio desde el 5/12 |
|---|---|---|
| Captar patrocinadores | 🟡 El formulario funciona: abre WhatsApp | ⬆️ Antes 🔴 |
| Analítica (Google Tag Manager) | 🔴 Instalada con errores | 🆕 |
| Privacidad (Ley 29733) | 🔴 GTM sin aviso ni consentimiento | ⬇️ Empeoró |
| Accesibilidad | 🟢 Casi todo corregido | ⬆️ |
| Seguridad | 🟡 Swiper sin versión fija, sin SRI ni CSP | = |
| Contenido | 🟠 Aún se ven 6 textos "CONFIRMAR" | = |

---

## 🔴 Hallazgos críticos

### C1. Google Tag Manager está roto

**Dónde:** `index.html` líneas 38-42, 168 y 654-659.

El código que se pegó se cortó:

```js
j.src='https://googletagmanager.com;     // ← la cadena no se cierra
```

- **Es un error de sintaxis**, así que el navegador no ejecuta nada de ese `<script>` del `<head>`. Los módulos del sitio siguen funcionando porque `js/main.js` es un script aparte.
- El `<noscript>` (línea 168) apunta a la página de inicio de Google y no a `https://www.googletagmanager.com/ns.html?id=GTM-M4WXFF25`.
- Al final del `<body>` (líneas 654-659) hay un segundo cargador. Mezcla GTM con `gtag('js', …)`, que es un comando de GA4 y no de GTM. Puede que GTM cargue igual, pero sin el evento `gtm.start`. Por eso no se pueden confiar en los datos.

**Solución:**

1. Pegar de nuevo el fragmento oficial completo desde la consola de GTM: el `<script>` lo más arriba posible dentro de `<head>`, y el `<noscript>` justo después de abrir `<body>`.
2. Borrar las líneas 654-659 (el cargador duplicado y `gtag`).
3. Comprobar con el modo *Preview* de GTM (Tag Assistant) que el contenedor carga.

### C2. Hay analítica sin aviso de privacidad ni consentimiento

La auditoría anterior decía "sin analítica ni cookies". **Eso ya no es cierto.** GTM normalmente carga GA4, y GA4 pone cookies y registra la IP del visitante.

Según la Ley 29733 (Protección de Datos Personales, Perú) hace falta:

- un aviso o política de privacidad que mencione la analítica,
- un banner de consentimiento,
- en GTM, el *Consent Mode* con estado por defecto `denied` hasta que el visitante acepte.

El aviso actual del formulario (`index.html` líneas 539-545) solo cubre el envío por WhatsApp.

---

## 🟠 Hallazgos importantes

### I1. Se ven textos "CONFIRMAR" en producción
Aparecen en el correo institucional, la dirección exacta, 3 cifras de impacto y el video destacado. Un patrocinador los ve como un sitio sin terminar.
**Solución:** mientras no haya datos confirmados, ocultar esas tarjetas en vez de mostrar el texto.

### I2. El número de WhatsApp está escrito en 5 sitios
`js/config.js`, el JSON-LD de `index.html` (2 veces), la tarjeta de contacto de `index.html` y `llms.txt`. El comentario de `js/config.js:10` lo reconoce, pero es fácil que con el tiempo queden distintos.
**Solución:** una sola fuente de datos. En la versión Next.js, un módulo de configuración que alimente la página, el JSON-LD y `llms.txt`.

### I3. El menú móvil no funciona sin JavaScript
`.nav` queda con `visibility: hidden` (`css/components.css:208`) y nadie lo puede abrir.
**Solución:** una clase `no-js` o `js` en `<html>`, o un `<noscript><style>` que muestre los enlaces cuando no hay JS.

### I4. El formulario sin JS hace POST a una página estática
`method="post" action="#patrocinar"` evita que los datos queden en la URL, pero muchos hostings estáticos responden con un error 405 a un POST, así que la persona ve un error.
**Solución:** un `<noscript>` dentro del formulario que diga "escríbenos por WhatsApp" con el enlace directo.

### I5. Al formulario le faltan consentimiento y protección contra spam
No hay una casilla de consentimiento explícito ni un campo trampa (honeypot). Hoy no hay spam posible porque todo pasa por WhatsApp, pero los dos serán obligatorios cuando el formulario guarde datos (versión con `/admin`).

### I6. Código de terceros sin verificar
- `swiper@12` (`index.html:30` y `js/modules/HeroSlider.js:4`) acepta cualquier versión 12.x.
- Ni Swiper ni Bootstrap Icons tienen atributo `integrity` (SRI).
- No hay Content Security Policy. GTM la complica porque obliga a permitir sus dominios.

**Solución:** fijar la versión exacta o servir Swiper desde el proyecto, añadir SRI y luego definir una CSP.

---

## 🟡 Hallazgos menores

| # | Hallazgo | Dónde |
|---|---|---|
| M1 | Los datos de FAQ en JSON-LD (`FAQPage`) no se ven en la página. Google pide que el contenido marcado sea visible. Además, desde 2023 Google solo muestra resultados enriquecidos de FAQ a sitios de gobierno y salud. *(Esta información puede estar desactualizada; revísala en la [documentación de Google](https://developers.google.com/search/docs/appearance/structured-data/faqpage).)* | `index.html:107-162` |
| M2 | `<meta http-equiv="X-UA-Compatible">` es obsoleto y sobra. | `index.html:5` |
| M3 | El favicon es un emoji en SVG y falta `apple-touch-icon` (PNG 180×180). | `index.html:24` |
| M4 | `sitemap.xml` no tiene `<lastmod>`. | `sitemap.xml` |
| M5 | El año del copyright está fijo en 2026. | `index.html:648` |
| M6 | El mapa muestra el distrito y no la dirección exacta. Depende de tener la dirección confirmada. | `index.html:597-603` |

---

## Repositorio git

- **El repositorio está en HEAD desacoplado.** El estado muestra `HEAD` y no `main`, así que los commits que se hagan así se pueden perder. Ejecutar `git switch main`, o crear una rama, antes de seguir.
- Hay 3 archivos modificados sin commit: `index.html`, `js/config.js` y `llms.txt` (alta del número de WhatsApp).
- Git avisa de cambios de fin de línea (LF→CRLF). Un `.gitattributes` con `* text=auto eol=lf` lo evita.
- Mensajes de commit: "tagmaneger" está mal escrito. Mejor algo descriptivo, como `feat: agrega Google Tag Manager`.

---

## ✅ Resuelto desde la auditoría del 5/12

| Hallazgo anterior | Estado actual |
|---|---|
| El formulario no enviaba nada | Abre WhatsApp con el mensaje ya escrito. El enlace se construye con DOM, sin `innerHTML`, así que no hay riesgo de XSS. |
| El formulario se enviaba por GET si fallaba el JS | Tiene `method="post"` (ver I4). |
| El carrusel no se podía pausar | Tiene botón de pausa (WCAG 2.2.2). |
| El menú móvil quedaba encerrado en el header | Usa un pseudo-elemento para el `backdrop-filter` y ocupa la pantalla completa. |
| El menú cerrado era navegable y el foco escapaba | `visibility: hidden` cuando está cerrado. Al abrirlo, mantiene el foco dentro, usa `inert` en el fondo y bloquea el scroll. |
| Un fallo en un módulo detenía los demás | Cada módulo se inicia con su propio `try/catch`. |
| La clase `hero-swiper--fallback` no tenía estilos | Ya tiene estilos. |
| El header fijo tapaba los títulos | Se añadió `scroll-padding-top`. |
| Contraste insuficiente del dorado | `--color-acento-oscuro: #94600f` (5,3:1) y `--color-verde: #1d6b40` cumplen AA. |
| Imágenes de unos 2,9 MB | Pasaron a WebP, unos 1 MB en total, y se quitó el duplicado. |
| El `<h1>` estaba oculto | El `<h1>` ya es visible. |
| Sin control de versiones | El proyecto ya usa git. |
| Contacto solo por YouTube | WhatsApp +51 986 242 387 confirmado. |

---

## Datos pendientes de la ONG

- Correo institucional
- Dirección exacta
- Cifras de impacto: jóvenes becados, campañas médicas realizadas y empresas patrocinadoras
- ID del video destacado de YouTube

---

## Acciones recomendadas, en orden

1. **Arreglar GTM** (C1), o quitarlo hasta tener consentimiento.
2. **Añadir aviso de privacidad, banner de consentimiento y Consent Mode** (C2).
3. **Salir de HEAD desacoplado** y hacer commit de los cambios pendientes.
4. **Ocultar los "CONFIRMAR"** hasta tener los datos (I1).
5. **Preparar alternativas sin JS** para el menú y el formulario (I3, I4).
6. **Fijar la versión de Swiper** o servirlo desde el proyecto, añadir SRI y luego CSP (I6).
7. Corregir los hallazgos menores (M1-M6).

### Para la reconstrucción en Next.js

Estos hallazgos se suman a la lista que la nueva versión debe resolver: **C2, I1, I2, I3, I4, I5, I6, M1, M3, M4, M5.**
