using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Superheroes.Filters;
using Superheroes.Model;

namespace Superheroes.Controllers
{
    [Route("battle")]
    public class BattleController : ControllerBase
    {
        [HttpGet]
        [HandleDataRetrievalErrors]
        [HandleModelValidationErrors(Order = 0)]
        [ApplyWeakness(Order = 1)]
        [CalculateWinner(Order = 2)]
        public void Get(Battle _) { }
    }
}