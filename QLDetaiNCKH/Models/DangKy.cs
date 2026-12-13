using System.ComponentModel.DataAnnotations;

namespace QLDeTaiNCKH.Models
{
    public class DotDangKy
    {
        [Key]
        public int MaDot { get; set; }

        [Required]
        public string TenDot { get; set; } = string.Empty;

        public string? NamHoc { get; set; }
        public DateTime? NgayMo { get; set; }
        public DateTime? NgayDong { get; set; }
        public string? CapDeTai { get; set; }

        public virtual ICollection<DeTai>? DeTais { get; set; }
    }
}