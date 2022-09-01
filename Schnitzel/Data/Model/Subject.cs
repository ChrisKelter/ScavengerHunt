using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Schnitzel.Data.Model;

public class Subject : ITrackingEntity
{
    [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    [JsonIgnore]
    public List<Place> Places { get; set; } = new();
    public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
    public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now; 
}