using Dewi.Areas.Admin.ViewModels.Employee;
using Dewi.DAL.Contexts;
using Dewi.Models;
using Dewi.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dewi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        private IWebHostEnvironment _env;

        public EmployeeController(AppDbContext db,IWebHostEnvironment env)
        {
           _db= db; 
           _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Employee> employees = await _db.Employees
                 .Include(e => e.Position)
                .ToListAsync();

            return View(employees);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeVM employeeVM)
        {
            if (!ModelState.IsValid)
            {
                return View(employeeVM);
            }
            if(employeeVM.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Imagefile is required");
                return View(employeeVM);
            }
            if(employeeVM.ImageFile.ContentType.Contains("/image")) 
            {
                ModelState.AddModelError("ImageFile", "File must be imagefile");
                return View(employeeVM);
            }
            if (employeeVM.ImageFile.Length > 2*1024*1024)
            {
                ModelState.AddModelError("ImageFile", "File must be maxsimum 2mb");
                return View(employeeVM);
            }

            Employee employee = new Employee()
            {
                Name = employeeVM.Name,
                Surname = employeeVM.Surname,
                PositionID = employeeVM.PositionID,
                ImageUrl = employeeVM.ImageFile.SaveImage(_env, "upload/employee")
            };
            await _db.Employees.AddAsync(employee);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? Id)
        {
            if (Id == null) return NotFound();
            Employee employee = await _db.Employees.FindAsync(Id);
            if (employee == null) return NotFound();    
            employee.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? Id)
        {
            if (Id == null) return NotFound();
            Employee employee = await _db.Employees.FindAsync(Id);
            if (employee == null) return NotFound();
            employee.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }
        public async Task<IActionResult> Update (int? Id)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            if (Id == null) return NotFound();
            Employee employee = await _db.Employees
                .Include(e=>e.Position)
                .FirstOrDefaultAsync(e=>e.Id == Id);

            UpdateEmployeeVM employeeVM = new UpdateEmployeeVM()
            {
                Id = employee.Id,
                Name = employee.Name,
                Surname = employee.Surname,
                PositionID = employee.PositionID,
                ImageUrl = employee.ImageUrl

            };
            return View(employeeVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateEmployeeVM employeeVM)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync(); 
           
            Employee? oldemployee = await _db.Employees.FindAsync( employeeVM.Id);
            oldemployee.Id = employeeVM.Id;
            oldemployee.Name = employeeVM.Name;
            oldemployee.Surname= employeeVM.Surname;
            oldemployee.ImageUrl = employeeVM.ImageFile.SaveImage(_env,"upload/employee");

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
               

            
        }

    }
}
