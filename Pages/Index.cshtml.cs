using CookbookDatabase.Data;
using CookbookDatabase.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookbookDatabase.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    
    public IEnumerable<Salad> Salads { get; set; }

    public IndexModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public void OnGet()
    {
        Salads = _db.Salad;
    }
}