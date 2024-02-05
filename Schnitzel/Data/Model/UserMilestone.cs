using System.ComponentModel.DataAnnotations;

namespace Schnitzel.Data.Model;

public class UserMilestone: ITrackingEntity
{
    [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
    public Milestone Milestone { get; set; } = new Milestone();

    public MilestoneStatus Status { get; set; } = MilestoneStatus.notStarted;

    public DateTime CreateObjectDateTime { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public DateTime UpdateObjectDateTime { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
}