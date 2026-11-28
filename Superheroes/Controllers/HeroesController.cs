using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Superheroes.Model;

namespace Superheroes.Controllers
{
    [Route("heroes")]
    public class HeroesController : Controller
    {
        private readonly ICharactersProvider _charactersProvider;

        public HeroesController(ICharactersProvider charactersProvider)
        {
            _charactersProvider = charactersProvider;
        }

        public async Task<IActionResult> Get()
        {
            var characters = await _charactersProvider.GetCharacters();

            return Ok(characters.Items.Where(c => c.Type == "hero"));
        }
    }
}
