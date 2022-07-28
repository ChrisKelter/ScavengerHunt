using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class PlacePoints
{
    [Key] 
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public Place Place { get; set; } = new();
    public int Points { get; set; } = new();
}