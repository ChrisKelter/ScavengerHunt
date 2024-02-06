using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Schnitzel.Data.Model;

public class Milestone : ITrackingEntity
{
    [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
    
    public ApplicationUser User { get; set; } = null!;

    public List<Milestone> FinishedMilestones { get; set; } = null!;
    public DateTime CreateObjectDateTime { get; set; }
    public DateTime UpdateObjectDateTime { get; set; }
}