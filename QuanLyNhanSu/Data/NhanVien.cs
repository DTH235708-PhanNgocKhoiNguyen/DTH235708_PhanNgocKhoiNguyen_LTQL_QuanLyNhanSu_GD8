using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class NhanVien
    {
        [Key]
        public int MaNV { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        public DateTime? NgaySinh { get; set; }

        [StringLength(10)]
        public string? GioiTinh { get; set; } // Đã thêm ?

        [StringLength(255)]
        public string? DiaChi { get; set; }

        public string? SoDienThoai { get; set; }

        public string? Email { get; set; }

        public string? CCCD { get; set; }

        public decimal ? LuongCoBan { get; set; } = null;

        // Lưu ý: Có dấu "?" vì trong SQL ta cho phép NULL
        public DateTime? NgayVaoLam { get; set; }

        // Dùng kiểu bool? (nullable boolean) tương đương với kiểu BIT cho phép NULL trong SQL
        public string? TrangThaiLamViec { get; set; }

        // Khóa ngoại tới Phòng Ban
        public int? MaPB { get; set; }

        [ForeignKey("MaPB")]
        public virtual PhongBan? PhongBan { get; set; }

        // Khóa ngoại tới Chức Vụ
        public int? MaCV { get; set; }

        [ForeignKey("MaCV")]
        public virtual ChucVu? ChucVu { get; set; } // Đã thêm ?

        // Mảng byte lưu ảnh cũng cần cho phép Null
        public byte[]? HinhAnh { get; set; } // Đã thêm ?

        public virtual ICollection<HopDong>? HopDongs { get; set; }
        public virtual ICollection<ChamCong>? ChamCongs { get; set; }
        public virtual ICollection<BangLuong>? BangLuongs { get; set; }
        public virtual ICollection<KhenThuongKyLuat>? KhenThuongKyLuats { get; set; }
    }
}
