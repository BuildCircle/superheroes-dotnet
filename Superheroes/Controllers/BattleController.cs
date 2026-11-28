namespace Superheroes.Controllers;

[ApiController]
[Route("battle")]
public class BattleController : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Battle a hero against a villain")]
    [EndpointDescription("Returns the winner. A hero loses one point when the villain is its weakness.")]
    [ProducesResponseType<CharacterResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout, "application/problem+json")]
    [HandleDataRetrievalErrors]
    [ApplyWeakness(Order = 0)]
    [CalculateWinner(Order = 1)]
    public void Get([FromQuery] Battle _) { }
}
