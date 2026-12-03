using TrafficViolationSystem.Models;
using TrafficViolationSystem.Models.Enums;

namespace TrafficViolationSystem.Simulation;

public class ViolationDetector
{
    private const int SpeedLimitWithTolerance = 70; // 50 км/год + 20 км/год допустимого перевищення

    public List<Violation> CheckCar(Car car, TrafficLight light, bool hasPassedStopLine)
    {
        var detectedViolations = new List<Violation>();

        // 1. Перевірка перетину стоп-лінії на заборонний сигнал світлофора
        if (!car.HasCrossedStopLine && hasPassedStopLine)
        {
            car.HasCrossedStopLine = true;

            if (light.State == LightState.Red && !car.RedLightViolationRecorded)
            {
                car.RedLightViolationRecorded = true;
                detectedViolations.Add(new Violation
                {
                    LicensePlate = car.LicensePlate,
                    Description = "Проїзд на заборонний сигнал світлофора (ч. 2 ст. 122 КУпАП)",
                    RecordedSpeed = car.SpeedKmh,
                    FineAmount = 510m
                });
            }
        }

        // 2. Перевірка швидкісного режиму в зоні дії радара (центр перехрестя)
        bool isInRadarZone = car.X is > 150f and < 450f && car.Y is > 150f and < 450f;
        if (isInRadarZone && car.SpeedKmh > SpeedLimitWithTolerance && !car.SpeedingViolationRecorded)
        {
            car.SpeedingViolationRecorded = true;
            detectedViolations.Add(new Violation
            {
                LicensePlate = car.LicensePlate,
                Description = "Перевищення встановлених обмежень швидкості (ч. 1 ст. 122 КУпАП)",
                RecordedSpeed = car.SpeedKmh,
                FineAmount = 340m
            });
        }

        return detectedViolations;
    }
}