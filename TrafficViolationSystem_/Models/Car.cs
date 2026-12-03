using TrafficViolationSystem.Behaviors;
using TrafficViolationSystem.Models.Enums;

namespace TrafficViolationSystem.Models;

public class Car
{
    public string LicensePlate { get; set; } = string.Empty;
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public Direction Direction { get; set; }
    public Color Color { get; set; }
    public IDriverBehavior Behavior { get; set; } = new LawAbidingBehavior();

    // Базова швидкість: 125 пікселів/сек (умовно відповідає 50 км/год)
    public float BaseSpeed { get; set; } = 125f;
    public float CurrentSpeed { get; set; }

    // Переведення піксельної швидкості в умовні км/год для радара
    public int SpeedKmh => (int)Math.Round(CurrentSpeed * 0.4f);

    // Прапорці, щоб камера не виписала 10 штрафів за один проїзд
    public bool HasCrossedStopLine { get; set; }
    public bool RedLightViolationRecorded { get; set; }
    public bool SpeedingViolationRecorded { get; set; }
}