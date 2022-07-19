using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class FileData
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Name { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public string Extension { get; set; } = null!;
}