using BookStore.Interfaces;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookStore.Pages.Admin.Books
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(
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

        public async Task OnGetAsync()
        {
            await LoadCategories();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadCategories();

            if (!ModelState.IsValid)
                return Page();

            if (ImageFile != null && ImageFile.Length > 0)
            {
                string uploadFolder = Path.Combine(_environment.WebRootPath, "images", "books");

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);

                string filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                Book.ImageUrl = "/images/books/" + fileName;
            }

            await _bookService.AddAsync(Book);

            TempData["Success"] = "Book added successfully.";

            return RedirectToPage("Index");
        }

        private async Task LoadCategories()
        {
            var categories = await _categoryService.GetAllAsync();

            CategoryList = new SelectList(categories, "Id", "Name");
        }
    }
}