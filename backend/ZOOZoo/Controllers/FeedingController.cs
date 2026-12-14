using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/feeding")]
public sealed class FeedingController : ControllerBase
{
    private readonly FeedAnimalService feedAnimalService;

    public FeedingController(FeedAnimalService feedAnimalService)
    {
        this.feedAnimalService = feedAnimalService;
    }

    /// <summary>Кормит животное.</summary>
    /// <param name="request">Идентификаторы животного, сотрудника и корма, а также время кормления.</param>
    /// <response code="200">Животное накормлено.</response>
    /// <response code="400">Некорректные данные запроса.</response>
    /// <response code="404">Животное, сотрудник или корм не найдены.</response>
    /// <response code="422">Кормление невозможно по бизнес-правилам.</response>
    /// <response code="500">Внутренняя ошибка.</response>
    [HttpPost]
    [ProducesResponseType(typeof(FeedAnimalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Feed([FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Disallow)] FeedAnimalRequest request)
    {
        var result = await feedAnimalService.ExecuteAsync(request);

        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => NotFound(result.Error),
            ErrorType.Conflict => Conflict(result.Error),
            ErrorType.ValidationError => BadRequest(result.Error),
            ErrorType.BusinessRuleViolation => UnprocessableEntity(result.Error),
            ErrorType.ConfigurationError => StatusCode(500, result.Error),
            _ => StatusCode(500, result.Error)
        };
    }
}
