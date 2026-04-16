using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class BangLuong
    {
        [Key]
        public int MaLuong { get; set; }

        public int MaNV { get; set; }
        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }

        public decimal LuongCoBan { get; set; }
        public decimal PhuCap { get; set; }
        public decimal KhauTru { get; set; }

        [StringLength(7)]
        public string ThangNam { get; set; } // MM/yyyy
    }
}
