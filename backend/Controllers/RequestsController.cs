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

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_requestService.GetAll());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var result = _requestService.GetById(id);
        return Ok(result);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateRequestRequest dto)
    {
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        if (userRole != "Librarian")
        {
            return Forbid();
        }

        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Problem(statusCode: 401, title: "Не удалось определить пользователя");
        }

        var result = _requestService.Create(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPatch("{id:int}/assignee")]
    public IActionResult Assign(int id, [FromBody] AssigneeRequest dto)
    {
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        if (userRole != "Librarian")
        {
            return Forbid(); // 403 Forbidden
        }

        var result = _requestService.Assign(id, dto);
        return Ok(result);
    }

    [HttpPatch("{id:int}/status")]
    public IActionResult ChangeStatus(int id, [FromBody] StatusRequest dto)
    {
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value!);

        if (userRole == "Reader")
        {
            var request = _requestService.GetById(id);
            if (request.AssigneeUserId != userId)
            {
                return Forbid();
            }
        }
        var result = _requestService.ChangeStatus(id, dto);
        return Ok(result);
    }
}