using TrafficViolationSystem.Models;

namespace TrafficViolationSystem.Data;

public interface IViolationRepository
{
    List<Violation> GetAll();
    void Add(Violation violation);
    void Clear();
}