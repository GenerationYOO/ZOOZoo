using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers
{
    [ApiController]
    [Route("api/v1/access")]
    public class AccessController : ControllerBase
    {
        private readonly CheckAccessService checkAccessService;
        public AccessController(CheckAccessService checkAccessService)
        {
            this.checkAccessService = checkAccessService;
        }

        /// <summary>Проверяет, разрешён ли посетителю вход в зону по билету.</summary>
        /// <response code="200">Вход разрешён.</response>
        /// <response code="400">Некорректные данные запроса.</response>
        /// <response code="403">Вход запрещён.</response>
        /// <response code="500">Внутренняя ошибка.</response>
        [HttpPost("check")]
        [ProducesResponseType(typeof(CheckAccessResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CheckAccessResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Check([FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Disallow)] CheckAccessRequest request)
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
