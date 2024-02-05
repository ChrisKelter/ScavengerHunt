using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Schnitzel.Data.Model;

public class Milestone : ITrackingEntity
{
    [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
    
    public bool Active { get; set; } = false;
    public int Points { get; set; } = 0;

    public string Title { get; set; } = "";

    public string Description { get; set; } = "";
    public DateTime MilestoneStart { get; set; } = DateTime.Now;
    public DateTime MilestoneFinish { get; set; } = DateTime.Now;
    public DateTime CreateObjectDateTime { get; set; }
    public DateTime UpdateObjectDateTime { get; set; }
}