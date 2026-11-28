namespace Superheroes.Controllers;

[ApiController]
[Route("heroes")]
public class HeroesController : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List heroes")]
    [ProducesResponseType<IEnumerable<CharacterResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout, "application/problem+json")]
    [HandleDataRetrievalErrors]
    [ListHeroes]
    public void Get() { }
}
