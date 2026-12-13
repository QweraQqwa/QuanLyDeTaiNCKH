using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLDeTaiNCKH.Models
{
    public class DeTai
    {
        [Key]
        public int MaDT { get; set; }

        [Required(ErrorMessage = "Tên đề tài không được để trống")]
        public string TenDT { get; set; } = string.Empty;

        public int? MaLV { get; set; }
        [ForeignKey("MaLV")]
        public virtual LinhVuc? LinhVuc { get; set; }

        public int? MaDot { get; set; }
        [ForeignKey("MaDot")]
        public virtual DotDangKy? DotDangKy { get; set; }

        public string? ChuNhiem { get; set; }
        public string? Khoa { get; set; }
        public string? MucTieu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? KinhPhi { get; set; }

        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }

        public TrangThaiDeTai TrangThai { get; set; } = TrangThaiDeTai.DangKy;

        public virtual ICollection<ThanhVienDeTai>? ThanhVienDeTais { get; set; }
        public virtual ICollection<DanhGia>? DanhGias { get; set; }
    }
}