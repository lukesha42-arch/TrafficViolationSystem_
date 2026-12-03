using TrafficViolationSystem.Models;
using TrafficViolationSystem.Models.Enums;

namespace TrafficViolationSystem.Simulation;

public class SimulationEngine
{
    // Подія для сповіщення UI та бази даних про нове порушення (патерн Observer)
    public event Action<Violation>? ViolationDetected;

    private readonly Dictionary<Direction, List<Car>> _lanes = new()
    {
        [Direction.NorthToSouth] = [],
        [Direction.SouthToNorth] = [],
        [Direction.WestToEast] = [],
        [Direction.EastToWest] = []
    };

    public Dictionary<Direction, TrafficLight> Lights { get; } = new()
    {
        [Direction.NorthToSouth] = new TrafficLight(Direction.NorthToSouth, startWithGreen: true),
        [Direction.SouthToNorth] = new TrafficLight(Direction.SouthToNorth, startWithGreen: true),
        [Direction.WestToEast] = new TrafficLight(Direction.WestToEast, startWithGreen: false),
        [Direction.EastToWest] = new TrafficLight(Direction.EastToWest, startWithGreen: false)
    };

    public CarFactory Factory { get; } = new();
    private readonly ViolationDetector _detector = new();
    private readonly Random _random = new();

    private float _spawnTimer;
    public float SpawnInterval { get; set; } = 1.6f; // Інтервал появи нових машин (сек)
    public bool IsRunning { get; set; } = true;

    private const float SafeGap = 22f;          // Мінімальна дистанція між бамперами (пікселі)
    private const float StopLineNear = 230f;    // Стоп-лінія для N->S та W->E
    private const float StopLineFar = 370f;     // Стоп-лінія для S->N та E->W

    public void Update(float deltaTime)
    {
        if (!IsRunning) return;

        // 1. Оновлення таймерів усіх світлофорів
        foreach (var light in Lights.Values)
            light.Update(deltaTime);

        // 2. Генерація нових автомобілів
        _spawnTimer -= deltaTime;
        if (_spawnTimer <= 0)
        {
            TrySpawnCar();
            _spawnTimer = SpawnInterval;
        }

        // 3. Рух машин по кожній смузі та перевірка камер
        foreach (var (direction, cars) in _lanes)
        {
            var light = Lights[direction];

            for (int i = 0; i < cars.Count; i++)
            {
                Car current = cars[i];
                Car? carAhead = i > 0 ? cars[i - 1] : null;

                float targetSpeed = current.BaseSpeed * current.Behavior.GetSpeedMultiplier();

                // Перевірка дистанції до автомобіля попереду в цій смузі
                if (carAhead != null && GetDistanceToCarAhead(current, carAhead) < SafeGap)
                {
                    targetSpeed = 0f;
                }

                // Перевірка світлофора перед стоп-лінією
                float distToStopLine = GetDistanceToStopLine(current);
                bool mustStopSignal = light.State is LightState.Red or LightState.Yellow;

                if (!current.HasCrossedStopLine && mustStopSignal && distToStopLine is >= 0f and <= 15f)
                {
                    if (current.Behavior.ShouldStopAtRedLight())
                    {
                        targetSpeed = 0f;
                    }
                }

                // Переміщення авто
                current.CurrentSpeed = targetSpeed;
                MoveCar(current, deltaTime);

                // Перевірка віртуальними камерами
                bool passedLine = HasPassedStopLine(current);
                var violations = _detector.CheckCar(current, light, passedLine);
                foreach (var violation in violations)
                {
                    ViolationDetected?.Invoke(violation);
                }
            }

            // Видалення машин, які повністю виїхали за межі сцени
            cars.RemoveAll(IsOutOfBounds);
        }
    }

    public List<Car> GetAllCars() => _lanes.Values.SelectMany(list => list).ToList();

    public void Reset()
    {
        foreach (var lane in _lanes.Values)
            lane.Clear();
    }

    private void TrySpawnCar()
    {
        var directions = Enum.GetValues<Direction>();
        var dir = directions[_random.Next(directions.Length)];
        var lane = _lanes[dir];

        // Якщо на старті смуги є затор, не спавнимо машину поверх іншої
        if (lane.Count > 0 && IsSpawnPointBlocked(lane[^1]))
            return;

        lane.Add(Factory.CreateCar(dir));
    }

    private static bool IsSpawnPointBlocked(Car lastCar) => lastCar.Direction switch
    {
        Direction.NorthToSouth => lastCar.Y < 20f,
        Direction.SouthToNorth => lastCar.Y > 540f,
        Direction.WestToEast => lastCar.X < 20f,
        Direction.EastToWest => lastCar.X > 540f,
        _ => false
    };

    private static float GetDistanceToCarAhead(Car current, Car ahead) => current.Direction switch
    {
        Direction.NorthToSouth => ahead.Y - (current.Y + current.Height),
        Direction.SouthToNorth => current.Y - (ahead.Y + ahead.Height),
        Direction.WestToEast => ahead.X - (current.X + current.Width),
        Direction.EastToWest => current.X - (ahead.X + ahead.Width),
        _ => float.MaxValue
    };

    private static float GetDistanceToStopLine(Car car) => car.Direction switch
    {
        Direction.NorthToSouth => StopLineNear - (car.Y + car.Height),
        Direction.SouthToNorth => car.Y - StopLineFar,
        Direction.WestToEast => StopLineNear - (car.X + car.Width),
        Direction.EastToWest => car.X - StopLineFar,
        _ => float.MaxValue
    };

    private static bool HasPassedStopLine(Car car) => car.Direction switch
    {
        Direction.NorthToSouth => (car.Y + car.Height) > StopLineNear,
        Direction.SouthToNorth => car.Y < StopLineFar,
        Direction.WestToEast => (car.X + car.Width) > StopLineNear,
        Direction.EastToWest => car.X < StopLineFar,
        _ => false
    };

    private static void MoveCar(Car car, float dt)
    {
        float step = car.CurrentSpeed * dt;
        switch (car.Direction)
        {
            case Direction.NorthToSouth: car.Y += step; break;
            case Direction.SouthToNorth: car.Y -= step; break;
            case Direction.WestToEast: car.X += step; break;
            case Direction.EastToWest: car.X -= step; break;
        }
    }

    private static bool IsOutOfBounds(Car car) => car.Direction switch
    {
        Direction.NorthToSouth => car.Y > 650f,
        Direction.SouthToNorth => car.Y + car.Height < -50f,
        Direction.WestToEast => car.X > 650f,
        Direction.EastToWest => car.X + car.Width < -50f,
        _ => true
    };
}