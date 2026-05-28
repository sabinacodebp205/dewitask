using Dewi.Areas.Admin.ViewModels.Position;
using Dewi.DAL.Contexts;
using Dewi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dewi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _db;

        public int Id { get; private set; }
        public string Name { get; private set; }

        public PositionController(AppDbContext db)
        {
            _db= db;
        }
        public async Task<IActionResult> Index()
        {
            List<Position> positions = await _db.Positions.ToListAsync();
            return View(positions);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreatePositionVM positionVM)
        {
            if(!ModelState.IsValid) return View(positionVM);
            Position position = new Position()
            {
                Name = positionVM.Name
            };
            await _db.Positions.AddAsync(position);

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? Id)
        {
            if(Id == null) return NotFound();
            Position? position = await _db.Positions.FindAsync(Id);
            if(position == null) return NotFound();
            position.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? Id)
        {
            if (Id == null) return NotFound();
            Position? position = await _db.Positions.FindAsync(Id);
            if (position == null) return NotFound();
            position.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? Id)
        {
            if (Id == null) return NotFound();
            Position? position = await _db.Positions.FindAsync(Id);
            if (position == null) return NotFound();
            UpdatePositionVM positionVM = new UpdatePositionVM()
            {
                Id = position.Id,
                Name = position.Name,
            };
            return View(positionVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdatePositionVM positionVM)
        {
            if (!ModelState.IsValid) return View(positionVM);

            Position oldposition = await _db.Positions.FindAsync(positionVM.Id);
            if (oldposition == null) return NotFound();
            oldposition.Id = positionVM.Id;
            oldposition.Name = positionVM.Name;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));



        }
    }
}
