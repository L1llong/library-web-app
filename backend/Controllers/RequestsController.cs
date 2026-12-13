using backend.Dtos;
using backend.Exceptions;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _requestService;
    private readonly ILogger<RequestsController> _logger;

    public RequestsController(IRequestService requestService, ILogger<RequestsController> logger)
    {
        _requestService = requestService;
        _logger = logger;
    }

    // GET /api/requests - список. Пустой = 200 и [], не 404
    [HttpGet]
    public IActionResult Get()
    {
        try
        {
            return Ok(_requestService.GetAll());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetAll failed; error={ErrorType}", ex.GetType().Name);
            return Problem(statusCode: 500, title: "Не удалось получить список заявок");
        }
    }

    // GET /api/requests/{id} - одна запись. Нет id = 404
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        try
        {
            var result = _requestService.GetById(id);
            if (result == null)
            {
                return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");
            }
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetById failed; id={Id}; error={ErrorType}", id, ex.GetType().Name);
            return Problem(statusCode: 500, title: "Не удалось получить заявку");
        }
    }

    // POST /api/requests - создать. 201 + id, number, status: New
    [HttpPost]
    public IActionResult Create([FromBody] CreateRequestRequest dto)
    {
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        if (userRole != "Librarian")
        {
            return Forbid();
        }

        // Получаем ID текущего пользователя из токена
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Problem(statusCode: 401, title: "Не удалось определить пользователя");
        }

        try
        {
            var result = _requestService.Create(dto, userId);  // <--- ПЕРЕДАЕМ userId
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (BadRequestException ex)
        {
            _logger.LogWarning("Create rejected; title={Title}; reason={Reason}", dto.Title, ex.Message);
            return Problem(statusCode: 400, title: "Проверьте поля формы", detail: ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateRequest failed; title={Title}; error={ErrorType}", dto.Title, ex.GetType().Name);
            return Problem(statusCode: 500, title: "Не удалось создать заявку");
        }
    }

    // PATCH /api/requests/{id}/assignee - назначить исполнителя
    [HttpPatch("{id:int}/assignee")]
    public IActionResult Assign(int id, [FromBody] AssigneeRequest dto)
    {
        try
        {
            var result = _requestService.Assign(id, dto);
            return Ok(result);
        }
        catch (NotFoundException)
        {
            return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Assign failed; id={Id}; error={ErrorType}", id, ex.GetType().Name);
            return Problem(statusCode: 500, title: "Не удалось назначить исполнителя");
        }
    }

    // PATCH /api/requests/{id}/status - сменить статус. 409 если нет исполнителя
    [HttpPatch("{id:int}/status")]
    // PATCH /api/requests/{id}/status - сменить статус. 409 если нет исполнителя
    public IActionResult ChangeStatus(int id, [FromBody] StatusRequest dto)
    {
        // Проверка владельца: Reader (engineer) может менять статус только своих заявок
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value!);

        if (userRole == "Reader")
        {
            var request = _requestService.GetById(id);
            if (request == null)
            {
                return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");
            }
            if (request.AssigneeUserId != userId)
            {
                return Forbid(); // 403 Forbidden
            }
        }

        try
        {
            var result = _requestService.ChangeStatus(id, dto);
            return Ok(result);
        }
        catch (NotFoundException)
        {
            return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");
        }
        catch (BadRequestException ex)
        {
            return Problem(statusCode: 400, title: "Недопустимый статус", detail: ex.Message);
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Status change conflict; id={Id}; reason={Reason}", id, ex.Message);
            return Problem(statusCode: 409, title: "Нарушение правила процесса", detail: ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ChangeStatus failed; id={Id}; error={ErrorType}", id, ex.GetType().Name);
            return Problem(statusCode: 500, title: "Не удалось изменить статус");
        }
    }
}