using BookStore.Interfaces;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookStore.Pages
{
    public class BookDetailsModel : PageModel
    {
        private readonly IBookService _bookService;

        public BookDetailsModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public Book Book { get; set; } = new();

        [BindProperty]
        public int Quantity { get; set; } = 1;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var book = await _bookService.GetByIdAsync(id);

            if (book == null)
                return NotFound();

            Book = book;

            return Page();
        }

        public IActionResult OnPost(int id, int quantity)
        {
            return RedirectToPage("/Cart",
                new
                {
                    id = id,
                    quantity = quantity
                });
        }
    }
}