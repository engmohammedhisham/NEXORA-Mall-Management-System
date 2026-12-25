using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Mall_Mangement_System.Pages.Admin;

[Authorize(Roles = "Mall Administrator")]
public class RetailModel : PageModel
{
    private readonly MallDatabase _database;

    public RetailModel(MallDatabase database)
    {
        _database = database;
    }

    public List<ProductItem> Products { get; private set; } = new();

    public void OnGet()
    {
        Products = _database.GetProducts();
    }
}