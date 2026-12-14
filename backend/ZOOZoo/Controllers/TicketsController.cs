using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/tickets")]
public sealed class TicketsController : ControllerBase
{
    private readonly CreateTicketService createTicketService;

    public TicketsController(CreateTicketService createTicketService)
    {
        this.createTicketService = createTicketService;
    }

    /// <summary>Создаёт билет для посетителя.</summary>
    /// <param name="body">Идентификаторы посетителя и типа билета, даты начала и окончания действия.</param>
    /// <response code="201">Билет создан.</response>
    /// <response code="400">Некорректные данные запроса.</response>
    /// <response code="404">Посетитель или тип билета не найден.</response>
    /// <response code="409">Билет конфликтует с существующими данными.</response>
    /// <response code="422">Создание билета нарушает бизнес-правила.</response>
    /// <response code="500">Внутренняя ошибка.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CreateTicketResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Disallow)] CreateTicketBody body)
    {
        var request = new CreateTicketRequest
        {
            VisitorId = body.VisitorId,
            TicketTypeId = body.TicketTypeId,
            ValidFrom = body.ValidFrom,
            ValidTo = body.ValidTo
        };

        var result = await createTicketService.ExecuteAsync(request);

        if (result.IsSuccess)
            return StatusCode(StatusCodes.Status201Created, result.Value);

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

    /// <summary>Тело запроса на создание билета.</summary>
    public sealed record CreateTicketBody
    {
        /// <summary>Обязательный идентификатор посетителя.</summary>
        public required int VisitorId { get; init; }

        /// <summary>Обязательный идентификатор типа билета.</summary>
        public required int TicketTypeId { get; init; }

        /// <summary>Обязательные дата и время начала действия.</summary>
        public required DateTime ValidFrom { get; init; }

        /// <summary>Обязательные дата и время окончания действия.</summary>
        public required DateTime ValidTo { get; init; }
    }
}