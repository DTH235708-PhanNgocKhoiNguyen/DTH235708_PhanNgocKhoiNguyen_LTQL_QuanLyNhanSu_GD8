using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace QuanLyNhanSu.Data
{
    public class PhongBan
    {
        [Key]
        public int MaPB { get; set; }

        [Required]
        [StringLength(100)]
        public string TenPB { get; set; }

        // Liên kết 1 phòng ban có nhiều nhân viên
        public virtual ICollection<NhanVien> NhanViens { get; set; }
    }
}
