namespace Superheroes.Tests;

public class McpTests
{
    [Fact]
    public async Task ListsTools()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        await using var client = await CreateClientAsync(factory);

        var tools = await client.ListToolsAsync(cancellationToken: TestContext.Current.CancellationToken);

        tools.Select(tool => tool.Name).ShouldBe(["battle", "list_heroes"], ignoreOrder: true);
    }

    [Theory]
    [InlineData("battle")]
    [InlineData("list_heroes")]
    public async Task DescribesOutput(string name)
    {
        using var factory = new SuperheroesFactory(new FakeCharactersProvider());

        await using var client = await CreateClientAsync(factory);

        var tool = (await client.ListToolsAsync(cancellationToken: TestContext.Current.CancellationToken)).Single(tool => tool.Name == name);

        var schema = tool.ProtocolTool.OutputSchema!.Value.GetRawText();
        schema.ShouldContain("Name of the character.");
        schema.ShouldContain("Strength of the character.");
    }

    [Fact]
    public async Task Battles()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        charactersProvider.FakeResponse(new CharactersResponse
        {
            Items =
            [
                new CharacterResponse
                {
                    Name = "Batman",
                    Score = 8.3,
                    Type = CharacterType.Hero,
                    Weakness = "Joker"
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = CharacterType.Villain
                }
            ]
        });

        await using var client = await CreateClientAsync(factory);

        var result = await client.CallToolAsync("battle", new Dictionary<string, object?> { ["hero"] = "Batman", ["villain"] = "Joker" }, cancellationToken: TestContext.Current.CancellationToken);

        result.IsError.ShouldNotBe(true);
        result.Content.OfType<TextContentBlock>().Single().Text.ShouldContain("\"name\":\"Joker\"");
    }

    [Fact]
    public async Task ListsHeroes()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        charactersProvider.FakeResponse(new CharactersResponse
        {
            Items =
            [
                new CharacterResponse
                {
                    Name = "Batman",
                    Score = 8.3,
                    Type = CharacterType.Hero
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = CharacterType.Villain
                }
            ]
        });

        await using var client = await CreateClientAsync(factory);

        var result = await client.CallToolAsync("list_heroes", cancellationToken: TestContext.Current.CancellationToken);

        var text = result.Content.OfType<TextContentBlock>().Single().Text;
        text.ShouldContain("\"name\":\"Batman\"");
        text.ShouldNotContain("Joker");
    }

    [Fact]
    public async Task ReportsUnknownCharacter()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        charactersProvider.FakeResponse(new CharactersResponse
        {
            Items =
            [
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = CharacterType.Villain
                }
            ]
        });

        await using var client = await CreateClientAsync(factory);

        var result = await client.CallToolAsync("battle", new Dictionary<string, object?> { ["hero"] = "Nobody", ["villain"] = "Joker" }, cancellationToken: TestContext.Current.CancellationToken);

        result.IsError.ShouldBe(true);
        result.Content.OfType<TextContentBlock>().Single().Text.ShouldContain("Unknown character 'Nobody'.");
    }

    private static Task<McpClient> CreateClientAsync(SuperheroesFactory factory)
    {
        var options = new HttpClientTransportOptions { Endpoint = new Uri(factory.Server.BaseAddress, "mcp") };

        return McpClient.CreateAsync(new HttpClientTransport(options, factory.CreateClient()), cancellationToken: TestContext.Current.CancellationToken);
    }
}
