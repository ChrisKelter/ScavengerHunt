using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class PlacePoints : ITrackingEntity
{
    [Key] 
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string? PlaceId { get; set; }
    public Place Place { get; set; } = new();
    public int Points { get; set; } = new();
    public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
    public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now; 
}