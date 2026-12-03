using TrafficViolationSystem.Models;
using TrafficViolationSystem.Simulation;

namespace TrafficViolationSystem_.Presenters;

public interface IMainView
{
    SimulationEngine Engine { set; }
    string SearchPlateQuery { get; }
    string SelectedViolationFilter { get; }

    void RenderScene();
    void UpdateViolationsTable(List<Violation> violations);
    void UpdateStatistics(int totalCount, decimal totalFines);
    void ShowViolationAlert(Violation violation);
}