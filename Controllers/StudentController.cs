using Microsoft.AspNetCore.Mvc;
using student_reg_netcore_mvc.Models;

namespace student_reg_netcore_mvc.Controllers
{
    public class StudentController : Controller
    {
        // Mock data (you can later replace with DB or API)
        private static readonly List<Student> Students = new()
        {
            new Student { Id = 1, StudentCode = "STU001", FullName = "Alice Johnson", BirthDate = new DateOnly(2003, 8, 10), Course = "BSCS" },
            new Student { Id = 2, StudentCode = "STU002", FullName = "Bob Reyes", BirthDate = new DateOnly(2002, 6, 15), Course = "BSIT" },
            new Student { Id = 3, StudentCode = "STU003", FullName = "Charlie Dela Cruz", BirthDate = new DateOnly(2001, 12, 22), Course = "BSECE" }
        };

        public IActionResult StudentMasterlist()
        {
            return View(Students);
        }

        // Optional: if you want to fetch data via Ajax
        [HttpGet]
        public JsonResult GetStudents()
        {
            return Json(Students);
        }
    }
}
