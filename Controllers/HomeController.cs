using Dewi.DAL.Contexts;
using Dewi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dewi.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db= db;
        }
        public async Task<IActionResult> Index()
        {
            List<Employee> employees = await _db.Employees.ToListAsync();
            return View(employees);
        }
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return NotFound();
            Employee? employee =  await _db.Employees.FirstOrDefaultAsync(e=>e.Id==id);
            return View(employee);
       
        }
    }
}
