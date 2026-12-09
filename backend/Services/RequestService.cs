using backend.Data;
using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class RequestService : IRequestService
{
    // Данные теперь в PostgreSQL, а не в памяти.
    private readonly AppDbContext _db;

    public RequestService(AppDbContext db)
    {
        _db = db;
    }

    // Допустимые статусы процесса (совпадают с ЛР1/ЛР2)
    private static readonly string[] AllowedStatuses = { "New", "InProgress", "Closed", "Cancelled" };

    public List<RequestResponse> GetAll()
    {
        // Сначала материализуем запрос к БД, потом маппим в DTO
        return _db.Requests.ToList().Select(Map).ToList();
    }

    public RequestResponse? GetById(int id)
    {
        // EF Core транслирует это в SELECT ... WHERE id = @p
        var item = _db.Requests.FirstOrDefault(r => r.Id == id);
        return item == null ? null : Map(item);
    }

    public RequestResponse Create(CreateRequestRequest dto, int currentUserId)
    {
        var now = DateTime.UtcNow;
        var request = new Request
        {
            Number = "TEMP",
            Title = dto.Title.Trim(),
            BookId = dto.BookId,
            Description = dto.Description.Trim(),
            Status = "New",
            CreatedByUserId = currentUserId, 
            AssigneeUserId = null,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Requests.Add(request);
        _db.SaveChanges();

        request.Number = $"REQ-2026-{request.Id:D3}";
        _db.SaveChanges();

        return Map(request);
    }

    public RequestResponse Assign(int id, AssigneeRequest dto)
    {
        var request = _db.Requests.FirstOrDefault(r => r.Id == id);
        if (request == null)
        {
            throw new NotFoundException();
        }

        request.AssigneeUserId = dto.AssigneeUserId;
        request.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();

        return Map(request);
    }

    public RequestResponse ChangeStatus(int id, StatusRequest dto)
    {
        var request = _db.Requests.FirstOrDefault(r => r.Id == id);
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
        request.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();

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