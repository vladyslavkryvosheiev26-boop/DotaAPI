using Microsoft.AspNetCore.Mvc;

using DotaAPI.Models;
using DotaAPI.Service;
using System.Diagnostics.Eventing.Reader;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace DotaAPI.Controllers {

    [ApiController]
    [Route("[controller]")]
    public class CharactersController(IDotaCharacter _service) : ControllerBase {

        private readonly IDotaCharacter service = _service;


        [HttpGet]
        public ActionResult<IEnumerable<Character>> GetAllCharacter() {
            List<Character> allCharacter = service.ShowAllCharacter();
            return Ok(allCharacter);
        }

        [HttpGet("{id}")]

        public ActionResult<Character> GetCharacterByID(int id) { 
        Character? character = service.GetCharacterByID(id);
            if (character != null) {
                return Ok(character);
            }
            else { 
                return BadRequest("Chmo!");
            }
        }

        [HttpGet("fight")]

        public ActionResult<string> CompareTwoCharacter(int id, int id2) {

            string answer = service.CompareTwoHero(id, id2);

            if (answer == "=") {
                return Ok("They have same stats!");
            }
            else if (answer == "Error") {
                return BadRequest("Chmo!");
            }
            else {
                return Ok(answer + " is strongest!");
            }

        }

        [HttpDelete]

        public ActionResult<string> DeleteCharacter(int id) { 

            string answer = service.DeleteCharacter(id);
            return Ok(answer);

        }

        [HttpPost]

        public ActionResult<Character> AddNewCharacter(Character character) { 

            service.AddNewCharacter(character);
            return Ok(character);
        }

        [HttpPut]

        public ActionResult<bool> UpdateCharacter(int id, Character character) {

            bool answer = service.UpdateCharacter(id, character);
            return Ok(answer);

        }
    }
}
