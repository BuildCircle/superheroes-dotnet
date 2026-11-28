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

        public async Task<IActionResult> GetAsync(CancellationToken ct)
        {
            var characters = await _charactersProvider.GetCharactersAsync(ct);

            return Ok(characters.Items.Where(c => c.Type == "hero"));
        }
    }
}
