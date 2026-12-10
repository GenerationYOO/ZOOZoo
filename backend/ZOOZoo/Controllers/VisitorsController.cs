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

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateVisitorBody body,
        CancellationToken cancellationToken)
    {
        var request = new CreateVisitorRequest
        {
            Name = body.Name,
            BirthDate = body.BirthDate
        };

        var result = await createVisitorService.ExecuteAsync(request, cancellationToken);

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

    public sealed record CreateVisitorBody(string Name, DateOnly BirthDate);
}