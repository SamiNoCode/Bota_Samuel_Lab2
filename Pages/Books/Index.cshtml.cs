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

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .ToListAsync();

           
        }
    }
}
