using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Queries.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/foods")]
public sealed class FoodsController : ControllerBase
{
    private readonly GetFoodsQueryService getFoodsQueryService;

    public FoodsController(GetFoodsQueryService getFoodsQueryService)
    {
        this.getFoodsQueryService = getFoodsQueryService;
    }

    /// <summary>Возвращает список кормов с необязательными фильтрами.</summary>
    /// <param name="query">Необязательные фильтры по названию, категории и доступности.</param>
    /// <response code="200">Список кормов.</response>
    /// <response code="400">Некорректное значение фильтра.</response>
    /// <response code="500">Внутренняя ошибка.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FoodReadModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromQuery] GetFoodsQuery query)
    {
        var result = await getFoodsQueryService.ExecuteAsync(query);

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
