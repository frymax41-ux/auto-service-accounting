using AutoService.Models;
namespace AutoService.Repositories;
public interface IRequestRepository {
 Task<List<ServiceRequest>> GetAllAsync();
 Task<ServiceRequest?> GetByIdAsync(Guid id);
 Task AddAsync(ServiceRequest request);
 Task<bool> UpdateAsync(Guid id, Action<ServiceRequest> change);
 Task<bool> DeleteAsync(Guid id);
}
