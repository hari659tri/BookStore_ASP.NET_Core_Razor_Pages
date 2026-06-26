using BookStore.Interfaces;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookStore.Pages.Admin.Orders
{
    [Authorize(Roles = "Admin")]
    public class DetailsModel : PageModel
    {
        private readonly IOrderService _orderService;

        public DetailsModel(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [BindProperty]
        public Order Order { get; set; } = new();

        public List<string> StatusList { get; } = new()
        {
            "Pending",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancelled"
        };

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var order = await _orderService.GetByIdAsync(id);

            if (order == null)
                return NotFound();

            Order = order;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _orderService.UpdateAsync(Order);

            TempData["Success"] = "Order status updated successfully.";

            return RedirectToPage("Index");
        }
    }
}