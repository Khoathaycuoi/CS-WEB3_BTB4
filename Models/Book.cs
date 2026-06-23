using System.ComponentModel.DataAnnotations;

namespace QLSach.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sách là bắt buộc")]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Giá sách là bắt buộc")]
        public decimal Price { get; set; }

        public int? PublishedYear { get; set; }

        public int? Pages { get; set; }

        public string? Language { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
        public virtual ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }
}