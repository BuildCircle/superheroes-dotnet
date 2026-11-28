using System.Text.Json.Serialization;

namespace Superheroes.Model
{
    [JsonConverter(typeof(JsonStringEnumConverter<CharacterType>))]
    public enum CharacterType
    {
        [JsonStringEnumMemberName("hero")]
        Hero,

        [JsonStringEnumMemberName("villain")]
        Villain
    }
}
