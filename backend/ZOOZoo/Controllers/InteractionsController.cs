using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/interactions")]
public sealed class InteractionsController : ControllerBase
{
    private readonly CheckInteractionService checkInteractionService;

    public InteractionsController(CheckInteractionService checkInteractionService)
    {
        this.checkInteractionService = checkInteractionService;
    }

    /// <summary>Проверяет, может ли посетитель взаимодействовать с животным.</summary>
    /// <param name="request">Обязательные идентификаторы посетителя, билета и животного.</param>
    /// <response code="200">Взаимодействие разрешено.</response>
    /// <response code="400">Некорректные данные запроса.</response>
    /// <response code="403">Взаимодействие запрещено.</response>
    /// <response code="500">Внутренняя ошибка.</response>
    [HttpPost("check")]
    [ProducesResponseType(typeof(CheckInteractionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(CheckInteractionResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Check([FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Disallow)] CheckInteractionRequest request)
    {
        var result = await checkInteractionService.ExecuteAsync(request);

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
