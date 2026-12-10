# deploy/secrets

Archivos de secretos para Docker Compose. **Todo lo que hay aquí, salvo este README, está en `.gitignore`.**

| Archivo | Lo usa | Cómo se genera (PowerShell) |
|---|---|---|
| `postgres_password.txt` | `postgres` (superusuario de arranque; la app nunca lo usa) | ver abajo |

```powershell
# Compatible con Windows PowerShell 5.1 (.NET Framework) y PowerShell 7
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes) | Set-Content -NoNewline -Encoding ascii deploy\secrets\postgres_password.txt
```

- Una contraseña distinta por entorno (desarrollo, staging, producción).
- En el VPS: permisos `600` y dueño root (F10.4).
- Los roles `mdp_owner` (NOLOGIN), `mdp_migrator` y `mdp_app` llegan en F1.5, con sus propios archivos aquí.
