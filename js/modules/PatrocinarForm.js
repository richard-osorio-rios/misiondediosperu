// Formulario de patrocinio → WhatsApp (opción gratuita: enlace wa.me).
//
// Al enviar, se arma un mensaje con los datos del formulario y se abre
// WhatsApp con ese texto ya escrito en el chat de la ONG. La persona solo
// pulsa "Enviar" en WhatsApp: NO es un envío automático (eso requeriría la
// API de pago de WhatsApp Business y un servidor).
//
// Si el número aún no está configurado en js/config.js, no se simula un
// envío: se avisa con honestidad que el formulario todavía no está activo.
import { whatsappConfigurado, whatsappUrl } from '../config.js';

const armarMensaje = ({ nombre, empresa, correo, mensaje }) =>
  [
    'Hola, Misión de Dios Perú. Quiero ayudar / patrocinar a un joven.',
    '',
    `Nombre: ${nombre.trim()}`,
    `Empresa: ${empresa.trim()}`,
    `Correo: ${correo.trim()}`,
    '',
    'Mensaje:',
    mensaje.trim(),
  ].join('\n');

const patrocinarForm = () => {
  const form = document.getElementById('formPatrocinar');
  if (!form) return;

  const feedback = document.getElementById('patrocinarFeedback');
  const submitButton = form.querySelector('button[type="submit"]');
  const aviso = document.getElementById('patrocinarAvisoWhatsapp');
  const activo = whatsappConfigurado();

  if (activo) {
    // Botón y aviso de privacidad (Ley 29733): se informa que los datos
    // viajan a través de WhatsApp antes de que la persona envíe.
    submitButton.innerHTML = '<i class="bi bi-whatsapp" aria-hidden="true"></i> Enviar por WhatsApp';
    if (aviso) aviso.hidden = false;
  }

  const mostrar = (...nodos) => {
    feedback.replaceChildren(...nodos);
    feedback.classList.remove('d-none', 'form-feedback--error');
  };

  form.addEventListener('submit', (event) => {
    event.preventDefault();

    if (!form.checkValidity()) {
      form.reportValidity();
      return;
    }

    if (!activo) {
      mostrar(
        'Por ahora este formulario todavía no envía mensajes automáticamente. ' +
        'Mientras lo habilitamos, escríbenos a través de nuestro canal de ' +
        'YouTube @MISIONDEDIOS2012 — con gusto te respondemos.'
      );
      return;
    }

    const datos = Object.fromEntries(new FormData(form).entries());
    const url = whatsappUrl(armarMensaje(datos));

    // Se abre dentro del evento submit (gesto del usuario) para que el
    // navegador no lo bloquee. Si aun así lo bloquea, se navega a WhatsApp
    // en la misma pestaña.
    const ventana = window.open(url, '_blank');
    if (ventana) ventana.opener = null;
    else window.location.href = url;

    // Enlace de respaldo por si WhatsApp no se abrió (construido con DOM,
    // sin innerHTML, porque la URL contiene lo que escribió el usuario).
    const enlace = document.createElement('a');
    enlace.href = url;
    enlace.target = '_blank';
    enlace.rel = 'noopener noreferrer';
    enlace.textContent = 'ábrelo aquí';

    mostrar(
      'Se abrió WhatsApp con tu mensaje ya escrito: solo falta que pulses ' +
      '"Enviar" en el chat. Si no se abrió, ',
      enlace,
      '.'
    );
  });
};

export default patrocinarForm;
