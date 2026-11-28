using System.Threading.Tasks;
using Superheroes.Model;

namespace Superheroes.Tests
{
    public class FakeCharactersProvider : ICharactersProvider
    {
        CharactersResponse _response;
        
        public void FakeResponse(CharactersResponse response)
        {
            _response = response;
        }

        Task<CharactersResponse> ICharactersProvider.GetCharactersAsync(CancellationToken _)
        {
            return Task.FromResult(_response);
        }
    }
}
