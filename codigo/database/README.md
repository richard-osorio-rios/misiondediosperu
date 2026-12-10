# database — PostgreSQL 18

| Carpeta | Contenido | Cuándo se ejecuta |
|---|---|---|
| `scripts/` | Creación de roles (`mdp_owner`, `mdp_migrator`, `mdp_app`), esquemas y datos ficticios de desarrollo | Una sola vez por servidor, con el superusuario (F1.5) |
| `migrations/` | Cambios versionados: `0001_init.sql`, `0002_…` | En cada despliegue, en orden y una sola vez cada uno (F1.6) |

## Dónde va el SQL (ADR 0004)

- **Regla:** el SQL de la aplicación vive en C#, en clases `*Queries` de `MisionDeDiosPeru.Infrastructure`, con parámetros tipados de Npgsql.
- **Funciones de PostgreSQL:** solo en casos puntuales y con un ADR propio (por ejemplo, una operación que debe ser atómica dentro de la BD).
- **Cómo se despliegan esas funciones:** como cualquier otro objeto, dentro de una migración numerada (`CREATE OR REPLACE FUNCTION …`), con `SECURITY INVOKER`, `search_path` fijo y su `GRANT EXECUTE` mínimo a `mdp_app`.
- **Por qué no hay carpeta `stored-procedures/`:** se eliminó para que no haya dos lugares donde buscar SQL ni un segundo mecanismo de despliegue.

## Reglas de las migraciones

1. **Nombre:** `NNNN_descripcion.sql`, con 4 dígitos y en orden.
2. **Inmutables:** una vez aplicadas no se editan. Se guarda su checksum SHA-256 y el despliegue **se detiene si un script aplicado cambia**. Para corregir algo, se crea una migración nueva.
3. **Una transacción por script.** Si un script no puede ir en una transacción (por ejemplo, `CREATE INDEX CONCURRENTLY`), su primera línea es `-- mdp:no-transaction`.
4. **Permisos explícitos:** cada tabla u objeto nuevo incluye sus `GRANT` mínimos a `mdp_app` en el mismo script.
5. **Restricciones en la BD:** `NOT NULL`, `CHECK`, `UNIQUE` y claves foráneas con su índice.

## Esquemas y convenciones

| Esquema | Contenido | Acceso de `mdp_app` |
|---|---|---|
| `app` | Tablas del negocio | DML mínimo por tabla |
| `migrations` | Historial de migraciones aplicadas | Ninguno |

`snake_case` · PK `uuid DEFAULT uuidv7()` ⚠️ (PostgreSQL 18) · `timestamptz` en UTC · columna `version` para la concurrencia optimista.
