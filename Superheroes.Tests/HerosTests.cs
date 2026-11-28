using Xunit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using System.Threading.Tasks;
using Shouldly;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    }
                }
            });

            var response = await client.GetAsync("heroes");

            var responseJson = await response.Content.ReadAsStringAsync();
            var heroes = JsonConvert.DeserializeObject<JArray>(responseJson);

            heroes.Select(h => h.Value<string>("name")).ShouldBe(new[] { "Batman" });
        }
    }
}
