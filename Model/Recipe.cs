using System.ComponentModel.DataAnnotations;

namespace CookbookDatabase.Model
{
    public class Recipe
    {
        [Key] public int Id { get; set; }

        [Required] public string Name { get; set; }

        public byte[] Image { get; set; }
    }

    public class CustomRecipe
    {
        [Key] public int Id { get; set; }

        [Required] public string Name { get; set; }
    }

    /// <summary>
    /// Salad Object
    /// </summary>
    public class Salad : Recipe
    {
    }

    public class Soup : Recipe
    {
    }

    public class Appetizer : Recipe
    {
    }

    public class Meat : Recipe
    {
    }

    public class Poultry : Recipe
    {
    }

    public class Seafood : Recipe
    {
    }

    public class Vegetable : Recipe
    {
    }

    public class Side : Recipe
    {
    }

    public class Dessert : Recipe
    {
    }

    public class Breakfast : Recipe
    {
    }

    public class Misc : Recipe
    {
    }
}