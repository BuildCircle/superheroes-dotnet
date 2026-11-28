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

        public async Task<ActionResult<CharacterResponse>> GetAsync(string hero, string villain, CancellationToken ct)
        {
            CharactersResponse characters;
            try
            {
                characters = await _charactersProvider.GetCharactersAsync(ct);
            }
            catch (TaskCanceledException e) when (e.InnerException is TimeoutException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch (Exception e) when (e is HttpRequestException or System.Text.Json.JsonException)
            {
                return StatusCode(StatusCodes.Status502BadGateway);
            }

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
                return character1;
            }

            return character2;
        }
    }
}