using CookbookDatabase.Data;
using CookbookDatabase.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookbookDatabase.Pages.Recipes
{
    [BindProperties]
    public class DeleteRecipeModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public string Type { get; set; }

        public DeleteRecipeModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            Type = TempData["RecipeType"].ToString();
        }

        public async Task<IActionResult> OnPost(string recipeType, string action)
        {
            if (!string.IsNullOrEmpty(recipeType))
            {
                TempData["RecipeType"] = recipeType;
            }

            if (action == "Delete")
            {
                if (TempData["RecipeId"] == null)
                {
                    return Page();
                }

                int recipeId = Convert.ToInt32(TempData["RecipeId"]);
                Recipe recipe = await GetRecipeAsync(recipeType, recipeId);

                if (recipe != null)
                {
                    _db.Remove(recipe);
                    await _db.SaveChangesAsync();
                    return RedirectToPage("RecipeList", new { Type = TempData["RecipeType"] });
                }
            }
            else if (action == "Back")
            {
                return RedirectToPage("RecipeList", new { Type = TempData["RecipeType"] });
            }
            
            return Page();
        }

        private async Task<Recipe> GetRecipeAsync(string recipeType, int recipeId)
        {
            switch (recipeType)
            {
                case "Salad":
                    return await _db.Salad.FindAsync(recipeId);
                case "Soup":
                    return await _db.Soup.FindAsync(recipeId);
                case "Appetizer":
                    return await _db.Appetizer.FindAsync(recipeId); 
                case "Meat":
                    return await _db.Meat.FindAsync(recipeId);
                case "Poultry":
                    return await _db.Poultry.FindAsync(recipeId);
                case "Seafood":
                    return await _db.Seafood.FindAsync(recipeId);
                case "Vegetable":
                    return await _db.Vegetable.FindAsync(recipeId);
                case "Side":
                    return await _db.Side.FindAsync(recipeId);
                case "Dessert":
                    return await _db.Dessert.FindAsync(recipeId);
                case "Breakfast":
                    return await _db.Breakfast.FindAsync(recipeId);
                case "Misc":
                    return await _db.Misc.FindAsync(recipeId);
                default:
                    return null;
            }
        }
    }
}