# P1 — DNS a Cloudflare

**Estado:** ⬜ generado (09/12/2026). Solo el desarrollador lo pasa a ✅.
**Bloqueo:** faltan dos datos: dónde está alojado hoy el sitio y qué registros MX tiene el dominio. La parte 1 de este paso los obtiene sin tocar nada.

## Objetivo
Mover la zona DNS de `misiondediosperu.com` a Cloudflare **sin cortar ni la web ni el correo**.

## Por qué
- El dominio propio de R2 (`img.`) exige que la zona esté en Cloudflare.
- Turnstile y Resend se configuran con menos fricción.
- Se puede emitir un token para el reto DNS de Caddy.
- Más adelante se puede activar el proxy (F10.5).
- Referencias:
  - [Cloudflare: configuración completa](https://developers.cloudflare.com/dns/zone-setups/full-setup/setup/)
  - [Cloudflare: cambiar los nameservers](https://developers.cloudflare.com/dns/nameservers/update-nameservers/)
  - [R2: dominios propios](https://developers.cloudflare.com/r2/buckets/public-buckets/#custom-domains)

## Seguridad (OWASP / ASVS)
| Control | Cómo |
|---|---|
| **Disponibilidad** | Inventario completo antes de cambiar nada; TTL bajo; los registros se copian **antes** de cambiar los nameservers |
| **Cuenta de Cloudflare** | 2FA obligatorio; el token de API se crea más adelante, con permiso solo de `Zone:DNS:Edit` sobre esta zona (F3.9) |
| **Correo (A02)** | Se conservan intactos SPF, DKIM, DMARC y MX. Resend agrega sus registros en P3 |
| **DNSSEC** | Se activa en Cloudflare **después** de que propague y se registra el DS en el registrador. ⚠️ Si ya existe un DS viejo, hay que quitarlo antes del cambio de nameservers, o el dominio deja de resolver |

## Comandos

### Parte 1: inventario (solo lectura). Pega el resultado
```powershell
$d = 'misiondediosperu.com'
Resolve-DnsName $d -Type NS
Resolve-DnsName $d -Type SOA
Resolve-DnsName $d -Type A
Resolve-DnsName "www.$d" -Type CNAME
Resolve-DnsName $d -Type MX
Resolve-DnsName $d -Type TXT
Resolve-DnsName "_dmarc.$d" -Type TXT
Resolve-DnsName $d -Type DS -ErrorAction SilentlyContinue
```
Con eso se sabe:
- **Quién aloja el sitio:** por la IP del registro A o el CNAME de `www`.
- **Quién maneja el correo:** por los MX.
- **Si hay DNSSEC:** por el registro DS.

### Parte 2: migración (en los paneles; tú decides el momento)
1. En el DNS actual, baja el TTL de todos los registros a 300 s y **espera el TTL anterior**, normalmente 24 h.
2. En Cloudflare:
   - *Add a site* → plan Free.
   - Revisa que el escaneo automático trajo **todos** los registros del inventario. Agrega a mano los que falten, sobre todo DKIM (`*._domainkey`).
   - Deja los registros en **DNS only** (nube gris). El proxy se activa en F10.5.
3. En el registrador: si hay un DS, quítalo. Luego reemplaza los nameservers por los dos que te dio Cloudflare.
4. Verifica (ver abajo). Recién entonces activa DNSSEC en Cloudflare y registra el DS en el registrador.

## Archivos
| Archivo | Acción |
|---|---|
| `docs/pasos/P1-dns-cloudflare/PASO.md` | Nuevo |
| `docs/pasos/P1-dns-cloudflare/inventario.md` | Nuevo (lo creo con tu resultado de la parte 1, sin datos inventados) |

## Explicación por secciones
1. **Inventario primero:** el error típico es que el escaneo de Cloudflare no encuentra los DKIM, porque son subdominios que no se pueden adivinar. El correo deja de validar días después y nadie lo relaciona con el cambio.
2. **Nube gris:** durante la migración, Cloudflare solo resuelve nombres. Así no cambia nada del tráfico: ni certificados ni caché.
3. **Orden del DS:** un DS que apunta a las claves del proveedor viejo hace que los resolvedores con validación DNSSEC rechacen la zona nueva.

## Cómo verificar
```powershell
Resolve-DnsName misiondediosperu.com -Type NS -Server 1.1.1.1    # *.ns.cloudflare.com
Resolve-DnsName misiondediosperu.com -Type MX -Server 8.8.8.8    # igual que en el inventario
curl.exe -I https://www.misiondediosperu.com                      # el sitio actual responde 200
```
- [ ] Un correo enviado desde Gmail hacia la casilla del dominio llega, si el dominio tiene correo.
- [ ] El panel de Cloudflare muestra la zona como **Active**.

## Ataque de prueba
**Subdomain takeover:** revisa en el inventario cada CNAME que apunte a un servicio externo (GitHub Pages, Netlify, etc.). Si el recurso de destino ya no existe, cualquiera podría reclamarlo y servir contenido en tu subdominio. Esos registros se eliminan, no se migran.

## Commit sugerido
`docs(infra): inventario DNS y migración a Cloudflare (P1)`
