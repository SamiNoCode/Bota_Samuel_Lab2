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
    public class DetailsModel : PageModel
    {
        private readonly Bota_Samuel_Lab2.Data.Bota_Samuel_Lab2Context _context;
        private readonly ILogger<DetailsModel> _logger;

        public DetailsModel(Bota_Samuel_Lab2.Data.Bota_Samuel_Lab2Context context, ILogger<DetailsModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Author)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
                _logger.LogInformation("Details: Book ID={BookId}: Author present={HasAuthor}, AuthorName='{AuthorName}'",
                    Book.ID, Book.Author != null, Book.AuthorName ?? string.Empty);
            }
            return Page();
        }
    }
}
