using Microsoft.EntityFrameworkCore;

namespace Schnitzel.Data.Model;

[Owned]
public record Coordinates(double Latitude, double Longitude);