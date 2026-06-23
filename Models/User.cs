using System.ComponentModel.DataAnnotations;

namespace QLSach.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc")]
        [StringLength(50)]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [StringLength(255)]
        public string PasswordHash { get; set; } = null!;

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "User"; // Giá trị mặc định

        [StringLength(100)]
        public string? FullName { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;
    }
}