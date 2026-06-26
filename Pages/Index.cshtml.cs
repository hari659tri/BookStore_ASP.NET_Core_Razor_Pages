using BookStore.Interfaces;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookStore.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IBookService _bookService;

        public IndexModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public List<Book> Books { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        public async Task OnGetAsync()
        {
            Books = await _bookService.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                Books = Books
                    .Where(b =>
                        b.Title.Contains(Search, StringComparison.OrdinalIgnoreCase) ||
                        b.Author.Contains(Search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }
    }
}