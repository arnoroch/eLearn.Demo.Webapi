//using Microsoft.AspNetCore.Mvc;

//namespace eLearn.Demo.WebApi.Controllers
//{
//    public class DataGenController : Controller
//    {
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Iksan.Shared;
using Aksan.Automapper.Model;
using System.Collections.Generic;

namespace eLearn.Demo.WebApi.Controllers
{
    [ApiController]
    [Route("api/data")]
    public class DataGeneratorController : ControllerBase
    {
        private readonly DataGenerator _generator;

        public DataGeneratorController()
        {
            _generator = new DataGenerator();
        }

        // GET api/DataGenerator/person
        [HttpGet("person")]
        public ActionResult<Personn> GetPerson()
        {
            var person = _generator.GenPerson();
            if (person is null)
            {
                return NotFound();
            }

            return Ok(person);
        }

        // GET api/DataGenerator/persons?count=5
        [HttpGet("persons")]
        public ActionResult<List<Personn>> GetPersons([FromQuery] int count = 10)
        {
            if (count <= 0)
            {
                return BadRequest("Query parameter 'count' must be greater than zero.");
            }

            var persons = _generator.GenPersonns(count);
            return Ok(persons);
        }
    }
}