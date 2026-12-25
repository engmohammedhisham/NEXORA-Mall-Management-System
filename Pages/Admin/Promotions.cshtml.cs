using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Mall_Mangement_System.Pages.Admin;
[Authorize(Roles = "Mall Administrator")]
public class PromotionsModel : PageModel
{
    private readonly MallDatabase _database;

    public PromotionsModel(MallDatabase database)
    {
        _database = database;
    }

    public List<PromotionItem> Promotions { get; private set; } = new();

    public void OnGet()
    {
        Promotions = _database.GetPromotions();
    }
}
