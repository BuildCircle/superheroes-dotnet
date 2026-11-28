namespace Superheroes.Model;

[ModelBinder(typeof(CharacterBinder))]
public class CharacterResponse
{
    public required string Name { get; set; }

    public required double Score { get; set; }

    public required CharacterType Type { get; set; }

    public string? Weakness { get; set; }
}
