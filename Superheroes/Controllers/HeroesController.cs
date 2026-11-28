using Microsoft.AspNetCore.Mvc;
using Superheroes.Filters;

namespace Superheroes.Controllers
{
    [Route("heroes")]
    public class HeroesController : ControllerBase
    {
        [HttpGet]
        [HandleDataRetrievalErrors]
        [ListHeroes]
        public void Get() { }
    }
}
