using System.ComponentModel.DataAnnotations;

namespace QLSach.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên thể loại là bắt buộc")]
        [StringLength(100)]
        public string Name { get; set; } = null!; 

        public string? Description { get; set; }

        public virtual ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
    }
}