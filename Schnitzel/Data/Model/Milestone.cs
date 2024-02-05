using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class Milestone: ITrackingEntity
{
    [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
    public bool Active { get; set; } = false;
    public int Points { get; set; }
    public string Description { get; set; } = "";
    public DateTime MilestoneStart { get; set; } = DateTime.Now;
    public DateTime MilestoneFinish { get; set; } = DateTime.Now;
    public DateTime CreateObjectDateTime { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public DateTime UpdateObjectDateTime { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
}