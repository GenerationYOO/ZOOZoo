using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Queries.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/zones")]
public sealed class ZonesController : ControllerBase
{
    private readonly GetZonesQueryService getZonesQueryService;

    public ZonesController(GetZonesQueryService getZonesQueryService)
    {
        this.getZonesQueryService = getZonesQueryService;
    }

    /// <summary>Возвращает список зон с необязательными фильтрами.</summary>
    /// <param name="query">Необязательные фильтры по названию, доступности и политикам зоны.</param>
    /// <response code="200">Список зон.</response>
    /// <response code="400">Некорректное значение фильтра.</response>
    /// <response code="500">Внутренняя ошибка.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ZoneReadModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromQuery] GetZonesQuery query)
    {
        var result = await getZonesQueryService.ExecuteAsync(query);

        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => NotFound(result.Error),
            ErrorType.Conflict => Conflict(result.Error),
            ErrorType.ValidationError => BadRequest(result.Error),
            ErrorType.BusinessRuleViolation => UnprocessableEntity(result.Error),
            _ => StatusCode(500, result.Error)
        };
    }
}
