using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages.Orders
{
	[Authorize]
	public class IndexModel : PageModel
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public IndexModel(
			ApplicationDbContext context,
			UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public List<Order> Orders { get; set; } = new();

		public async Task OnGetAsync()
		{
			var user = await _userManager.GetUserAsync(User);

			Orders = await _context.Orders
				.Where(o => o.UserId == user!.Id)
				.OrderByDescending(o => o.OrderDate)
				.ToListAsync();
		}
	}
}