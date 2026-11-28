using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Superheroes.Filters;
using Superheroes.Model;

namespace Superheroes.Controllers
{
    [Route("heroes")]
    public class HeroesController(ICharactersProvider charactersProvider) : Controller
    {
        [HandleDataRetrievalErrors]
        public async Task<ActionResult<CharacterResponse[]>> GetAsync(CancellationToken ct)
        {
            var characters = await charactersProvider.GetCharactersAsync(ct);

            return characters.Items.Where(c => c.Type == CharacterType.Hero).ToArray();
        }
    }
}
