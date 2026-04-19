using CookbookDatabase.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CookbookDatabase.Pages.Recipes
{
    public class RecipeModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        
        public dynamic Recipe { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        
        public RecipeModel(ApplicationDbContext db)
        {
            _db = db;
        }
        
        public async Task<IActionResult> OnGetAsync(string type, string name)
        {
            Type = char.ToUpper(type[0]) + type[1..].ToLower();
            Name = name;

            switch (type.ToLower())
            {
                case "salad":
                    Recipe = await _db.Salad.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "soup":
                    Recipe = await _db.Soup.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "appetizer":
                    Recipe = await _db.Appetizer.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "meat":
                    Recipe = await _db.Meat.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "poultry":
                    Recipe = await _db.Poultry.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "seafood":
                    Recipe = await _db.Seafood.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "vegetable":
                    Recipe = await _db.Vegetable.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "side":
                    Recipe = await _db.Side.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "dessert":
                    Recipe = await _db.Dessert.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "breakfast":
                    Recipe = await _db.Breakfast.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                case "misc":
                    Recipe = await _db.Misc.FirstOrDefaultAsync(r => r.Name == name);
                    break;
                default:
                    break;
            }

            return Page();
        }
    }
}