using Xunit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using System.Threading.Tasks;
using Shouldly;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Superheroes.Model;

namespace Superheroes.Tests
{
    public class HerosTests
    {
        [Fact]
        public async Task CanGetHeros()
        {
            var charactersProvider = new FakeCharactersProvider();

            using var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<ICharactersProvider>(charactersProvider)));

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

            var response = await client.GetAsync("heroes");

            var heroes = await response.Content.ReadFromJsonAsync<CharacterResponse[]>();

            heroes.Select(h => h.Name).ShouldBe(new[] { "Batman" });
        }
    }
}
