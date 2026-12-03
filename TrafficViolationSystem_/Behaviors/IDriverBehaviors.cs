namespace TrafficViolationSystem.Behaviors;

public interface IDriverBehavior
{
    string Name { get; }
    bool ShouldStopAtRedLight();
    float GetSpeedMultiplier();
}