using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagemnt.Controllers
{
    [ApiController] 
    [Route("api/[controller]")] 
    public class StudentController : ControllerBase
    {
        [Authorize(Roles = "Student")]
        [HttpGet("student-data")]
        public IActionResult GetStudentData()
        {
            return Ok("This is student-only data.");
        }
    }
}
