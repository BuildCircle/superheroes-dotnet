using Microsoft.AspNetCore.Mvc;
using Superheroes.Binding;

namespace Superheroes.Model
{
    [ModelBinder(typeof(CharacterBinder))]
    public class CharacterResponse
    {
        public string Name { get; set; }
        public double Score { get; set; }
        public CharacterType Type { get; set; }
        public string Weakness { get; set; }
    }
}