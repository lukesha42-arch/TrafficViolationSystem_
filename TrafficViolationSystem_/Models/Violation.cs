using System.ComponentModel;

namespace TrafficViolationSystem.Models;

public class Violation
{
    [DisplayName("ID постанови")]
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();

    [DisplayName("Час фіксації")]
    public DateTime Timestamp { get; set; } = DateTime.Now;

    [DisplayName("Держномер")]
    public string LicensePlate { get; set; } = string.Empty;

    [DisplayName("Вид правопорушення")]
    public string Description { get; set; } = string.Empty;

    [DisplayName("Швидкість (км/год)")]
    public int RecordedSpeed { get; set; }

    [DisplayName("Штраф (грн)")]
    public decimal FineAmount { get; set; }
}
