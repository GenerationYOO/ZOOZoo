using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/animals")]
public sealed class AnimalsController : ControllerBase
{
    private readonly MoveAnimalService moveAnimalService;

    public AnimalsController(MoveAnimalService moveAnimalService)
    {
        this.moveAnimalService = moveAnimalService;
    }

    [HttpPatch("{id:int}/zone")]
    public async Task<IActionResult> MoveAnimal(
        int id,
        [FromBody] MoveAnimalBody body,
        CancellationToken cancellationToken)
    {
        var request = new MoveAnimalRequest
        {
            AnimalId = id,
            NewZoneId = body.NewZoneId
        };

        var result = await moveAnimalService.ExecuteAsync(request, cancellationToken);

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

    public sealed record MoveAnimalBody(int NewZoneId);
}