using System.Text.Json;
using TrafficViolationSystem.Models;

namespace TrafficViolationSystem.Data;

public class JsonViolationRepository : IViolationRepository
{
    private readonly string _filePath;
    private readonly List<Violation> _violations;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public JsonViolationRepository(string fileName = "violations.json")
    {
        _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        _violations = LoadFromFile();
    }

    public List<Violation> GetAll() => _violations.OrderByDescending(v => v.Timestamp).ToList();

    public void Add(Violation violation)
    {
        _violations.Add(violation);
        SaveToFile();
    }

    public void Clear()
    {
        _violations.Clear();
        SaveToFile();
    }

    private List<Violation> LoadFromFile()
    {
        if (!File.Exists(_filePath))
            return [];

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Violation>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private void SaveToFile()
    {
        string json = JsonSerializer.Serialize(_violations, JsonOptions);
        File.WriteAllText(_filePath, json);
    }
}