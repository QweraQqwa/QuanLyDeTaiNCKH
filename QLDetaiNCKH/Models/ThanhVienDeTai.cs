using System.ComponentModel.DataAnnotations.Schema;

namespace QLDeTaiNCKH.Models
{
    public class ThanhVienDeTai
    {
        public int MaDT { get; set; }
        [ForeignKey("MaDT")]
        public virtual DeTai? DeTai { get; set; }

        public int MaNguoiDung { get; set; }
        [ForeignKey("MaNguoiDung")]
        public virtual NguoiDung? NguoiDung { get; set; }

        public string? VaiTroTrongDeTai { get; set; }
    }
}