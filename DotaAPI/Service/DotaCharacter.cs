using DotaAPI.Data;
using DotaAPI.Models;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Linq;

namespace DotaAPI.Service {
    public class DotaCharacter(AppDbContext context) : IDotaCharacter {

        public List<Character> ShowAllCharacter() {
            return context.Characters.ToList();
        }

        public Character? GetCharacterByID(int id) {

            Character? character = context.Characters.FirstOrDefault(c => c.Id == id);

            return character;
        }

        public string CompareTwoHero(int id, int id2) {

            Character? firstCharacter = context.Characters.FirstOrDefault(c => c.Id == id);
            Character? secondCharacter = context.Characters.FirstOrDefault(c => c.Id == id2);

            if (firstCharacter != null && secondCharacter != null) {

                int firstCharacterPower = firstCharacter.power + firstCharacter.agility;
                int secondCharacterPower = secondCharacter.power + secondCharacter.agility;

                if (firstCharacterPower > secondCharacterPower) {

                    return firstCharacter.name;

                }
                else if (firstCharacterPower < secondCharacterPower) {

                    return secondCharacter.name;

                }
                else {
                    return "=";
                }
                    
            } else {
                return "Error";
            }

        }

        public Character AddNewCharacter(Character character) {

            var newCharacter = new Character() {
                name = character.name,
                power = character.power,
                agility = character.agility
            };

            context.Characters.Add(newCharacter);
            context.SaveChanges();

            return newCharacter;

        }

        public bool UpdateCharacter(int id, Character character) {

            Character? idCharacter = context.Characters.Find(id);
            if(idCharacter == null) {
                return false;
            }

            idCharacter.name = character.name;
            idCharacter.power = character.power;
            idCharacter.agility = character.agility;

            context.SaveChanges();

            return true;

        }

        public string DeleteCharacter(int id) {

            Character? characterToDelete = context.Characters.Find(id);
            if (characterToDelete == null) {
                return "There is no character with this ID";
            }

            context.Characters.Remove(characterToDelete);
            context.SaveChanges();

            return characterToDelete.name + " is deleted!";

        }

    }
}
