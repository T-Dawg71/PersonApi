using Microsoft.AspNetCore.Mvc;
using PersonApi.Models;
using PersonApi.Services;

namespace PersonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly FileManager _fileManager;

        public PersonController()
        {
            _fileManager = FileManager.Instance;
        }

        [HttpGet]
        public ActionResult<List<Person>> GetAll()
        {
            return Ok(_fileManager.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Person> Get(string id)
        {
            var person = _fileManager.GetById(id);

            if (person == null)
                return NotFound();

            return Ok(person);
        }

        [HttpPost]
        public IActionResult Add(Person person)
        {
            person.Id = Guid.NewGuid().ToString();
            _fileManager.Add(person);
            return Ok(person);
        }

        [HttpPut]
        public IActionResult Update(Person person)
        {
            _fileManager.Update(person);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            _fileManager.Delete(id);
            return Ok();
        }
    }
}