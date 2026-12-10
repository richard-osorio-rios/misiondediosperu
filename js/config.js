// Configuración del sitio — único lugar donde se edita el número.
//
// WHATSAPP_NUMERO: número de WhatsApp de la ONG, SOLO dígitos y con código
// de país, sin "+", espacios ni guiones. Perú = 51 + 9 dígitos.
//   Ejemplo de formato (NO es el número real): '51987654321'
//
// Mientras esté vacío (''), el formulario y la tarjeta de contacto siguen
// mostrando el aviso de "pendiente". Al completarlo se activan solos.
// Número confirmado por el responsable del sitio (6/12/2026).
// Si cambia, actualizar también: JSON-LD en index.html, tarjeta de
// Contacto en index.html y llms.txt.
export const WHATSAPP_NUMERO = '51986242387';

// Valida el formato: 51 + 9 dígitos (Perú) o, en general, 10 a 15 dígitos.
export const whatsappConfigurado = () => /^\d{10,15}$/.test(WHATSAPP_NUMERO);

// "51987654321" -> "+51 987 654 321" (solo para mostrar).
export const whatsappLegible = () =>
  WHATSAPP_NUMERO.startsWith('51') && WHATSAPP_NUMERO.length === 11
    ? `+51 ${WHATSAPP_NUMERO.slice(2).replace(/(\d{3})(\d{3})(\d{3})/, '$1 $2 $3')}`
    : `+${WHATSAPP_NUMERO}`;

// Enlace público de WhatsApp (gratuito, sin API ni licencia).
export const whatsappUrl = (texto = '') =>
  `https://wa.me/${WHATSAPP_NUMERO}${texto ? `?text=${encodeURIComponent(texto)}` : ''}`;
