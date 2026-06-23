using System.ComponentModel.DataAnnotations;

namespace QLSach.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên tác giả là bắt buộc")]
        public string Name { get; set; } = null!;

        public int? BirthYear { get; set; }

        public string? Nationality { get; set; }

        public string? Biography { get; set; }

        public virtual ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }
}