using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/employees")]
public sealed class CreateEmployeeController : ControllerBase
{
    private readonly CreateEmployeeService service;

    public CreateEmployeeController(CreateEmployeeService service)
    {
        this.service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest request)
    {
        var result = await service.CreateEmployeeAsync(request);

        if (result.IsSuccess)
            return StatusCode(StatusCodes.Status201Created, new { id = result.Value });

        return result.Error!.Type switch
        {
            ErrorType.ValidationError => BadRequest(result.Error),
            _ => StatusCode(500, result.Error)
        };
    }
}