using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/visitors")]
public sealed class VisitorsController : ControllerBase
{
    private readonly CreateVisitorService createVisitorService;

    public VisitorsController(CreateVisitorService createVisitorService)
    {
        this.createVisitorService = createVisitorService;
    }

    /// <summary>Регистрирует посетителя.</summary>
    /// <param name="body">Имя и дата рождения посетителя.</param>
    /// <response code="201">Посетитель создан.</response>
    /// <response code="400">Некорректные данные посетителя.</response>
    /// <response code="404">Связанная сущность не найдена.</response>
    /// <response code="409">Посетитель конфликтует с существующими данными.</response>
    /// <response code="422">Регистрация нарушает бизнес-правила.</response>
    /// <response code="500">Внутренняя ошибка.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CreateVisitorResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create(
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Disallow)] CreateVisitorBody body)
    {
        var request = new CreateVisitorRequest
        {
            Name = body.Name,
            BirthDate = body.BirthDate
        };

        var result = await createVisitorService.ExecuteAsync(request);

        if (result.IsSuccess)
        {
            return CreatedAtAction(
                actionName: null,
                routeValues: new { id = result.Value!.Id },
                value: result.Value);
        }

        return result.Error!.Type switch
        {
            ErrorType.NotFound => NotFound(result.Error),
            ErrorType.Conflict => Conflict(result.Error),
            ErrorType.ValidationError => BadRequest(result.Error),
            ErrorType.BusinessRuleViolation => UnprocessableEntity(result.Error),
            _ => StatusCode(500, result.Error)
        };
    }

    /// <summary>Тело запроса на регистрацию посетителя.</summary>
    public sealed record CreateVisitorBody
    {
        /// <summary>Обязательное имя посетителя.</summary>
        public required string Name { get; init; }

        /// <summary>Обязательная дата рождения.</summary>
        public required DateOnly BirthDate { get; init; }
    }
}