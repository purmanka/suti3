using Microsoft.AspNetCore.Mvc;
using suti3.Models;

namespace SutiReceptek.Controllers
{
    [Route("api/fogasok")]
    [ApiController]
    public class FogasokController : ControllerBase
    {
        // GET api/fogasok  – teljes tábla (3p)
        [HttpGet]
        public IActionResult Get()
        {
            ReceptContext context = new ReceptContext();
            return Ok(context.Fogasok.ToList());
        }

        // GET api/fogasok/5  – egy rekord (2p)
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            ReceptContext context = new ReceptContext();
            var keresett = context.Fogasok.FirstOrDefault(x => x.FogasId == id);
            if (keresett == null) return NotFound();
            return Ok(keresett);
        }

        // POST api/fogasok  – új rekord (5p)
        [HttpPost]
        public IActionResult Post([FromBody] Fogasok uj)
        {
            ReceptContext context = new ReceptContext();
            context.Fogasok.Add(uj);
            context.SaveChanges();
            return Ok();
        }

        // POST api/fogasok/5  – módosítás HttpPost-tal (3p)
        [HttpPost("{id}")]
        public IActionResult Modosit(int id, [FromBody] Fogasok modositott)
        {
            ReceptContext context = new ReceptContext();
            var regi = context.Fogasok.FirstOrDefault(x => x.FogasId == id);
            if (regi == null) return NotFound();
            regi.FogasNev = modositott.FogasNev;
            regi.Leiras = modositott.Leiras;
            context.SaveChanges();
            return Ok();
        }

        // DELETE api/fogasok/5  – törlés (3p)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            ReceptContext context = new ReceptContext();
            var torlendo = context.Fogasok.FirstOrDefault(x => x.FogasId == id);
            if (torlendo == null) return NotFound();
            context.Remove(torlendo);
            context.SaveChanges();
            return Ok();
        }
    }
}
