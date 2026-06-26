using BookStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<BookStore.Models.ApplicationUser> _userManager;

    public IndexModel(
        ApplicationDbContext context,
        UserManager<BookStore.Models.ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public int TotalBooks { get; set; }

    public int TotalCategories { get; set; }

    public int TotalOrders { get; set; }

    public int TotalUsers { get; set; }

    public decimal TotalRevenue { get; set; }

    public async Task OnGetAsync()
    {
        TotalBooks = await _context.Books.CountAsync();

        TotalCategories = await _context.Categories.CountAsync();

        TotalOrders = await _context.Orders.CountAsync();

        TotalUsers = _userManager.Users.Count();

        TotalRevenue = await _context.Orders.SumAsync(x => (decimal?)x.TotalAmount) ?? 0;
    }
}