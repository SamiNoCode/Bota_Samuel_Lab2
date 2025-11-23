using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bota_Samuel_Lab2.Models
{
    public class Book
    {
        [StringLength(150, MinimumLength = 3)]
        public int ID { get; set; }
        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Column(TypeName = "decimal(6, 2)")]
        [Range(0.01, 500)]

        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        public int? AuthorsID { get; set; }

        [ForeignKey("AuthorsID")]

        public Author? Author { get; set; }


        public string AuthorName => Author is null ? string.Empty : $"{Author.FirstName} {Author.LastName}";

        public int? PublisherID { get; set; }
        public Publisher? Publisher { get; set; }
        public ICollection<BookCategory>? BookCategories { get; set; }
        public ICollection<Borrowing>? Borrowings { get; set; }
    }
}
