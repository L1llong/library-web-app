using backend.Data;
using backend.Dtos;
using backend.Exceptions;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class RequestService : IRequestService
{
    private readonly AppDbContext _db;

    public RequestService(AppDbContext db)
    {
        _db = db;
    }

    private static readonly string[] AllowedStatuses = { "New", "InProgress", "Closed", "Cancelled" };

    public List<RequestResponse> GetAll()
    {
        return _db.Requests.Include(r => r.Status).ToList().Select(Map).ToList();
    }

    public RequestResponse GetById(int id)
    {
        var item = _db.Requests
            .Include(r => r.Status)
            .FirstOrDefault(r => r.Id == id);
        if (item == null)
        {
            throw new NotFoundException($"Заявка с id={id} не найдена");
        }
        return Map(item);
    }

    public RequestResponse Create(CreateRequestRequest dto, int currentUserId)
    {
        var newStatus = _db.Statuses.FirstOrDefault(s => s.Code == "New");
        if (newStatus == null)
        {
            throw new InvalidOperationException("Статус New не найден в справочнике");
        }

        var now = DateTime.UtcNow;
        var request = new Request
        {
            Number = "TEMP",
            Title = dto.Title.Trim(),
            BookId = dto.BookId,
            Description = dto.Description.Trim(),
            StatusId = newStatus.Id,
            Status = newStatus,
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
        var request = _db.Requests
            .Include(r => r.Status)
            .FirstOrDefault(r => r.Id == id);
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
        var request = _db.Requests
            .Include(r => r.Status)
            .FirstOrDefault(r => r.Id == id);
        if (request == null)
        {
            throw new NotFoundException();
        }

        if (!AllowedStatuses.Contains(dto.Status))
        {
            throw new BadRequestException($"Недопустимый статус: {dto.Status}");
        }

        if (dto.Status == "InProgress" && request.AssigneeUserId == null)
        {
            throw new ConflictException("Нельзя перевести заявку в работу без назначенного исполнителя");
        }

        var status = _db.Statuses.FirstOrDefault(s => s.Code == dto.Status);
        if (status == null)
        {
            throw new BadRequestException($"Недопустимый статус: {dto.Status}");
        }

        request.StatusId = status.Id;
        request.Status = status;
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
        Status = r.Status?.Code ?? string.Empty,
        AssigneeUserId = r.AssigneeUserId
    };
}
