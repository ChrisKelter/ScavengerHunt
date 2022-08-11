using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class FileData : ITrackingEntity
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Name { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public string Extension { get; set; } = null!;
    public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
    public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now; 
}