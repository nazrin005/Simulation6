using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteakHouse.Areas.Admin.ViewModels.Food;
using SteakHouse.DAL;
using SteakHouse.Models;
using SteakHouse.Utilities;

namespace SteakHouse.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class FoodController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public FoodController(AppDbContext db,IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Food> foods = await _db.Foods
                .Include(f => f.Category)
                .ToListAsync();
            return View(foods);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories=await _db.Categories.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateFoodVM foodVM)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if(!ModelState.IsValid) return View(foodVM);
            if(foodVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required.");
                return View(foodVM);
            }
            if (!foodVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "Image must be imagetype.");
                return View(foodVM);
            }
            if(foodVM.ImageFile.Length>2*1024*1024)
            {
                ModelState.AddModelError("ImageFile", "Image can not exceed 2MB.");
                return View(foodVM);
            }
            Food food = new Food()
            {
                Name = foodVM.Name,
                Description = foodVM.Description,
                Price = foodVM.Price,
                ImageUrl = foodVM.ImageFile.SaveImage(_env, "uploads/foods"),
                CategoryId = foodVM.CategoryId
            };
            await _db.AddAsync(food);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete (int id)
        {
            Food food=await _db.Foods.FindAsync(id);
            food.IsDeleted=true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            Food food = await _db.Foods.FindAsync(id);
            food.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            Food food = _db.Foods.Find(id);
            UpdateFoodVM foodVM = new UpdateFoodVM()
            {
                Id = food.Id,
                Name = food.Name,
                Description = food.Description,
                Price = food.Price,
                ImageUrl = food.ImageUrl,
                CategoryId = food.CategoryId
            };
            return View(foodVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateFoodVM foodVM)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if (!ModelState.IsValid) return View(foodVM);
            if (foodVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required.");
                return View(foodVM);
            }
            if (!foodVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "Image must be imagetype.");
                return View(foodVM);
            }
            if (foodVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Image can not exceed 2MB.");
                return View(foodVM);
            }

            Food oldFood= await _db.Foods.FindAsync(foodVM.Id);
            oldFood.Name=foodVM.Name;
            oldFood.Description=foodVM.Description;
            oldFood.Price=foodVM.Price;
            oldFood.ImageUrl=foodVM.ImageFile.SaveImage(_env,"uploads/foods");
            oldFood.CategoryId=foodVM.CategoryId;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
