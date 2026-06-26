using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace BookStore.Pages
{
    public class CheckoutModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<CartItem> CartItems { get; set; } = new();

        public decimal GrandTotal { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            CartItems = GetCart();

            if (!CartItems.Any())
                return RedirectToPage("/Cart");

            GrandTotal = CartItems.Sum(x => x.Total);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            CartItems = GetCart();

            if (!CartItems.Any())
                return RedirectToPage("/Cart");

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToPage("/Account/Login");

            var order = new Order
            {
                UserId = user.Id,
                OrderDate = DateTime.Now,
                TotalAmount = CartItems.Sum(x => x.Total),
                Status = "Pending",
                PaymentStatus = "Pending"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in CartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    BookId = item.BookId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("Cart");

            return RedirectToPage("/Payment", new { orderId = order.Id });
        }

        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session.GetString("Cart");

            if (string.IsNullOrEmpty(cart))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(cart)!;
        }
    }
}