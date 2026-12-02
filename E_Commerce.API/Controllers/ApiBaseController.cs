using E_Commerce.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ApiBaseController : ControllerBase
{
    public static ActionResult<T> ToActionResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return new OkObjectResult(result.data);
        }
        else
        {
            return ToProblem(result.Errors);
        }
    }
    protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
    {
        var FirstError = errors[0];
        var StatusCode = FirstError.ErrorType switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.UnAuthrized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };
        var Problem = new ProblemDetails
        {
            Status = StatusCode,
            Title = FirstError.Code,
            Detail = FirstError.Description,
            Extensions = { ["Errors"] = errors }
        };
        return new ObjectResult(Problem) {StatusCode = StatusCode };
    }
    protected string GetEmailFromToken()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        return email;
    }
}
