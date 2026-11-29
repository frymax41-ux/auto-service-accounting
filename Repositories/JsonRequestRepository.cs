using AutoService.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace AutoService.Repositories;
public class JsonRequestRepository(string path) : IRequestRepository {
 private readonly SemaphoreSlim gate=new(1,1);
 private readonly JsonSerializerOptions options=new(JsonSerializerDefaults.Web){WriteIndented=true,Converters={new JsonStringEnumConverter()}};
 private async Task<List<ServiceRequest>> ReadAsync() => File.Exists(path) ? JsonSerializer.Deserialize<List<ServiceRequest>>(await File.ReadAllTextAsync(path),options) ?? new() : new();
 private async Task SaveAsync(List<ServiceRequest> items) { Directory.CreateDirectory(Path.GetDirectoryName(path)!); await File.WriteAllTextAsync(path+".tmp",JsonSerializer.Serialize(items,options)); File.Move(path+".tmp",path,true); }
 private async Task<T> Locked<T>(Func<Task<T>> action) { await gate.WaitAsync(); try{return await action();}finally{gate.Release();} }
 public Task<List<ServiceRequest>> GetAllAsync()=>Locked(ReadAsync);
 public async Task<ServiceRequest?> GetByIdAsync(Guid id)=>(await GetAllAsync()).Find(x=>x.Id==id);
 public async Task AddAsync(ServiceRequest request)=>await Locked(async()=>{var items=await ReadAsync(); items.Add(request); await SaveAsync(items); return true;});
 public Task<bool> UpdateAsync(Guid id,Action<ServiceRequest> change)=>Locked(async()=>{var items=await ReadAsync(); var item=items.Find(x=>x.Id==id); if(item==null)return false; change(item); await SaveAsync(items); return true;});
 public Task<bool> DeleteAsync(Guid id)=>Locked(async()=>{var items=await ReadAsync(); if(items.RemoveAll(x=>x.Id==id)==0)return false; await SaveAsync(items); return true;});
}
