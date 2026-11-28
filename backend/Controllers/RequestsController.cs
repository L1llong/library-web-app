using Microsoft.AspNetCore.Mvc;
using backend.Services;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _requestService;

    public RequestsController(IRequestService requestService)
    {
        _requestService = requestService;
    }

    // GET /api/requests - заготовка для ЛР8
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new[] { new { id = 1, title = "Заглушка для ЛР7" } });
    }
}