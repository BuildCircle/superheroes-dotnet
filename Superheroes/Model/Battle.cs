namespace Superheroes.Model;

public class Battle
{
    [Description("Name of the hero")]
    [BindRequired]
    [CharacterType(CharacterType.Hero)]
    public required CharacterResponse Hero { get; set; }

    [Description("Name of the villain")]
    [BindRequired]
    [CharacterType(CharacterType.Villain)]
    public required CharacterResponse Villain { get; set; }
}
