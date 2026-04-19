using CookbookDatabase.Data;
using CookbookDatabase.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CookbookDatabase.Pages.Recipes
{
    [BindProperties]
    public class AddRecipeModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public SingleFileUpload FileUpload { get; set; }

        public string Type { get; set; }

        public AddRecipeModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public void OnGet(string type)
        {
            Type = char.ToUpper(type[0]) + type[1..].ToLower();
        }

        public async Task<IActionResult> OnPost(string type)
        {
            Type = char.ToUpper(type[0]) + type[1..].ToLower();

            ModelState.Remove($"{Type}.Image");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (ModelState.IsValid)
            {
                using MemoryStream memoryStream = new();

                await FileUpload.FormFile.CopyToAsync(memoryStream);

                bool recipeExists = false;

                switch (type.ToLower())
                {
                    case "salad":
                        recipeExists = await _db.Salad.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "soup":
                        recipeExists = await _db.Soup.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "appetizer":
                        recipeExists = await _db.Appetizer.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "meat":
                        recipeExists = await _db.Meat.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "poultry":
                        recipeExists = await _db.Poultry.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "seafood":
                        recipeExists = await _db.Seafood.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "vegetable":
                        recipeExists = await _db.Vegetable.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "side":
                        recipeExists = await _db.Side.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "dessert":
                        recipeExists = await _db.Dessert.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "breakfast":
                        recipeExists = await _db.Breakfast.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    case "misc":
                        recipeExists = await _db.Misc.AnyAsync(s => s.Name == FileUpload.RecipeName);
                        break;
                    default:
                        break;
                }

                if (recipeExists)
                {
                    ModelState.AddModelError(string.Empty,
                        $"A {Type} Recipe With the Name '{FileUpload.RecipeName}' Already Exists");

                    return Page();
                }
                else
                {
                    switch (type.ToLower())
                    {
                        case "salad":
                            await AddRecipeAsync<Salad>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "soup":
                            await AddRecipeAsync<Soup>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "appetizer":
                            await AddRecipeAsync<Appetizer>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "meat":
                            await AddRecipeAsync<Meat>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "poultry":
                            await AddRecipeAsync<Poultry>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "seafood":
                            await AddRecipeAsync<Seafood>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "vegetable":
                            await AddRecipeAsync<Vegetable>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "side":
                            await AddRecipeAsync<Side>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "dessert":
                            await AddRecipeAsync<Dessert>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "breakfast":
                            await AddRecipeAsync<Breakfast>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        case "misc":
                            await AddRecipeAsync<Misc>(FileUpload.RecipeName, memoryStream.ToArray());
                            break;
                        default:
                            break;
                    }
                }
            }

            return RedirectToPage($"/Recipes/RecipeList", new { type = Type.ToLower() });
        }

        private async Task AddRecipeAsync<R>(string recipeName, byte[] image) where R : Recipe, new()
        {
            R recipe = new()
            {
                Name = recipeName,
                Image = image
            };

            _db.Set<R>().Add(recipe);

            await _db.SaveChangesAsync();
        }
    }
}