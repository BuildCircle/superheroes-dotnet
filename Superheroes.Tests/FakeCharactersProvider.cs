using System.Threading.Tasks;
using Superheroes.Model;

namespace Superheroes.Tests
{
    public class FakeCharactersProvider : ICharactersProvider
    {
        CharactersResponse _response;
        Exception _exception;
        
        public void FakeResponse(CharactersResponse response)
        {
            _response = response;
        }

        public void FakeException(Exception exception)
        {
            _exception = exception;
        }

        Task<CharactersResponse> ICharactersProvider.GetCharactersAsync(CancellationToken _)
        {
            if (_exception is not null)
            {
                return Task.FromException<CharactersResponse>(_exception);
            }

            return Task.FromResult(_response);
        }
    }
}
