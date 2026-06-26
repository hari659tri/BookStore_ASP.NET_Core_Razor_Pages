using BookStore.Interfaces;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace BookStore.Pages
{
    public class CartModel : PageModel
    {
        private readonly IBookService _bookService;

        public CartModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public List<CartItem> CartItems { get; set; } = new();

        public decimal GrandTotal => CartItems.Sum(x => x.Total);

        public async Task<IActionResult> OnGetAsync(int? id, int quantity = 1)
        {
            CartItems = GetCart();

            if (id.HasValue)
            {
                var book = await _bookService.GetByIdAsync(id.Value);

                if (book != null)
                {
                    var item = CartItems.FirstOrDefault(x => x.BookId == book.Id);

                    if (item == null)
                    {
                        CartItems.Add(new CartItem
                        {
                            BookId = book.Id,
                            Title = book.Title,
                            Price = book.Price,
                            Quantity = quantity,
                            ImageUrl = book.ImageUrl
                        });
                    }
                    else
                    {
                        item.Quantity += quantity;
                    }

                    SaveCart();
                }
            }

            return Page();
        }

        public IActionResult OnPostIncrease(int id)
        {
            CartItems = GetCart();

            var item = CartItems.FirstOrDefault(x => x.BookId == id);

            if (item != null)
                item.Quantity++;

            SaveCart();

            return RedirectToPage();
        }

        public IActionResult OnPostDecrease(int id)
        {
            CartItems = GetCart();

            var item = CartItems.FirstOrDefault(x => x.BookId == id);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                    CartItems.Remove(item);
            }

            SaveCart();

            return RedirectToPage();
        }

        public IActionResult OnPostRemove(int id)
        {
            CartItems = GetCart();

            var item = CartItems.FirstOrDefault(x => x.BookId == id);

            if (item != null)
                CartItems.Remove(item);

            SaveCart();

            return RedirectToPage();
        }

        public IActionResult OnPostClear()
        {
            HttpContext.Session.Remove("Cart");

            return RedirectToPage();
        }

        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session.GetString("Cart");

            if (string.IsNullOrEmpty(cart))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(cart)!;
        }

        private void SaveCart()
        {
            HttpContext.Session.SetString("Cart",
                JsonSerializer.Serialize(CartItems));
        }
    }
}