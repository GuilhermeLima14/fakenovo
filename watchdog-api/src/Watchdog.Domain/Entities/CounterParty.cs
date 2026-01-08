namespace Watchdog.Domain.Entities;

public class CounterParty(byte id, string name, byte countryId)
{
    public byte Id { get; private set; } = id;
    public string Name { get; set; } = name;
    public byte CountryId { get; set; } = countryId;
    public Country Country { get; set; } = null!;
}
