using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class HopDong
    {
        [Key]
        public int MaHD { get; set; }

        public int MaNV { get; set; }
        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }

        [StringLength(100)]
        public string LoaiHD { get; set; }
        public DateTime NgayKy { get; set; }
        public DateTime? NgayHetHan { get; set; }
    }
}
