using AutoService.Models;
using AutoService.Repositories;
using System.ComponentModel.DataAnnotations;
namespace AutoService.Services;
public class RequestService(IRequestRepository repository):IRequestService {
 private static void Validate(RequestInput input) { Validator.ValidateObject(input,new ValidationContext(input),true); if(string.IsNullOrWhiteSpace(input.Title)||string.IsNullOrWhiteSpace(input.AuthorName)||string.IsNullOrWhiteSpace(input.Car)||string.IsNullOrWhiteSpace(input.Plate)) throw new ArgumentException("Заполните обязательные поля."); if(input.Priority is not ("Low" or "Normal" or "High")) throw new ArgumentException("Некорректный приоритет."); }
 public Task<List<ServiceRequest>> GetAllAsync()=>repository.GetAllAsync();
 public Task<ServiceRequest?> GetByIdAsync(Guid id)=>repository.GetByIdAsync(id);
 public async Task<ServiceRequest> CreateAsync(RequestInput input){Validate(input);var item=new ServiceRequest();item.Apply(input);await repository.AddAsync(item);return item;}
 public Task<bool> UpdateAsync(Guid id,RequestInput input){Validate(input);return repository.UpdateAsync(id,x=>x.Apply(input));}
 public Task<bool> ChangeStatusAsync(Guid id,RequestStatus status)=>repository.UpdateAsync(id,x=>x.ChangeStatus(status));
 public Task<bool> DeleteAsync(Guid id)=>repository.DeleteAsync(id);
}
