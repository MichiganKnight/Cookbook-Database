using CookbookDatabase.Data;
using CookbookDatabase.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CookbookDatabase.Pages.Recipes;

public class RecipeListModel : PageModel
{
    private readonly ApplicationDbContext _db;
    
    public List<Recipe> Recipes { get; set; }
    public string Type { get; set; }

    public RecipeListModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task OnGetAsync(string type)
    {
        Type = char.ToUpper(type[0]) + type[1..].ToLower();

        switch (type.ToLower())
        {
            case "salad":
                Recipes = await _db.Salad.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "soup":
                Recipes = await _db.Soup.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "appetizer":
                Recipes = await _db.Appetizer.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "meat":
                Recipes = await _db.Meat.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "poultry":
                Recipes = await _db.Poultry.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "seafood":
                Recipes = await _db.Seafood.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "vegetable":
                Recipes = await _db.Vegetable.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "side":
                Recipes = await _db.Side.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "dessert":
                Recipes = await _db.Dessert.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "breakfast":
                Recipes = await _db.Breakfast.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            case "misc":
                Recipes = await _db.Misc.Cast<Recipe>().OrderBy(r => r.Name).ToListAsync();
                break;
            default:
                break;
        }
    }

    public IActionResult OnPost(string recipeType, string recipeName, string recipeId, string action)
    {
        if (action == "Back")
        {
            return RedirectToPage("/Index");
        }
        
        if (!string.IsNullOrEmpty(recipeType))
        {
            TempData["RecipeType"] = recipeType;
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