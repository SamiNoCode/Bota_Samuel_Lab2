using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Bota_Samuel_Lab2.Models;

namespace Bota_Samuel_Lab2.Data
{
    public class Bota_Samuel_Lab2Context : DbContext
    {
        public Bota_Samuel_Lab2Context (DbContextOptions<Bota_Samuel_Lab2Context> options)
            : base(options)
        {
        }

        // Keep original name 'Book' because Razor pages scaffolded code references _context.Book
        public DbSet<Bota_Samuel_Lab2.Models.Book> Book { get; set; } = default!;
        // Also provide plural alias to reduce confusion in new code
        public DbSet<Bota_Samuel_Lab2.Models.Book> Books => Book;

        public DbSet<Bota_Samuel_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Bota_Samuel_Lab2.Models.Author> Authors { get; set; } = default!;
        public DbSet<Bota_Samuel_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Member> Member { get; set; } = default!;
        public DbSet<Bota_Samuel_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
