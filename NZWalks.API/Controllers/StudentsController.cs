using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {

        private string[] studentNames = new string[] { "Albert", "Mohan", "Van", "Abi", "Saro" };

        //Get method
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(studentNames);
        }


    }
}
