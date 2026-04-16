using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace QuanLyNhanSu.Data
{
    public class NhanSuDbContext : DbContext
    {
        // Bạn có thể truyền Connection String vào đâ

        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<PhongBan> PhongBans { get; set; }
        public DbSet<ChucVu> ChucVus { get; set; }
        public DbSet<HopDong> HopDongs { get; set; }
        public DbSet<ChamCong> ChamCongs { get; set; }
        public DbSet<BangLuong> BangLuongs { get; set; }
        public DbSet<KhenThuongKyLuat> KhenThuongKyLuats { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Sử dụng đúng tên Server SQLEXPRESS của bạn
                optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True");
            }
        }
    }   
    }

