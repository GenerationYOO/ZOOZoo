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

    [HttpPost]
    public async Task<IActionResult> Feed([FromBody] FeedAnimalRequest request)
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
