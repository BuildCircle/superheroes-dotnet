using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Superheroes.Filters;
using Superheroes.Model;

namespace Superheroes.Controllers
{
    [Route("battle")]
    public class BattleController : Controller
    {
        [HandleDataRetrievalErrors]
        public ActionResult<CharacterResponse> Get(CharacterResponse hero, CharacterResponse villain)
        {
            if(hero is null || villain is null)
            {
                return NotFound();
            }

            if(hero.Type != "hero" || villain.Type != "villain")
            {
                return BadRequest();
            }

            var heroScore = hero.Score;
            if(hero.Weakness == villain.Name)
            {
                heroScore--;
            }

            if(heroScore > villain.Score)
            {
                return hero;
            }

            return villain;
        }
    }
}