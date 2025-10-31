namespace TipRanks.Backend.Models;

/// <summary>
/// Interface for expert entity
/// </summary>
public interface IExpert
{
    string Name { get; }
    string Firm { get; }
    string Type { get; }
}

