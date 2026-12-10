using MisionDeDiosPeru.Shared.Results;

namespace MisionDeDiosPeru.Api.Common;

/// <summary>Traduce el Result de un caso de uso a una respuesta HTTP (ProblemDetails si falla).</summary>
public static class ResultHttpExtensions
{
    public static IResult ToHttpResult<TValue>(this Result<TValue> result) =>
        result.IsSuccess ? TypedResults.Ok(result.Value) : result.Error!.ToProblem();

    public static IResult ToProblem(this Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        // Solo el código y el mensaje de negocio: nunca detalles internos (OWASP A10).
        return TypedResults.Problem(statusCode: statusCode, title: error.Code, detail: error.Message);
    }
}
