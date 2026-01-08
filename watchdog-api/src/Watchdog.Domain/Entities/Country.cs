using Watchdog.Domain.Enums;

namespace Watchdog.Domain.Entities;

public class Country(string name, bool isRiskCountry)
{
    public byte Id { get; set; }
    public string Name { get; set; } = name;
    public bool IsRiskCountry { get; private set; } = isRiskCountry;

}

