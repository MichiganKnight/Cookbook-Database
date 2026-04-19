using CookbookDatabase.Data;
using CookbookDatabase.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CookbookDatabase.Pages.CustomRecipes
{
    public class RecipeListModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        
        public List<CustomRecipe> CustomRecipes { get; set; }

        public RecipeListModel(ApplicationDbContext db)
        {
            _db = db;
        }
        
        public async Task OnGetAsync()
        {
            CustomRecipes = await _db.CustomRecipes.Cast<CustomRecipe>().OrderBy(r => r.Name).ToListAsync();
        }

        public IActionResult OnPost(string action, string recipeName, string recipeId)
        {
            if (action == "Back")
            {
                return RedirectToPage("/Index");
            }

            if (!string.IsNullOrEmpty(recipeName))
            {
                TempData["RecipeName"] = recipeName;
            }
            
            if (!string.IsNullOrEmpty(recipeId))
            {
                TempData["RecipeId"] = recipeId;
            }
            
            return RedirectToPage("DeleteRecipe");
        }
    }
}