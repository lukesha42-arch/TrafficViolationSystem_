using TrafficViolationSystem.Data;
using TrafficViolationSystem.Models;
using TrafficViolationSystem.Simulation;

namespace TrafficViolationSystem_.Presenters;

public class MainPresenter
{
    private readonly IMainView _view;
    private readonly SimulationEngine _engine;
    private readonly IViolationRepository _repository;

    public MainPresenter(IMainView view, SimulationEngine engine, IViolationRepository repository)
    {
        _view = view;
        _engine = engine;
        _repository = repository;

        _view.Engine = _engine;

        // Підписка на подію фіксації порушення (патерн Observer)
        _engine.ViolationDetected += OnViolationDetected;

        RefreshViolationsView();
    }

    public void OnSimulationTick(float deltaTime)
    {
        _engine.Update(deltaTime);
        _view.RenderScene();
    }

    public bool ToggleSimulation()
    {
        _engine.IsRunning = !_engine.IsRunning;
        return _engine.IsRunning;
    }

    public void ResetRoad()
    {
        _engine.Reset();
        _view.RenderScene();
    }

    public void SetViolationProbability(int percentage)
    {
        _engine.Factory.ViolationProbability = Math.Clamp(percentage / 100.0, 0.0, 1.0);
    }

    public void SetSpawnInterval(float seconds)
    {
        _engine.SpawnInterval = Math.Clamp(seconds, 0.5f, 4.0f);
    }

    public void RefreshViolationsView()
    {
        var allViolations = _repository.GetAll();

        // Розрахунок загальної статистики по всій базі
        int totalCount = allViolations.Count;
        decimal totalFines = allViolations.Sum(v => v.FineAmount);
        _view.UpdateStatistics(totalCount, totalFines);

        // Фільтрація для відображення в таблиці
        IEnumerable<Violation> filtered = allViolations;

        string query = _view.SearchPlateQuery.Trim();
        if (!string.IsNullOrEmpty(query))
        {
            filtered = filtered.Where(v =>
                v.LicensePlate.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        string filter = _view.SelectedViolationFilter;
        if (filter == "Проїзд на червоний")
        {
            filtered = filtered.Where(v => v.Description.Contains("світлофора"));
        }
        else if (filter == "Перевищення швидкості")
        {
            filtered = filtered.Where(v => v.Description.Contains("швидкості"));
        }

        _view.UpdateViolationsTable(filtered.ToList());
    }

    public void ClearHistory()
    {
        _repository.Clear();
        RefreshViolationsView();
    }

    private void OnViolationDetected(Violation violation)
    {
        _repository.Add(violation);
        _view.ShowViolationAlert(violation);
        RefreshViolationsView();
    }
}