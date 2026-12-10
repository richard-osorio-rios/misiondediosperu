# ADR 0001 — Clean Architecture + CQRS propio (sin MediatR)

**Estado:** Aceptado · **Fecha:** 09/12/2026

## Contexto
- La API tiene pocas funcionalidades (campañas, medios, patrocinios, configuración del sitio, autenticación y auditoría), pero maneja datos personales (Ley 29733) y un panel de administración.
- La mantiene una sola persona, así que el diseño tiene que hacer difícil equivocarse, sobre todo en la autorización (OWASP A01).
- El desarrollador pidió una estructura profesional con proyectos `MisionDeDiosPeru.{Api,Application,Domain,Infrastructure,Shared}`.

## Decisión
1. **Clean Architecture en 5 proyectos.** Las dependencias apuntan solo hacia adentro: Api → Infrastructure → Application → Domain → Shared.
2. **CQRS con contratos propios:** `ICommand<T>`, `IQuery<T>`, `ICommandHandler<,>` e `IQueryHandler<,>`. Un handler por caso de uso.
3. **Sin MediatR ni librería equivalente.** Cada handler se registra de forma explícita con `AddCommandHandler`/`AddQueryHandler`, siempre envuelto en el decorador de autorización.
4. **Errores esperados como valores:** `Result<T>`/`Error`, que se traducen a ProblemDetails en un solo lugar.
5. **Vertical slices dentro de Application:** `Features/<Funcionalidad>/<CasoDeUso>/`.
6. **Pruebas de arquitectura** (`MisionDeDiosPeru.ArchitectureTests`) que fallan si se rompe la regla de dependencia o si algún handler queda sin autorización.

## Alternativas consideradas
| Alternativa | Por qué no |
|---|---|
| Un solo proyecto con carpetas por funcionalidad (vertical slice puro) | Más simple, pero la separación de capas depende de la disciplina; no hay frontera del compilador que impida que un endpoint llame a SQL directo |
| MediatR | Desde la v13 requiere licencia comercial según el tamaño de la organización ⚠️ (verificar los términos vigentes). Usa reflexión y comportamiento implícito (pipelines) que hay que conocer |
| Wolverine u otros buses | Excesivo para el volumen del proyecto y otra dependencia que mantener |
| Excepciones para errores de negocio | El control de flujo queda oculto y es fácil filtrar detalles internos (A10) |

## Consecuencias
- ➕ La autorización no depende del endpoint: un caso de uso sin permiso declarado no se ejecuta.
- ➕ Application y Domain se prueban sin BD ni HTTP.
- ➕ No hay que pagar licencias ni depender de terceros para la mensajería.
- ➖ Hay más archivos por caso de uso (comando + handler + registro + endpoint). Se mitiga con la regla de "patrón repetido": la segunda vez solo se entregan especificación y firmas.
- ➖ Los decoradores (autorización y, más adelante, validación o logging) se escriben y mantienen a mano.
