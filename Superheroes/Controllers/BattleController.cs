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
        [HandleModelValidationErrors]
        public ActionResult<CharacterResponse> Get(Battle battle)
        {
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