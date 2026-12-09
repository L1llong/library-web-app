using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface IRequestService
{
    List<RequestResponse> GetAll();
    RequestResponse? GetById(int id);
    RequestResponse Create(CreateRequestRequest dto, int currentUserId);
    RequestResponse Assign(int id, AssigneeRequest dto);
    RequestResponse ChangeStatus(int id, StatusRequest dto);
}