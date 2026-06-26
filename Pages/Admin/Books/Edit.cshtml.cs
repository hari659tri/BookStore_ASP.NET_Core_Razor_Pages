using BookStore.Interfaces;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookStore.Pages.Admin.Books
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _environment;

        public EditModel(
            IBookService bookService,
            ICategoryService categoryService,
            IWebHostEnvironment environment)
        {
            _bookService = bookService;
            _categoryService = categoryService;
            _environment = environment;
        }

        [BindProperty]
        public Book Book { get; set; } = new();

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public SelectList CategoryList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var book = await _bookService.GetByIdAsync(id);

            if (book == null)
                return NotFound();

            Book = book;

            await LoadCategories();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadCategories();

            if (!ModelState.IsValid)
                return Page();

            if (ImageFile != null && ImageFile.Length > 0)
            {
                string folder = Path.Combine(_environment.WebRootPath, "images", "books");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);

                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                Book.ImageUrl = "/images/books/" + fileName;
            }

            await _bookService.UpdateAsync(Book);

            TempData["Success"] = "Book updated successfully.";

            return RedirectToPage("Index");
        }

        private async Task LoadCategories()
        {
            var categories = await _categoryService.GetAllAsync();
            CategoryList = new SelectList(categories, "Id", "Name");
        }
    }
}