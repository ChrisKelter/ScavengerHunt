using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class Configuration : ITrackingEntity
{
    [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
    public bool Active { get; set; } = false;
    public int MinPoints { get; set; }
    public int MaxPoints { get; set; }
    public int DifferencePoints { get; set; }
    public int MaxPlayers { get; set; }
    public string InactiveChallengeText { get; set; } = "";
    public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
    public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now; 
}