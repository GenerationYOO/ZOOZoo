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

    /// <summary>Перемещает животное в указанную зону.</summary>
    /// <param name="id">Обязательный идентификатор животного.</param>
    /// <param name="body">Тело запроса с обязательным идентификатором новой зоны.</param>
    /// <response code="200">Животное перемещено.</response>
    /// <response code="400">Некорректный идентификатор или тело запроса.</response>
    /// <response code="404">Животное или зона не найдены.</response>
    /// <response code="409">Перемещение невозможно из-за конфликта состояния.</response>
    /// <response code="422">Перемещение нарушает бизнес-правила.</response>
    /// <response code="500">Внутренняя ошибка.</response>
    [HttpPatch("{id:int}/zone")]
    [ProducesResponseType(typeof(MoveAnimalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> MoveAnimal(
        [FromRoute] int id,
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Disallow)] MoveAnimalBody body)
    {
        var request = new MoveAnimalRequest
        {
            AnimalId = id,
            NewZoneId = body.NewZoneId
        };

        var result = await moveAnimalService.ExecuteAsync(request);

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

    /// <summary>Тело запроса на перемещение животного.</summary>
    public sealed record MoveAnimalBody
    {
        /// <summary>Обязательный идентификатор зоны назначения.</summary>
        public required int NewZoneId { get; init; }
    }
}