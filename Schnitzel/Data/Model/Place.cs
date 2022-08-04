using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class Place : ITrackingEntity
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public Coordinates Coordinates { get; set; } = new();
    public Subject? Subject { get; set; } = null;
    public int UniquePoints { get; set; } = 0;
    public PlacePoints? PlacePoints { get; set; } = null;
    public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
    public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now; 
}