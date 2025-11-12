using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Students()
        {
            string[] names = new string[] { "Darshan", "Harish", "Kaushik","Balu" };
            return Ok(names); 
        }
    }
}
