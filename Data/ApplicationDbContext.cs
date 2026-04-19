using CookbookDatabase.Model;
using Microsoft.EntityFrameworkCore;

namespace CookbookDatabase.Data;

public class ApplicationDbContext :  DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<CustomRecipe> CustomRecipes { get; set; }
    
    public DbSet<Salad> Salad { get; set; }
    public DbSet<Soup> Soup { get; set; }
    public DbSet<Appetizer> Appetizer { get; set; }
    public DbSet<Meat> Meat { get; set; }
    public DbSet<Poultry> Poultry { get; set; }
    public DbSet<Seafood> Seafood { get; set; }
    public DbSet<Vegetable> Vegetable { get; set; }
    public DbSet<Side> Side { get; set; }
    public DbSet<Dessert> Dessert { get; set; }
    public DbSet<Breakfast> Breakfast { get; set; }
    public DbSet<Misc> Misc { get; set; }
}