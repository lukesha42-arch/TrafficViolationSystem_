using TrafficViolationSystem.Models.Enums;

namespace TrafficViolationSystem.Models;

public class TrafficLight
{
    public Direction Direction { get; }
    public LightState State { get; private set; }
    private float _timer;

    // Загальний цикл = 16 секунд (6 + 2 + 6.5 + 1.5)
    private const float GreenDuration = 6.0f;
    private const float YellowDuration = 2.0f;
    private const float RedDuration = 6.5f;
    private const float RedYellowDuration = 1.5f;

    public TrafficLight(Direction direction, bool startWithGreen)
    {
        Direction = direction;
        if (startWithGreen)
        {
            State = LightState.Green;
            _timer = GreenDuration;
        }
        else
        {
            State = LightState.Red;
            _timer = RedDuration;
        }
    }

    public void Update(float deltaTime)
    {
        _timer -= deltaTime;
        if (_timer > 0) return;

        switch (State)
        {
            case LightState.Green:
                State = LightState.Yellow;
                _timer = YellowDuration;
                break;
            case LightState.Yellow:
                State = LightState.Red;
                _timer = RedDuration;
                break;
            case LightState.Red:
                State = LightState.RedYellow;
                _timer = RedYellowDuration;
                break;
            case LightState.RedYellow:
                State = LightState.Green;
                _timer = GreenDuration;
                break;
        }
    }
}