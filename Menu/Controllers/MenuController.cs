using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Menu.Data;
using Menu.Models;
namespace Menu.Controllers
{
    public class MenuController : Controller
    {
        private readonly MenuContext _context;

        public MenuController(MenuContext context)
        {
           
            _context = context;
        }
        
        public  async Task<IActionResult> Index(string searchString)
        {
            var Item = from d in _context.Dishes select d;
            if(!string.IsNullOrEmpty(searchString))
            {
                Item=Item.Where(I=>I.Name.Contains(searchString));
                return View(await Item.ToListAsync());
            }
            return View(await _context.Dishes.ToListAsync());
        }
        public async Task<IActionResult> Details(int id)
        {
            var Dish = await _context.Dishes.Include(di => di.DishIngredients).ThenInclude(i => i.Ingredient).FirstOrDefaultAsync(x => x.Id == id);

            if (ModelState.IsValid)
            {
                return View(Dish);

            }
            return NotFound();
        }
    }
}
