using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToolHub.Application.Common;

namespace ToolHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        protected IActionResult HandleResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
                return Ok(result.Value);
            return result.Errors[0].ErrorType switch
            {
                ErrorType.NotFound => NotFound(result.Errors),
                ErrorType.Validation => BadRequest(result.Errors),
                ErrorType.Conflict => Conflict(result.Errors),
                ErrorType.Unauthorized => Unauthorized(result.Errors),
                ErrorType.Forbidden => Forbid(),
                _ => BadRequest(result.Errors)
            };
        }
        protected IActionResult HandleResult(Result result)
        {
            if (result.IsSuccess)
                return Ok();
            return result.Errors[0].ErrorType switch
            {
                ErrorType.NotFound => NotFound(result.Errors),
                ErrorType.Validation => BadRequest(result.Errors),
                ErrorType.Conflict => Conflict(result.Errors),
                ErrorType.Unauthorized => Unauthorized(result.Errors),
                ErrorType.Forbidden => Forbid(),
                _ => BadRequest(result.Errors)
            };
        }
    }
}
