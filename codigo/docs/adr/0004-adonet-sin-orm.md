# ADR 0004 — ADO.NET + Npgsql sin ORM, SQL en clases `*Queries`

**Estado:** Aceptado · **Fecha:** 09/12/2026 · **Confirma:** F0.0 (plan 1.0) y la decisión del desarrollador del 09/12/2026

## Contexto
- El desarrollador domina SQL y ADO.NET, y quiere control total del SQL.
- El modelo de datos es pequeño (unas 8 tablas) y las consultas públicas tienen un presupuesto de p95 ≤ 50 ms.
- La plantilla de carpetas incluía `database/stored-procedures/`, así que había que decidir dónde vive el SQL.

## Decisión
1. **ADO.NET puro con Npgsql.** Prohibido usar EF Core, Dapper, cualquier ORM o micro-ORM y AutoMapper.
2. **El SQL de la aplicación vive en C#**, en clases `*Queries` de `MisionDeDiosPeru.Infrastructure`: una por funcionalidad, con el SQL en constantes y parámetros tipados (`NpgsqlDbType`). Prohibido concatenar o interpolar valores.
3. **Funciones de PostgreSQL solo en casos puntuales y con un ADR propio.** Se despliegan dentro de una migración numerada, con `SECURITY INVOKER`, `search_path` fijo y `GRANT EXECUTE` mínimo.
4. **Se elimina `database/stored-procedures/`:** un solo lugar para el SQL y un solo mecanismo de despliegue (las migraciones).
5. **`NpgsqlDataSource` singleton** y un helper mínimo sin reflexión (F1.9 y F1.10).
6. **Roles de BD separados:** `mdp_migrator` (DDL) y `mdp_app` (DML mínimo).

## Alternativas consideradas
| Alternativa | Por qué no |
|---|---|
| EF Core | Abstrae el SQL que el desarrollador quiere controlar, y agrega migraciones y comportamiento implícito (tracking, lazy loading) |
| Dapper | Micro-ORM: excluido por decisión del proyecto. El mapeo manual es poco trabajo con 8 tablas |
| Stored procedures para todo | El código queda repartido entre C# y la BD. Es más difícil probar con Testcontainers y versionar junto al código. Un `PROCEDURE` de PostgreSQL no devuelve filas de forma práctica |

## Consecuencias
- ➕ El SQL es explícito y revisable, y `EXPLAIN` se puede ejecutar sobre el mismo texto que corre en producción.
- ➕ Sin reflexión: mapeo rápido y compatible con AOT.
- ➖ El mapeo manual tiene que estar cubierto por pruebas de integración (F1.19).
- ➖ El SQL en cadenas no se valida al compilar; lo validan las pruebas de integración contra PostgreSQL real.
