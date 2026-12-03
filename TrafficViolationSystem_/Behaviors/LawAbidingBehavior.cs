namespace TrafficViolationSystem.Behaviors;

public class LawAbidingBehavior : IDriverBehavior
{
    public string Name => "Звичайний водій";
    public bool ShouldStopAtRedLight() => true;
    public float GetSpeedMultiplier() => 1.0f; // 50 км/год
}