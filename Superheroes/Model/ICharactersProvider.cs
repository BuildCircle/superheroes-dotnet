using System.Threading.Tasks;

namespace Superheroes.Model
{
    public interface ICharactersProvider
    {
        Task<CharactersResponse> GetCharacters();
    }
}