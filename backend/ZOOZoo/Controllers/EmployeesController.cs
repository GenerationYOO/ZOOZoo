using Microsoft.AspNetCore.Mvc;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Controllers;

[ApiController]
[Route("api/v1/employees")]
public sealed class EmployeesController : ControllerBase
{
    private readonly ChangeEmployeeRoleService changeRoleService;

    public EmployeesController(ChangeEmployeeRoleService changeRoleService)
    {
        this.changeRoleService = changeRoleService;
    }

    [HttpPatch("{id:int}/role")]
    public async Task<IActionResult> ChangeRole(int id, [FromBody] ChangeRoleBody body)
    {
        var request = new ChangeEmployeeRoleRequest
        {
            EmployeeId = id,
            NewRole = body.NewRole
        };

        var result = await changeRoleService.ExecuteAsync(request);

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

    public sealed record ChangeRoleBody(ZOOZoo.Domain.Enums.EmployeeRole NewRole);
}