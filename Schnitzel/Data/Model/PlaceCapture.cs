using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class PlaceCapture : ITrackingEntity
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public Team Team { get; set; } = null!;
    public Place Place { get; set; } = new ();
    public int Points { get; set; }
    public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
    public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now; 
}