using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Superheroes.Model;

namespace Superheroes.Controllers
{
    [Route("battle")]
    public class BattleController : Controller
    {
        private readonly ICharactersProvider _charactersProvider;

        public BattleController(ICharactersProvider charactersProvider)
        {
            _charactersProvider = charactersProvider;
        }

        public async Task<IActionResult> GetAsync(string hero, string villain, CancellationToken ct)
        {
            var characters = await _charactersProvider.GetCharactersAsync(ct);
            CharacterResponse character1 = null;
            CharacterResponse character2 = null;

            foreach(var character in characters.Items)
            {
                if(character.Name == hero)
                {
                    character1 = character;
                }
                if(character.Name == villain)
                {
                    character2 = character;
                }
            }

            if(character1 is null || character2 is null)
            {
                return NotFound();
            }

            if(character1.Type != "hero" || character2.Type != "villain")
            {
                return BadRequest();
            }

            var heroScore = character1.Score;
            if(character1.Weakness == character2.Name)
            {
                heroScore--;
            }

            if(heroScore > character2.Score)
            {
                return Ok(character1);
            }

            return Ok(character2);
        }
    }
}