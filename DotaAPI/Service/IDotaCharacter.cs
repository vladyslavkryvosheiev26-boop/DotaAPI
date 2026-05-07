using DotaAPI.Models;

namespace DotaAPI.Service {
    public interface IDotaCharacter {

        public List<Character> ShowAllCharacter();

        public Character? GetCharacterByID(int id);

        public string CompareTwoHero(int id, int id2);

        public Character AddNewCharacter(Character character);

        public bool UpdateCharacter(int id, Character character);

        public string DeleteCharacter(int id);

    }
}
