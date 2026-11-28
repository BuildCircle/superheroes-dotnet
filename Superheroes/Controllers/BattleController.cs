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
        public ActionResult<CharacterResponse> Get(Battle battle)
        {
            if(battle.Hero is null || battle.Villain is null)
            {
                return NotFound();
            }

            if(battle.Hero.Type != "hero" || battle.Villain.Type != "villain")
            {
                return BadRequest();
            }

            var heroScore = battle.Hero.Score;
            if(battle.Hero.Weakness == battle.Villain.Name)
            {
                heroScore--;
            }

            if(heroScore > battle.Villain.Score)
            {
                return battle.Hero;
            }

            return battle.Villain;
        }
    }
}