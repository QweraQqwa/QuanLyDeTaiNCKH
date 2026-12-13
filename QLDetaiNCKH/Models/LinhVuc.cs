using System.ComponentModel.DataAnnotations;

namespace QLDeTaiNCKH.Models
{
    public class LinhVuc
    {
        [Key]
        public int MaLV { get; set; }

        [Required(ErrorMessage = "Tên lĩnh vực không được để trống")]
        [StringLength(200)]
        public string TenLV { get; set; } = string.Empty;

        public string? MoTa { get; set; }

       
        public virtual ICollection<DeTai>? DeTais { get; set; }
    }
}