using TrafficViolationSystem.Behaviors;
using TrafficViolationSystem.Models;
using TrafficViolationSystem.Models.Enums;

namespace TrafficViolationSystem.Simulation;

public class CarFactory
{
    private readonly Random _random = new();
    private readonly string[] _regionCodes = ["АА", "КА", "ВС", "АЕ", "АХ", "ВН", "АІ", "ВІ"];
    private readonly char[] _plateLetters = ['А', 'В', 'Е', 'І', 'К', 'М', 'Н', 'О', 'Р', 'С', 'Т', 'Х'];
    private readonly Color[] _carColors =
    [
        Color.SteelBlue, Color.Crimson, Color.Goldenrod, Color.SeaGreen,
        Color.SlateGray, Color.DarkOrange, Color.MediumPurple, Color.Teal
    ];

    /// <summary>
    /// Ймовірність створення порушника (від 0.0 до 1.0). За замовчуванням 25%.
    /// </summary>
    public double ViolationProbability { get; set; } = 0.25;

    public Car CreateCar(Direction direction)
    {
        var car = new Car
        {
            LicensePlate = GenerateLicensePlate(),
            Direction = direction,
            Color = _carColors[_random.Next(_carColors.Length)],
            Behavior = ChooseBehavior()
        };

        // Налаштування координат старту та габаритів для правостороннього руху (поле 600x600)
        switch (direction)
        {
            case Direction.NorthToSouth: // Зверху вниз (ліва смуга вертикальної дороги)
                car.X = 257f;
                car.Y = -50f;
                car.Width = 26f;
                car.Height = 44f;
                break;

            case Direction.SouthToNorth: // Знизу вгору (права смуга вертикальної дороги)
                car.X = 317f;
                car.Y = 610f;
                car.Width = 26f;
                car.Height = 44f;
                break;

            case Direction.WestToEast:   // Зліва направо (нижня смуга горизонтальної дороги)
                car.X = -50f;
                car.Y = 317f;
                car.Width = 44f;
                car.Height = 26f;
                break;

            case Direction.EastToWest:   // Справа наліво (верхня смуга горизонтальної дороги)
                car.X = 610f;
                car.Y = 257f;
                car.Width = 44f;
                car.Height = 26f;
                break;
        }

        return car;
    }

    private IDriverBehavior ChooseBehavior()
    {
        if (_random.NextDouble() >= ViolationProbability)
            return new LawAbidingBehavior();

        // Половина порушників ігнорує світлофор, інша половина — перевищує швидкість
        return _random.Next(2) == 0
            ? new RedLightRunnerBehavior()
            : new SpeedingBehavior();
    }

    private string GenerateLicensePlate()
    {
        string region = _regionCodes[_random.Next(_regionCodes.Length)];
        int digits = _random.Next(1000, 10000);
        char l1 = _plateLetters[_random.Next(_plateLetters.Length)];
        char l2 = _plateLetters[_random.Next(_plateLetters.Length)];
        return $"{region} {digits} {l1}{l2}";
    }
}