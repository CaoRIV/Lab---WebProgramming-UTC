using Lab1_WebProgramming.Data;
using Lab1_WebProgramming.Models;
using Microsoft.AspNetCore.Mvc;
namespace Lab1_WebProgramming.ViewComponents
{
    public class MajorViewComponent : ViewComponent
    {
        SchoolDb db;
        List<Major> majors;
        public MajorViewComponent(SchoolDb _context)
        {
            db = _context;
            majors = db.Majors.ToList();
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("RenderMajor", majors);
        }
    }
}
