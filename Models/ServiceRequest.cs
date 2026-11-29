using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
namespace AutoService.Models;
public enum RequestStatus { New, InProgress, Done, Cancelled }
public class RequestInput {
 [Required, StringLength(120)] public string Title {get;set;} = "";
 [Required, StringLength(120)] public string AuthorName {get;set;} = "";
 [Required, StringLength(120)] public string Car {get;set;} = "";
 [Required, StringLength(20)] public string Plate {get;set;} = "";
 [StringLength(30)] public string Phone {get;set;} = "";
 [StringLength(1000)] public string Description {get;set;} = "";
 [StringLength(120)] public string Mechanic {get;set;} = "";
 [Range(0,100000000)] public decimal Cost {get;set;}
 public string Priority {get;set;} = "Normal";
}
public class ServiceRequest : RequestInput {
 public Guid Id {get;set;} = Guid.NewGuid();
 public DateTime CreatedAt {get;set;} = DateTime.Now;
 [JsonInclude] public RequestStatus Status {get;private set;} = RequestStatus.New;
 public void ChangeStatus(RequestStatus status) { if(!Enum.IsDefined(status)) throw new ArgumentException("Некорректный статус."); Status=status; }
 public void Apply(RequestInput x) { Title=x.Title.Trim(); AuthorName=x.AuthorName.Trim(); Car=x.Car.Trim(); Plate=x.Plate.Trim(); Phone=x.Phone; Description=x.Description; Mechanic=x.Mechanic; Cost=x.Cost; Priority=x.Priority; }
}
public record StatusInput(RequestStatus Status);
