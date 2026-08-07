using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Chico.Latex;
using System.IO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API_Banco_Questoes_Latex.Controllers.Latex
{
    [Route("api/[controller]")]
    [ApiController]
    public class LatexController : ControllerBase
    {
        // GET: api/<LatexController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<LatexController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<LatexController>
        [HttpPost]
        [Consumes("text/plain")]
        [Produces("image/png")]
        public async Task<IActionResult> Post(
            [FromBody] string body,
            [FromQuery] int widthImagePixels = 500
        )
        {
            LatexRender lr = new LatexRender(null);
            lr.AutoGenerateImage = false;
            lr.Latex = body;
            await lr.GenerateImageFromLatex();
            using (MemoryStream ms = new MemoryStream())
            {
                lr.LatexImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return File(ms.ToArray(), "image/png");
            }
            
        }

        // PUT api/<LatexController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<LatexController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
