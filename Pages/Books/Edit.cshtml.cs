using Bota_Samuel_Lab2.Data;
using Bota_Samuel_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bota_Samuel_Lab2.Pages.Books
{
    [Authorize(Roles = "Admin")]
    public class EditModel : BookCategoriesPageModel
    {
        private readonly Bota_Samuel_Lab2.Data.Bota_Samuel_Lab2Context _context;

        public EditModel(Bota_Samuel_Lab2.Data.Bota_Samuel_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }

            PopulateAssignedCategoryData(_context, Book);

            var authorsList = _context.Authors
                .Select(a => new { a.ID, a.FullName })
                .ToList();
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            ViewData["AuthorsID"] = new SelectList(authorsList, "ID", "FullName");
            
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            if (!ModelState.IsValid)
            {
                var book = new Book();
                book.BookCategories = new List<BookCategory>();
                PopulateAssignedCategoryData(_context, book);

                var authorsList = _context.Authors
                    .Select(a => new { a.ID, a.FullName })
                    .ToList();
                ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
                ViewData["AuthorsID"] = new SelectList(authorsList, "ID", "FullName");
                
                return Page();
            }

            // Load the book with its current categories
            var bookToUpdate = await _context.Book
                .Include(b => b.BookCategories)
                .FirstOrDefaultAsync(b => b.ID == Book.ID);

            if (bookToUpdate == null)
            {
                return NotFound();
            }

            // Update book properties
            bookToUpdate.Title = Book.Title;
            bookToUpdate.AuthorsID = Book.AuthorsID;
            bookToUpdate.Price = Book.Price;
            bookToUpdate.PublisherID = Book.PublisherID;
            bookToUpdate.PublishingDate = Book.PublishingDate;

            // Clear existing categories
            bookToUpdate.BookCategories.Clear();

            // Add selected categories
            if (selectedCategories != null && selectedCategories.Length > 0)
            {
                foreach (var catId in selectedCategories)
                {
                    if (int.TryParse(catId, out int categoryId))
                    {
                        bookToUpdate.BookCategories.Add(new BookCategory
                        {
                            BookID = bookToUpdate.ID,
                            CategoryID = categoryId
                        });
                    }
                }
            }

            _context.Update(bookToUpdate);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(Book.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool BookExists(int id)
        {
            return _context.Book.Any(e => e.ID == id);
        }
    }
}
