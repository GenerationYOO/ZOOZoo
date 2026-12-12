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

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketBody body)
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

    public sealed record CreateTicketBody(
        int VisitorId,
        int TicketTypeId,
        DateTime ValidFrom,
        DateTime ValidTo);
}