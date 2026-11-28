using Xunit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using System.Threading.Tasks;
using Shouldly;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Superheroes.Model;

namespace Superheroes.Tests
{
    public class BattleTests
    {
        private class SuperheroesFactory : WebApplicationFactory<Program>
        {
            private readonly ICharactersProvider _charactersProvider;

            public SuperheroesFactory(ICharactersProvider charactersProvider)
            {
                _charactersProvider = charactersProvider;
            }

            protected override void ConfigureWebHost(IWebHostBuilder builder)
            {
                builder.ConfigureTestServices(services => services.AddSingleton(_charactersProvider));
            }
        }

        [Fact]
        public async Task CanGetHeros()
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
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
                }
            });

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);

            var character = await response.Content.ReadFromJsonAsync<CharacterResponse>();

            character.Name.ShouldBe("Batman");
        }

        [Fact]
        public async Task HeroLosesPointAgainstWeakness()
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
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
                }
            });

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);

            var character = await response.Content.ReadFromJsonAsync<CharacterResponse>();

            character.Name.ShouldBe("Joker");
        }

        [Theory]
        [InlineData("Unknown", "Joker", "Hero")]
        [InlineData("Batman", "Unknown", "Villain")]
        public async Task ReturnsBadRequestForUnknownCharacter(string hero, string villain, string field)
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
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
                }
            });

            var response = await client.GetAsync($"battle?hero={hero}&villain={villain}");

            response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

            problem.Errors[field].ShouldBe(new[] { "Unknown character 'Unknown'." });
        }

        [Theory]
        [InlineData("Joker", "Joker", "Hero")]
        [InlineData("Batman", "Batman", "Villain")]
        [InlineData("Joker", "Batman", "Hero")]
        [InlineData("Joker", "Batman", "Villain")]
        public async Task ReturnsBadRequestForWrongCharacterType(string hero, string villain, string field)
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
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
                }
            });

            var response = await client.GetAsync($"battle?hero={hero}&villain={villain}");

            response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

            problem.Errors[field].ShouldBe(new[] { $"Must be a {field}" });
        }

        [Theory]
        [InlineData("battle?villain=Joker", "Hero")]
        [InlineData("battle?hero=Batman", "Villain")]
        [InlineData("battle", "Hero")]
        [InlineData("battle", "Villain")]
        public async Task ReturnsBadRequestForMissingCharacter(string uri, string field)
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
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
                }
            });

            var response = await client.GetAsync(uri);

            response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

            problem.Errors[field].ShouldBe(new[] { $"The {field} field is required." });
        }

        [Fact]
        public async Task ReturnsBadGatewayWhenCharactersUnavailable()
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            charactersProvider.FakeException(new HttpRequestException());

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");

            response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        }

        [Fact]
        public async Task ReturnsBadGatewayWhenCharactersInvalid()
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            charactersProvider.FakeException(new System.Text.Json.JsonException());

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");

            response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        }

        [Fact]
        public async Task ReturnsGatewayTimeoutWhenCharactersTimeOut()
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            charactersProvider.FakeException(new TaskCanceledException(null, new TimeoutException()));

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");

            response.StatusCode.ShouldBe(HttpStatusCode.GatewayTimeout);
        }

        [Fact]
        public async Task ReturnsMethodNotAllowedForPost()
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            var response = await client.PostAsync("battle?hero=Batman&villain=Joker", null);

            response.StatusCode.ShouldBe(HttpStatusCode.MethodNotAllowed);
        }

        [Fact]
        public async Task DoesNotReuseCharactersFromPreviousBattle()
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new SuperheroesFactory(charactersProvider);

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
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
                }
            });

            await client.GetAsync("battle?hero=Batman&villain=Joker");

            var response = await client.GetAsync("battle?hero=Unknown&villain=Joker");

            var content = await response.Content.ReadAsStringAsync();
            content.ShouldNotContain("Batman");
        }
    }
}
