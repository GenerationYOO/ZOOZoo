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

    [HttpGet]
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
