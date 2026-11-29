using AutoService.Models;
namespace AutoService.Services;
public interface IRequestService {
 Task<List<ServiceRequest>> GetAllAsync(); Task<ServiceRequest?> GetByIdAsync(Guid id);
 Task<ServiceRequest> CreateAsync(RequestInput input); Task<bool> UpdateAsync(Guid id,RequestInput input);
 Task<bool> ChangeStatusAsync(Guid id,RequestStatus status); Task<bool> DeleteAsync(Guid id);
}
