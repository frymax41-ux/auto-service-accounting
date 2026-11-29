using AutoService.Models;
using AutoService.Services;
using Microsoft.AspNetCore.Mvc;
namespace AutoService.Controllers;
[ApiController,Route("api/requests")]
public class RequestsController(IRequestService service):ControllerBase {
 [HttpGet] public async Task<IActionResult> GetAll()=>Ok(await service.GetAllAsync());
 [HttpGet("{id:guid}")] public async Task<IActionResult> GetById(Guid id){var item=await service.GetByIdAsync(id);return item is null?NotFound():Ok(item);}
 [HttpPost] public async Task<IActionResult> Create(RequestInput input){var item=await service.CreateAsync(input);return CreatedAtAction(nameof(GetById),new{id=item.Id},item);}
 [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id,RequestInput input)=>await service.UpdateAsync(id,input)?NoContent():NotFound();
 [HttpPut("{id:guid}/status")] public async Task<IActionResult> Status(Guid id,StatusInput input)=>await service.ChangeStatusAsync(id,input.Status)?NoContent():NotFound();
 [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id)=>await service.DeleteAsync(id)?NoContent():NotFound();
}
