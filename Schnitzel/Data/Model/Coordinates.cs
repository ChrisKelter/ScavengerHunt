using System.ComponentModel.DataAnnotations.Schema;

namespace Schnitzel.Data.Model;

[NotMapped]
public class Coordinates
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}