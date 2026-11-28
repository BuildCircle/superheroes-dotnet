namespace Superheroes.Model;

/// <summary>A hero or a villain.</summary>
[ModelBinder(typeof(CharacterBinder))]
public record CharacterResponse
{
    /// <summary>Name of the character.</summary>
    /// <example>Batman</example>
    public required string Name { get; init; }

    /// <summary>Strength of the character. The higher score wins a battle.</summary>
    /// <example>8.3</example>
    public required double Score { get; init; }

    /// <summary>Whether the character is a hero or a villain.</summary>
    /// <example>hero</example>
    public required CharacterType Type { get; init; }

    /// <summary>Name of the villain that the hero is weak against, if any.</summary>
    /// <example>Joker</example>
    public string? Weakness { get; init; }
}
