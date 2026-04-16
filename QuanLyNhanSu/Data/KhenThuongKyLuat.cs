
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class KhenThuongKyLuat
    {
        [Key]
        public int MaKTKL { get; set; }

        public int MaNV { get; set; }
        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }

        [StringLength(50)]
        public string Loai { get; set; } // Khen thưởng / Kỷ luật

        public DateTime NgayQuyetDinh { get; set; }
        public string NoiDung { get; set; }
        public decimal SoTien { get; set; }
    }
}
