using Lab1_WebProgramming.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab1_WebProgramming.Controllers
{
    public class StudentController : Controller
    {
        private List<Student> listStudents = new List<Student>();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public StudentController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            listStudents = new List<Student>()
            {

                new Student(){
                    Id = 1,
                    Name = "Trần Xuân Tuấn",
                    Branch = Branch.IT,
                    Gender = Gender.Male,
                    DateOfBirth = DateTime.Now,
                    IsRegular = true,
                    Address = "Hà Nội",
                    Email = "xuantuan@gmail.com",
                    AvatarUrl = "/images/avatars/avatar1.png",
                    Score = 9.0
                },
                new Student()
                {
                    Id = 2,
                    Name = "Nguyễn Thị Ngọc Lan",
                    Branch = Branch.BE,
                    Gender = Gender.Female,
                    DateOfBirth = DateTime.Now,
                    IsRegular = true,
                    Address = "Thái Nguyên",
                    Email = "ngoclan@gmail.com",
                    AvatarUrl = "/images/avatars/avatar2.png",
                    Score = 9.5
                },
                new Student()
                {
                    Id = 3,
                    Name = "Trần Văn Nam",
                    Branch = Branch.CE,
                    Gender = Gender.Male,
                    DateOfBirth = DateTime.Now,
                    IsRegular = true,
                    Address = "Hà Tĩnh",
                    Email = "tranNam@g.com",
                    AvatarUrl = "/images/avatars/avatar3.png",
                    Score = 8.25
                },
                new Student()
                {
                    Id = 4,
                    Name = "Lê Nguyễn Ngọc Anh",
                    Branch = Branch.EE,
                    Gender = Gender.Female,
                    DateOfBirth = DateTime.Now,
                    IsRegular = true,
                    Address = "Hà Nội",
                    Email = "ngocanh@g.com",
                    AvatarUrl = "/images/avatars/avatar4.png",
                    Score = 8.75
                }
            };
        }
        [Route("Admin/Student/List")]
        public IActionResult Index()
        {
            return View(listStudents);
        }
        [Route("Admin/Student/Add")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem{ Text = "IT", Value = "1"},
                new SelectListItem{ Text = "BE", Value = "2"},
                new SelectListItem{ Text = "CE", Value = "3"},
                new SelectListItem{ Text = "EE", Value = "4"},
            };
            return View();
        }
        [Route("Admin/Student/Add")]
        [HttpPost]
        public IActionResult Create(Student s)
        {
            if (s.AvatarFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "avatars");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + s.AvatarFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    s.AvatarFile.CopyTo(fileStream);
                }
                s.AvatarUrl = "/images/avatars/" + uniqueFileName;
            }

            if (ModelState.IsValid)
            {
                s.Id = listStudents.Last<Student>().Id + 1;
                listStudents.Add(s);
                return View("Index", listStudents);
            }
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();            
            return View();
        }
    }
}
