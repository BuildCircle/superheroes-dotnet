using System.ComponentModel.DataAnnotations;
using Superheroes.Validation;

namespace Superheroes.Model
{
    public class Battle
    {
        [Required]
        [CharacterType(CharacterType.Hero)]
        public CharacterResponse Hero { get; set; }

        [Required]
        [CharacterType(CharacterType.Villain)]
        public CharacterResponse Villain { get; set; }
    }
}
