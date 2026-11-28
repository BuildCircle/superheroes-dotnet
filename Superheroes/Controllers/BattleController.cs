using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Superheroes.Filters;
using Superheroes.Model;

namespace Superheroes.Controllers
{
    [ApiController]
    [Route("battle")]
    public class BattleController : ControllerBase
    {
        [HttpGet]
        [HandleDataRetrievalErrors]
        [ApplyWeakness(Order = 0)]
        [CalculateWinner(Order = 1)]
        public void Get([FromQuery] Battle _) { }
    }
}