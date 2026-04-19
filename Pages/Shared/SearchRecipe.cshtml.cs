using CookbookDatabase.Data;
using CookbookDatabase.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CookbookDatabase.Pages.Shared
{
    [BindProperties]
    public class SearchRecipeModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public string SearchRecipe { get; set; }

        public List<Recipe> Recipes { get; set; } = [];
        //public List<CustomRecipe> CustomRecipes { get; set; } = [];

        public List<dynamic> SearchRecipes { get; set; } = [];

        public SearchRecipeModel(ApplicationDbContext db)
        {
            _db = db;

            SearchRecipes.Add(Recipes);
            //SearchRecipes.Add(CustomRecipes);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!string.IsNullOrEmpty(SearchRecipe))
            {
                TempData["SearchRecipe"] = SearchRecipe;

                //List<CustomRecipe> customRecipes = await _db.CustomRecipes.Where(s => s.Name.Contains(SearchRecipe)).OrderBy(r => r.Name).ToListAsync();

                List<Salad> salads = await _db.Salad.Where(s => s.Name.Contains(SearchRecipe)).OrderBy(r => r.Name)
                    .ToListAsync();
                List<Soup> soups = await _db.Soup.Where(s => s.Name.Contains(SearchRecipe)).OrderBy(r => r.Name)
                    .ToListAsync();
                List<Appetizer> appetizers = await _db.Appetizer.Where(s => s.Name.Contains(SearchRecipe))
                    .OrderBy(r => r.Name).ToListAsync();
                List<Meat> meats = await _db.Meat.Where(s => s.Name.Contains(SearchRecipe)).OrderBy(r => r.Name)
                    .ToListAsync();
                List<Poultry> poultry = await _db.Poultry.Where(s => s.Name.Contains(SearchRecipe)).OrderBy(r => r.Name)
                    .ToListAsync();
                List<Seafood> seafoods = await _db.Seafood.Where(s => s.Name.Contains(SearchRecipe))
                    .OrderBy(r => r.Name).ToListAsync();
                List<Vegetable> vegetables = await _db.Vegetable.Where(s => s.Name.Contains(SearchRecipe))
                    .OrderBy(r => r.Name).ToListAsync();
                List<Side> sides = await _db.Side.Where(s => s.Name.Contains(SearchRecipe)).OrderBy(r => r.Name)
                    .ToListAsync();
                List<Dessert> desserts = await _db.Dessert.Where(s => s.Name.Contains(SearchRecipe))
                    .OrderBy(r => r.Name).ToListAsync();
                List<Breakfast> breakfasts = await _db.Breakfast.Where(s => s.Name.Contains(SearchRecipe))
                    .OrderBy(r => r.Name).ToListAsync();
                List<Misc> misc = await _db.Misc.Where(s => s.Name.Contains(SearchRecipe)).OrderBy(r => r.Name)
                    .ToListAsync();

                SearchRecipes =
                [
                    /*.. customRecipes,*/ .. salads, .. soups, .. appetizers, .. meats, .. poultry, .. seafoods,
                    .. vegetables, .. sides, .. desserts, .. breakfasts, .. misc
                ];
            }

            return Page();
        }
    }
}