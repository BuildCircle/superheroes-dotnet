using Microsoft.AspNetCore.Mvc;
using Superheroes.Filters;

namespace Superheroes.Controllers
{
    [Route("heroes")]
    public class HeroesController : Controller
    {
        [HandleDataRetrievalErrors]
        [ListHeroes]
        public void Get() { }
    }
}
