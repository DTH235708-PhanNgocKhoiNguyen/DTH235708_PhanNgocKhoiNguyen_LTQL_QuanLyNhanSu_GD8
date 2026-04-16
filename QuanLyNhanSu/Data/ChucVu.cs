using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class ChucVu
    {
        [Key]
        public int MaCV { get; set; }

        [Required]
        [StringLength(100)]
        public string TenCV { get; set; }

        public virtual ICollection<NhanVien> NhanViens { get; set; }
        public int? MaPB { get; set; }
        [ForeignKey("MaPB")]
        public virtual PhongBan PhongBan { get; set; }
    }
}
