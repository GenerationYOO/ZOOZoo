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

    /// <summary>Изменяет роль сотрудника.</summary>
    /// <param name="id">Обязательный идентификатор сотрудника.</param>
    /// <param name="body">Тело запроса с новой ролью.</param>
    /// <response code="200">Роль изменена.</response>
    /// <response code="400">Некорректное значение роли.</response>
    /// <response code="404">Сотрудник не найден.</response>
    /// <response code="409">Изменение невозможно из-за конфликта состояния.</response>
    /// <response code="422">Изменение нарушает бизнес-правила.</response>
    /// <response code="500">Внутренняя ошибка.</response>
    [HttpPatch("{id:int}/role")]
    [ProducesResponseType(typeof(ChangeEmployeeRoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ChangeRole([FromRoute] int id, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Disallow)] ChangeRoleBody body)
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

    /// <summary>Тело запроса на изменение роли сотрудника.</summary>
    public sealed record ChangeRoleBody
    {
        /// <summary>Обязательная новая роль сотрудника.</summary>
        public required ZOOZoo.Domain.Enums.EmployeeRole NewRole { get; init; }
    }
}