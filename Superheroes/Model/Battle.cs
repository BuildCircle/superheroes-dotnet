using System.ComponentModel.DataAnnotations;

namespace Superheroes.Model
{
    public class Battle
    {
        [Required]
        public CharacterResponse Hero { get; set; }

        [Required]
        public CharacterResponse Villain { get; set; }
    }
}
