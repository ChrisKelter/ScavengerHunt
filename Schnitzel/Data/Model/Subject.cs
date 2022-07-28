using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class Subject
{
    [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public List<Place> Places { get; set; } = new();
}