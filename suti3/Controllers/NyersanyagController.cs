using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace suti3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NyersanyagController : ControllerBase
    {
        // GET: api/<NyersanyagController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<NyersanyagController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<NyersanyagController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<NyersanyagController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<NyersanyagController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
