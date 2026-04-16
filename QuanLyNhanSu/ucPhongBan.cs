using Microsoft.Data.SqlClient;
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
    public partial class ucPhongBan : UserControl
    {
        string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

        public ucPhongBan()
        {
            InitializeComponent();
        }

        private void ucPhongBan_Load(object sender, EventArgs e)
        {
            if (frmDangNhap.Quyen == "User")
            {
                // User chỉ được giữ lại nút Chấm công và Trang chủ (nếu có)
                btnSua.Enabled = false;   // Không cho Sửa
                btnThem.Enabled = false; // Không cho Thêmm
                btnXoa.Enabled = false; // Không cho Xóa

            }
            // Load dữ liệu từ SQL lên Grid
            LoadData();

            // Đồng thời load danh sách cố định vào ComboBox 
            
            string[] danhSachPhong =
              {
                    "Ban Giám Đốc",
                    "Phòng Phát triển Phần mềm (Software Development)",
                    "Phòng Đảm bảo Chất lượng (QA/QC)",
                    "Phòng Quản trị Hệ thống & Hạ tầng (System Admin)",
                    "Phòng An ninh mạng (Cyber Security)",
                    "Phòng Phân tích Dữ liệu (Data Science)",
                    "Phòng Giải pháp Cloud & DevOps",
                    "Phòng Thiết kế Giao diện (UI/UX Design)",
                    "Phòng Hỗ trợ Kỹ thuật (IT Helpdesk)",
                    "Phòng Kinh doanh & Marketing"
             };

            cboTenPB.Items.AddRange(danhSachPhong);
        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Câu lệnh SQL lấy thêm cột MoTa từ bảng PhongBans
                    string query = @"SELECT pb.MaPB, pb.TenPB, pb.MoTa,
                             ISNULL(STRING_AGG(nv.HoTen, ', '), N'Chưa có NV') AS HoTenNV 
                             FROM PhongBans pb 
                             LEFT JOIN NhanViens nv ON pb.MaPB = nv.MaPB 
                             GROUP BY pb.MaPB, pb.TenPB, pb.MoTa"; // Phải thêm pb.MoTa vào GROUP BY

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    System.Data.DataTable dt = new System.Data.DataTable();
                    da.Fill(dt);
                    dgvPhongBan.DataSource = dt;

                    // Thiết lập tiêu đề cột tiếng Việt
                    dgvPhongBan.Columns["MaPB"].HeaderText = "Mã PB";
                    dgvPhongBan.Columns["TenPB"].HeaderText = "Tên phòng ban";
                    dgvPhongBan.Columns["MoTa"].HeaderText = "Mô tả nhiệm vụ"; // Tiêu đề cho cột mới
                    dgvPhongBan.Columns["HoTenNV"].HeaderText = "Danh sách nhân viên";

                    // Cấu hình hiển thị cho đẹp
                    dgvPhongBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Tùy chỉnh độ rộng riêng cho cột Mô tả nếu nó quá dài
                    dgvPhongBan.Columns["MoTa"].FillWeight = 150;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra: Nếu không chọn/nhập Tên phòng ban thì không cho thêm
            if (string.IsNullOrWhiteSpace(cboTenPB.Text))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn Tên phòng ban!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTenPB.Focus(); // Đưa con trỏ chuột vào ô này để người dùng nhập ngay
                return;
            }


            // 2. Kiểm tra: Nếu không nhập Mô tả thì không cho thêm (Nếu bạn muốn bắt buộc)
            if (string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                MessageBox.Show("Vui lòng nhập mô tả ngắn cho phòng ban!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMoTa.Focus();
                return;
            }

            string tenPhongMoi = cboTenPB.Text.Trim();  
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // 2. KIỂM TRA TRÙNG: Truy vấn xem tên phòng này đã tồn tại chưa
                    string checkSql = "SELECT COUNT(*) FROM PhongBans WHERE TenPB = @TenPB";
                    SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@TenPB", tenPhongMoi);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Phòng ban '" + tenPhongMoi + "' đã tồn tại trong hệ thống!", "Lỗi trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // Dừng lại, không thực hiện INSERT nữa
                    }

                    string sql = "INSERT INTO PhongBans (TenPB, MoTa) VALUES (@TenPB, @MoTa)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@TenPB", cboTenPB.Text);
                    cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text); // Lấy từ textbox MoTa
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm phòng ban thành công!");
                    LoadData(); // Gọi lại hàm load dữ liệu lên Grid
                    btnLamMoi_Click(null, null);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPB.Text)) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phòng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM PhongBans WHERE MaPB = @MaPB";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaPB", txtMaPB.Text);

                        cmd.ExecuteNonQuery();
                        LoadData(); // Gọi lại hàm load dữ liệu lên Grid
                        btnLamMoi_Click(null, null); // Xóa trắng form
                    }
                }
                catch (Exception ex) { MessageBox.Show("Không thể xóa vì có nhân viên thuộc phòng này!"); }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn phòng ban nào chưa (txtMaPB phải có số)
            if (string.IsNullOrEmpty(txtMaPB.Text))
            {
                MessageBox.Show("Vui lòng chọn phòng ban cần sửa từ danh sách bên dưới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra tên phòng ban không được để trống
            if (string.IsNullOrEmpty(cboTenPB.Text))
            {
                MessageBox.Show("Tên phòng ban không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE PhongBans SET TenPB = @TenPB, MoTa = @MoTa WHERE MaPB = @MaPB";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@TenPB", cboTenPB.Text);
                    cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text); // Cập nhật mô tả mới
                    cmd.Parameters.AddWithValue("@MaPB", txtMaPB.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật thành công!");
                    LoadData(); // Gọi lại hàm load dữ liệu lên Grid
                    btnLamMoi_Click(null, null);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaPB.Clear();
            cboTenPB.Text = "";
            cboTenPB.SelectedIndex = -1;
            txtHoTenNV.Clear();
            txtMoTa.Clear();
        }

        private void dgvPhongBan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem người dùng có click vào dòng dữ liệu không (tránh click vào tiêu đề)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhongBan.Rows[e.RowIndex];

                // Đổ dữ liệu vào các Control tương ứng theo tên bạn đã đặt
                txtMaPB.Text = row.Cells["MaPB"].Value.ToString();
                cboTenPB.Text = row.Cells["TenPB"].Value.ToString();
                txtHoTenNV.Text = row.Cells["HoTenNV"].Value.ToString();
                if (row.Cells["MoTa"].Value != null)
                {
                    txtMoTa.Text = row.Cells["MoTa"].Value.ToString();
                }
            }
        }
    }
}
