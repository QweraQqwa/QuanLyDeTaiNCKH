using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLDeTaiNCKH.Models
{
    public class DanhGia
    {
        [Key]
        public int MaDG { get; set; }

        public int MaDT { get; set; }
        [ForeignKey("MaDT")]
        public virtual DeTai? DeTai { get; set; }

        public int MaThanhVienHD { get; set; }
        [ForeignKey("MaThanhVienHD")]
        public virtual NguoiDung? ThanhVienHoiDong { get; set; }

        public string? Vong { get; set; } // Xét duyệt / Nghiệm thu
        public float? Diem { get; set; }
        public string? NhanXet { get; set; }
    }
}