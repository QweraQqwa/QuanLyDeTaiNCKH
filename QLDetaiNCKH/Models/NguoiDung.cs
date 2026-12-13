using System.ComponentModel.DataAnnotations;

namespace QLDeTaiNCKH.Models
{
    public class NguoiDung
    {
        [Key]
        public int MaND { get; set; }

        [Required]
        public string HoTen { get; set; } = string.Empty;

        public string? HocHam { get; set; }
        public string? HocVi { get; set; }
        public string? Khoa { get; set; }
        public string? Email { get; set; }

        [Required]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required]
        public string MatKhauHash { get; set; } = string.Empty;

        [Required]
        public string VaiTro { get; set; } = string.Empty; // Admin, GiangVien, SinhVien

        // Navigation properties
        public virtual ICollection<ThanhVienDeTai>? ThanhVienDeTais { get; set; }
        public virtual ICollection<DanhGia>? DanhGias { get; set; }
    }
}