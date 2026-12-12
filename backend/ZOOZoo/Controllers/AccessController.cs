using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccessController : ControllerBase
    {
        private readonly CheckAccessService checkAccessService;
        public AccessController(CheckAccessService checkAccessService)
        {
            this.checkAccessService = checkAccessService;
        }

        [HttpPost("check")]
        public async Task<IActionResult> Check([FromBody] CheckAccessRequest request)
        {
            var result = await checkAccessService.ExecuteAsync(request);

            if (result.IsFailure)
            {
                return result.Error!.Type switch
                {
                    ErrorType.ValidationError => BadRequest(result.Error),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result.Error)
                };
            }

            return result.Value.IsAllowed
                ? Ok(result.Value)
                : StatusCode(StatusCodes.Status403Forbidden, result.Value);
        }
    }
}
