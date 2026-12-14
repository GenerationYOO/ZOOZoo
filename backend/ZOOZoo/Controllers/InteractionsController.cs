using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/interactions")]
public sealed class InteractionsController : ControllerBase
{
    private readonly CheckInteractionService checkInteractionService;

    public InteractionsController(CheckInteractionService checkInteractionService)
    {
        this.checkInteractionService = checkInteractionService;
    }

    [HttpPost("check")]
    public async Task<IActionResult> Check([FromBody] CheckInteractionRequest request)
    {
        var result = await checkInteractionService.ExecuteAsync(request);

        if (result.IsFailure)
        {
            return result.Error!.Type switch
            {
                ErrorType.ValidationError => BadRequest(result.Error),
                _ => StatusCode(StatusCodes.Status500InternalServerError, result.Error)
            };
        }

        return result.Value.IsAllowed
            ? Ok(result.Value)
            : StatusCode(StatusCodes.Status403Forbidden, result.Value);
    }
}
