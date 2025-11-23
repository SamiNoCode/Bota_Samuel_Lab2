using Bota_Samuel_Lab2.Data;
using Bota_Samuel_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bota_Samuel_Lab2.Pages.Books
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : BookCategoriesPageModel
    {
        private readonly Bota_Samuel_Lab2.Data.Bota_Samuel_Lab2Context _context;

        public CreateModel(Bota_Samuel_Lab2.Data.Bota_Samuel_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public IActionResult OnGet()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            
            var authorsList = _context.Authors
                .Select(a => new { a.ID, a.FullName })
                .ToList();
            ViewData["AuthorsID"] = new SelectList(authorsList, "ID", "FullName");
            
            var book = new Book();
            book.BookCategories = new List<BookCategory>();
            PopulateAssignedCategoryData(_context, book);
            
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            if (!ModelState.IsValid)
            {
                ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
                
                var authorsList = _context.Authors
                    .Select(a => new { a.ID, a.FullName })
                    .ToList();
                ViewData["AuthorsID"] = new SelectList(authorsList, "ID", "FullName");
                
                var book = new Book();
                book.BookCategories = new List<BookCategory>();
                PopulateAssignedCategoryData(_context, book);
                
                return Page();
            }

            var newBook = new Book();
            if (selectedCategories != null)
            {
                newBook.BookCategories = new List<BookCategory>();
                foreach (var cat in selectedCategories)
                {
                    var catToAdd = new BookCategory
                    {
                        CategoryID = int.Parse(cat)
                    };
                    newBook.BookCategories.Add(catToAdd);
                }
            }
            
            Book.BookCategories = newBook.BookCategories;
            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
