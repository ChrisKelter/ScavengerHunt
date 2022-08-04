namespace Schnitzel.Data.Model;

public interface ITrackingEntity
{
    /// <value>Gets and Sets the time of the creation of the object</value>
    public DateTime CreateObjectDateTime { get; set; }
    /// <value>Gets and Sets the time of the last update of the object</value>
    public DateTime UpdateObjectDateTime { get; set; }
}