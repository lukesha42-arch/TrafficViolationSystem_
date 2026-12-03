namespace TrafficViolationSystem.Behaviors;

public class RedLightRunnerBehavior : IDriverBehavior
{
    public string Name => "Порушник (світлофор)";
    public bool ShouldStopAtRedLight() => false; // Ігнорує заборонний сигнал
    public float GetSpeedMultiplier() => 1.1f;
}