using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class RequestService : IRequestService
{
    // Данные в памяти. После перезапуска сервера пропадут — это ожидаемо для ЛР8.
    private readonly List<Request> _requests = new();
    private int _nextId = 1;

    // Допустимые статусы процесса (совпадают с ЛР1/ЛР2)
    private static readonly string[] AllowedStatuses = { "New", "InProgress", "Closed", "Cancelled" };

    public List<RequestResponse> GetAll()
    {
        return _requests.Select(Map).ToList();
    }

    public RequestResponse? GetById(int id)
    {
        var item = _requests.FirstOrDefault(r => r.Id == id);
        return item == null ? null : Map(item);
    }

    public RequestResponse Create(CreateRequestRequest dto)
    {
        var request = new Request
        {
            Id = _nextId,
            Number = $"REQ-2026-{_nextId:D3}",
            Title = dto.Title.Trim(),
            BookId = dto.BookId,
            Description = dto.Description.Trim(),
            Status = "New",
            AssigneeUserId = null
        };

        _requests.Add(request);
        _nextId++;

        return Map(request);
    }

    public RequestResponse Assign(int id, AssigneeRequest dto)
    {
        var request = _requests.FirstOrDefault(r => r.Id == id);
        if (request == null)
        {
            throw new NotFoundException();
        }

        request.AssigneeUserId = dto.AssigneeUserId;
        return Map(request);
    }

    public RequestResponse ChangeStatus(int id, StatusRequest dto)
    {
        var request = _requests.FirstOrDefault(r => r.Id == id);
        if (request == null)
        {
            throw new NotFoundException();
        }

        if (!AllowedStatuses.Contains(dto.Status))
        {
            throw new BadRequestException($"Недопустимый статус: {dto.Status}");
        }

        // Бизнес-правило: нельзя перевести в InProgress без исполнителя
        if (dto.Status == "InProgress" && request.AssigneeUserId == null)
        {
            throw new ConflictException("Нельзя перевести заявку в работу без назначенного исполнителя");
        }

        request.Status = dto.Status;
        return Map(request);
    }

    private static RequestResponse Map(Request r) => new()
    {
        Id = r.Id,
        Number = r.Number,
        Title = r.Title,
        BookId = r.BookId,
        Description = r.Description,
        Status = r.Status,
        AssigneeUserId = r.AssigneeUserId
    };
}

// Исключения для разных кодов ответа
public class NotFoundException : Exception { }
public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}