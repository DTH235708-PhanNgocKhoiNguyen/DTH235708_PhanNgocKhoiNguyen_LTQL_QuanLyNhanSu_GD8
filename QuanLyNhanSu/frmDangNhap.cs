using QuanLyNhanSu.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhanSu
{

    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        // Biến static để lưu quyền hạn, có thể gọi ở bất cứ đâu trong phần mềm
        public static string Quyen = "";

        

        private void VaoHeThong()
        {
            this.Hide(); // Ẩn form đăng nhập

            frmQuanLyNhanVien main = new frmQuanLyNhanVien();

            // ShowDialog sẽ dừng code tại đây cho đến khi main đóng lại
            main.ShowDialog();

            // Khi main đóng (do bấm Đăng xuất), code sẽ chạy tiếp xuống đây:
            if (Quyen == "") // Nếu vừa bấm đăng xuất (quyền đã bị reset)
            {
                txtMatKhau.Clear(); // Xóa mật khẩu cũ
                this.Show();        // Hiện lại form đăng nhập
            }
            else
            {
                this.Close();       // Nếu đóng form chính bằng nút X (thoát hẳn)
            }
        }

        private void frmQuanLyNhanVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Nếu không phải là hành động đăng xuất (quyền vẫn còn giá trị)
            // thì tắt toàn bộ ứng dụng
            if (frmDangNhap.Quyen != "")
            {
                Application.Exit();
            }
        }

        private void btnDangNhap_Click_1(object sender, EventArgs e)
        {
            string tk = txtTaiKhoan.Text.Trim();
            string mk = txtMatKhau.Text.Trim();

            // Kiểm tra tài khoản Admin
            if (tk == "admin" && mk == "123")
            {
                Quyen = "Admin";
                VaoHeThong();
            }
            // Kiểm tra tài khoản User
            else if (tk == "user" && mk == "321")
            {
                Quyen = "User";
                VaoHeThong();
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
