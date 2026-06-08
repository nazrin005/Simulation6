using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteakHouse.DAL;
using SteakHouse.Models;

namespace SteakHouse.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db=db;
        }
        public async Task<IActionResult> Index()
        {
            List<Food> foods = await _db.Foods
                .Include(f => f.Category)
                .ToListAsync();
            return View(foods);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if(id is null)
            {
                return View();
            }
            Food? food =await _db.Foods
                .Include(f => f.Category)
                .FirstOrDefaultAsync( f => f.Id==id);
            return View(food);
        }
    }
}
