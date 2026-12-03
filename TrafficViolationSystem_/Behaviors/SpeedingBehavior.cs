namespace TrafficViolationSystem.Behaviors;

public class SpeedingBehavior : IDriverBehavior
{
    public string Name => "Порушник (швидкість)";
    public bool ShouldStopAtRedLight() => true;
    public float GetSpeedMultiplier() => 1.55f; // ~77 км/год при дозволених 50
}