using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Bota_Samuel_Lab2.Data;
using Bota_Samuel_Lab2.Models;

namespace Bota_Samuel_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Bota_Samuel_Lab2.Data.Bota_Samuel_Lab2Context _context;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(Bota_Samuel_Lab2.Data.Bota_Samuel_Lab2Context context, ILogger<IndexModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IList<Book> Book { get; set; } = default!;
        public ClasBookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            BookD = new ClasBookData();

            BookD.Books = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();

            // Keep for backward compatibility
            Book = BookD.Books.ToList();

            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value)
                    .FirstOrDefault();
                
                if (book != null)
                {
                    BookD.Categories = book.BookCategories?.Select(s => s.Category);
                }
            }

            // Debug logging
            _logger.LogInformation("Total books loaded: {BookCount}", BookD.Books.Count());
            foreach (var bookItem in BookD.Books)
            {
                _logger.LogInformation("Book ID={BookId}, Title={Title}, Categories count={CategoriesCount}",
                    bookItem.ID, bookItem.Title, bookItem.BookCategories?.Count ?? 0);
                if (bookItem.BookCategories != null)
                {
                    foreach (var bc in bookItem.BookCategories)
                    {
                        _logger.LogInformation("  - Category ID={CategoryId}, Name={CategoryName}",
                            bc.CategoryID, bc.Category?.CategoryName ?? "NULL");
                    }
                }
            }
        }
    }
}
