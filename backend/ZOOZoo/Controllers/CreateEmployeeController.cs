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

    /// <summary>Создаёт сотрудника.</summary>
    /// <param name="request">Данные нового сотрудника; все обязательные поля указаны в схеме DTO.</param>
    /// <response code="201">Сотрудник создан; возвращён его идентификатор.</response>
    /// <response code="400">Некорректные данные сотрудника.</response>
    /// <response code="500">Внутренняя ошибка.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CreateEmployeeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApplicationError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Disallow)] CreateEmployeeRequest request)
    {
        var result = await service.CreateEmployeeAsync(request);

        if (result.IsSuccess)
            return StatusCode(StatusCodes.Status201Created, new CreateEmployeeResponse(result.Value));

        return result.Error!.Type switch
        {
            ErrorType.ValidationError => BadRequest(result.Error),
            _ => StatusCode(500, result.Error)
        };
    }

    /// <summary>Ответ на создание сотрудника.</summary>
    /// <param name="Id">Идентификатор созданного сотрудника.</param>
    public sealed record CreateEmployeeResponse(int Id);
}