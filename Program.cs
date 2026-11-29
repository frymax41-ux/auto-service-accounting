using AutoService.Models;
using AutoService.Repositories;
using AutoService.Services;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
Console.OutputEncoding=Encoding.UTF8;
if(args.Contains("--demo")) {
 foreach(var title in new[]{"Замена масла","Диагностика тормозов","Ремонт подвески"}) {var r=new ServiceRequest{Title=title,AuthorName="Тестовый клиент",Car="Lada Vesta",Plate="А123АА"};r.ChangeStatus(RequestStatus.InProgress);Console.WriteLine($"{r.Id} | {r.Title} | {r.Status}");} return;
}
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(o=>o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(null,false)));
builder.Services.AddEndpointsApiExplorer();builder.Services.AddSwaggerGen();
var path=builder.Configuration["DataPath"]??Path.Combine(builder.Environment.ContentRootPath,"Data","requests.json");
builder.Services.AddSingleton<IRequestRepository>(new JsonRequestRepository(path));builder.Services.AddScoped<IRequestService,RequestService>();
var app=builder.Build();
app.Use(async(context,next)=>{try{await next();}catch(Exception ex) when(ex is ArgumentException or ValidationException){context.Response.StatusCode=400;await context.Response.WriteAsJsonAsync(new{message=ex.Message});}catch(Exception ex){app.Logger.LogError(ex,"Ошибка обработки запроса");if(!context.Response.HasStarted){context.Response.StatusCode=500;await context.Response.WriteAsJsonAsync(new{message="Ошибка сервера. Проверьте журнал приложения."});}else throw;}});
app.UseSwagger();app.UseSwaggerUI();app.UseDefaultFiles();app.UseStaticFiles();app.MapControllers();app.Run();
