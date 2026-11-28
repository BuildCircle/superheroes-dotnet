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
        [HandleModelValidationErrors(Order = 0)]
        [ApplyWeakness(Order = 1)]
        public ActionResult<CharacterResponse> Get(Battle battle)
        {
            if(battle.Hero.Score > battle.Villain.Score)
            {
                return battle.Hero;
            }

            return battle.Villain;
        }
    }
}