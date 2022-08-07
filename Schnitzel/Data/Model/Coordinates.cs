using System.ComponentModel.DataAnnotations.Schema;

namespace Schnitzel.Data.Model;

public class Coordinates
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    
    public override bool Equals(object? obj)
    {
        // If the passed object is null
        if (obj == null)
        {
            return false;
        }
        if (!(obj is Coordinates))
        {
            return false;
        }

        var that = (Coordinates)obj;
        return Math.Abs(Longitude - that.Longitude) < 0.01 && Math.Abs(Latitude - that.Latitude) < 0.01;
    }
}