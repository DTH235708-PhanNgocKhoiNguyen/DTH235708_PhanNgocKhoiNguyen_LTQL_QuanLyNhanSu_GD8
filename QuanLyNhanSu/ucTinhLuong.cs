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
    public partial class ucTinhLuong : UserControl
    {
        string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";
        bool isSelected = false;
        public ucTinhLuong()
        {
            InitializeComponent();
        }

        private void cboMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Nếu chưa chọn gì thì không làm gì cả
            if (cboMaNV.SelectedItem == null || cboMaNV.Text == "")
            {
                txtTenNV.Text = "";
                return;
            }

            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // 1. Truy vấn lấy cả HoTen và LuongCoBan
                    string query = "SELECT HoTen, LuongCoBan FROM NhanViens WHERE MaNV = @MaNV";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Đảm bảo cboMaNV có dữ liệu trước khi ToString()
                        cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);

                        // 2. Sử dụng SqlDataReader để đọc nhiều cột dữ liệu
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read()) // Nếu tìm thấy nhân viên
                            {
                                // Đổ dữ liệu vào các TextBox
                                txtTenNV.Text = dr["HoTen"].ToString();

                                // Kiểm tra null cho lương cơ bản để tránh lỗi
                                if (dr["LuongCoBan"] != DBNull.Value)
                                {
                                    // Định dạng "N0" để hiện số có dấu phân cách (10,000,000)
                                    decimal luong = Convert.ToDecimal(dr["LuongCoBan"]);
                                    txtLuongCoBan.Text = luong.ToString("N0");
                                }
                                else
                                {
                                    txtLuongCoBan.Text = "0";
                                }
                            }
                            else
                            {
                                txtTenNV.Clear();
                                txtLuongCoBan.Clear();
                            }
                        }
                    }
                }
            }



            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải tên nhân viên: " + ex.Message);
            }
            CapNhatNgayCongThucTe();
        }

        private void txtTenNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboMaNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLuongCoBan_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số (IsDigit) và các phím điều khiển như Backspace (IsControl)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Chặn phím lại, không cho in ra màn hình
            }
        }

        private void txtPhuCap_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhuCap_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số (IsDigit) và các phím điều khiển như Backspace (IsControl)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Chặn phím lại, không cho in ra màn hình
            }
        }

        private void txtThuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số (IsDigit) và các phím điều khiển như Backspace (IsControl)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Chặn phím lại, không cho in ra màn hình
            }
        }
        private void TinhSoNgayTangCa()
        {
            // Nếu chưa chọn Mã NV thì bỏ qua
            if (string.IsNullOrEmpty(cboMaNV.Text)) return;

            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Lệnh SQL đếm số dòng có trạng thái 'Tăng ca' trong tháng và năm được chọn
                    string query = @"SELECT COUNT(*) FROM ChamCongs 
                             WHERE MaNV = @MaNV 
                             AND MONTH(Ngay) = @Thang 
                             AND YEAR(Ngay) = @Nam 
                             AND TrangThai = N'Tăng ca'";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                    cmd.Parameters.AddWithValue("@Thang", dtpThangNam.Value.Month);
                    cmd.Parameters.AddWithValue("@Nam", dtpThangNam.Value.Year);

                    // ExecuteScalar trả về số lượng dòng đếm được
                    int soNgayTangCa = (int)cmd.ExecuteScalar();

                    // Gán kết quả vào ô NumericUpDown
                    nudSoNgayTangCa.Value = soNgayTangCa;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tính số ngày tăng ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void TinhSoNgayNghiKhongPhep()
        {
            if (string.IsNullOrEmpty(cboMaNV.Text)) return;

            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Đếm các dòng có trạng thái là 'Không phép'
                    string query = @"SELECT COUNT(*) FROM ChamCongs 
                             WHERE MaNV = @MaNV 
                             AND MONTH(Ngay) = @Thang 
                             AND YEAR(Ngay) = @Nam 
                             AND TrangThai = N'Không phép'";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                    cmd.Parameters.AddWithValue("@Thang", dtpThangNam.Value.Month);
                    cmd.Parameters.AddWithValue("@Nam", dtpThangNam.Value.Year);

                    int soNgayNghi = (int)cmd.ExecuteScalar();

                    // Hiển thị lên ô NumericUpDown vừa thêm
                    nudNgayNghiKhongPhep.Value = soNgayNghi;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tính số ngày nghỉ không phép: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void dtpThangNam_ValueChanged(object sender, EventArgs e)
        {
            TinhSoNgayTangCa();
            TinhSoNgayNghiKhongPhep();
            CapNhatNgayCongThucTe();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void LoadMaNhanVien()
        {
            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT MaNV FROM NhanViens";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cboMaNV.Items.Clear(); // Xóa dữ liệu cũ nếu có
                    while (reader.Read())
                    {
                        cboMaNV.Items.Add(reader["MaNV"].ToString());
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi nạp danh sách nhân viên: " + ex.Message);
                }
            }
        }

        private void LoadDataToGridView()
        {
            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Câu lệnh SQL JOIN hai bảng để lấy cả Mã NV và Tên NV
                    string query = @"SELECT b.MaNV, n.HoTen, b.ThangNam, b.SoNgayTangCa, 
                        b.SoNgayNghiKhongPhep, b.LuongCoBan, b.PhuCap, b.SoNgayCongThucTe,
                        b.Thuong, b.TongLuong 
                        FROM BangLuongs b
                        INNER JOIN NhanViens n ON b.MaNV = n.MaNV";

                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Gán dữ liệu vào DataGridView
                    dgvLuong.DataSource = dt;

                    if (dgvLuong.Columns.Contains("SoNgayCongThucTe"))
                    {
                        dgvLuong.Columns["SoNgayCongThucTe"].HeaderText = "Số ngày công thực tế";
                        dgvLuong.Columns["SoNgayCongThucTe"].DisplayIndex = dgvLuong.Columns.Count - 1; // Đẩy về cuối bảng
                    }
                    // Tùy chỉnh tiêu đề cột cho đẹp (nếu bạn chưa chỉnh trong Designer)
                    if (dgvLuong.Columns.Count > 0)
                    {
                        dgvLuong.Columns["MaNV"].HeaderText = "Mã NV";
                        dgvLuong.Columns["HoTen"].HeaderText = "Tên nhân viên";
                        dgvLuong.Columns["ThangNam"].HeaderText = "Tháng/Năm";
                        dgvLuong.Columns["TongLuong"].HeaderText = "Tổng lương";
                        // Định dạng hiển thị số tiền có dấu phẩy
                        dgvLuong.Columns["TongLuong"].DefaultCellStyle.Format = "N0";

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách lương: " + ex.Message);
                }
            }

        }

        private void ucTinhLuong_Load(object sender, EventArgs e)
        {
            if (frmDangNhap.Quyen == "User")
            {
                // User chỉ được giữ lại nút Chấm công và Trang chủ (nếu có)
                btnSua.Enabled = false;   // Không cho Sửa
                btnTinhLuong.Enabled = false; // Không cho Thêmm
                btnXoa.Enabled = false; // Không cho Xóa

            }
            // 1. Gọi hàm nạp danh sách Mã nhân viên vào ComboBox
            LoadMaNhanVien();

            dtpThangNam.Value = DateTime.Now;

            // Thêm dòng này để vừa mở lên là thấy danh sách cũ ngay
            LoadDataToGridView();

            // 2. Thiết lập ngày mặc định là tháng hiện tại
            dtpThangNam.Value = DateTime.Now;

            // 3. Cấu hình AutoComplete bằng code cho chắc ăn (thay vì chỉnh Properties)
            cboMaNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboMaNV.AutoCompleteSource = AutoCompleteSource.ListItems;

            // 4. Reset các ô số về 0
            nudSoNgayTangCa.Value = 0;
            nudNgayNghiKhongPhep.Value = 0;
        }

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cboMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên để tính lương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Lấy dữ liệu từ giao diện
                int maNV = int.Parse(cboMaNV.Text);
                string thangNamStr = dtpThangNam.Value.ToString("MM/yyyy");
                decimal luongCB = string.IsNullOrEmpty(txtLuongCoBan.Text) ? 0 : decimal.Parse(txtLuongCoBan.Text.Replace(",", ""));
                decimal phuCapInput = string.IsNullOrEmpty(txtPhuCap.Text) ? 0 : decimal.Parse(txtPhuCap.Text.Replace(",", ""));
                decimal thuongInput = string.IsNullOrEmpty(txtThuong.Text) ? 0 : decimal.Parse(txtThuong.Text.Replace(",", ""));

                int soNgayTangCa = (int)nudSoNgayTangCa.Value;
                int soNgayNghiKhongPhep = (int)nudNgayNghiKhongPhep.Value;
                decimal ngayCongThucTe = numNgayCongThucTe.Value; // 

                // 2. Tính toán lương theo logic công ty
                decimal tongLuong = 0;
                decimal phuCapThucTe = 0;
                decimal thuongThucTe = 0;

                if (ngayCongThucTe == 0)
                {
                    // Nếu không có ngày công, tất cả bằng 0 và hiện thông báo (nếu muốn)
                    phuCapThucTe = 0;
                    thuongThucTe = 0;
                    tongLuong = 0;
                    MessageBox.Show("Nhân viên không có ngày công trong tháng. Tổng lương sẽ bằng 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else if (ngayCongThucTe >= 21)
                {
                    phuCapThucTe = phuCapInput;
                    thuongThucTe = thuongInput;
                    tongLuong = luongCB + phuCapThucTe + thuongThucTe + (soNgayTangCa * 200000m) - (soNgayNghiKhongPhep * 300000m);
                }
                else
                {
                    phuCapThucTe = 0;
                    thuongThucTe = 0;
                    tongLuong = luongCB - (soNgayNghiKhongPhep * 300000m);
                }
                if (tongLuong < 0) tongLuong = 0;

                // 3. Lưu vào Cơ sở dữ liệu (CHỈ DÙNG 1 CONNECTION)
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Kiểm tra trùng trước khi lưu
                    string checkQuery = "SELECT COUNT(*) FROM BangLuongs WHERE MaNV = @MaNV AND ThangNam = @ThangNam";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@MaNV", maNV);
                    checkCmd.Parameters.AddWithValue("@ThangNam", thangNamStr);

                    if ((int)checkCmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show($"Nhân viên {maNV} đã được tính lương tháng {thangNamStr} rồi!");
                        return;
                    }

                    // Lệnh INSERT đầy đủ các cột (Quan trọng nhất là cột SoNgayCongThucTe)
                    string insertQuery = @"INSERT INTO BangLuongs (MaNV, LuongCoBan, PhuCap, ThangNam, Thuong, 
                                          SoNgayTangCa, SoNgayNghiKhongPhep, SoNgayCongThucTe, TongLuong) 
                                  VALUES (@MaNV, @LuongCB, @PhuCap, @ThangNam, @Thuong, 
                                          @SoNgayTangCa, @SoNgayNghi, @NgayCongTT, @TongLuong)";

                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                    cmd.Parameters.AddWithValue("@LuongCB", luongCB);
                    cmd.Parameters.AddWithValue("@PhuCap", phuCapThucTe);
                    cmd.Parameters.AddWithValue("@ThangNam", thangNamStr);
                    cmd.Parameters.AddWithValue("@Thuong", thuongThucTe);
                    cmd.Parameters.AddWithValue("@SoNgayTangCa", soNgayTangCa);
                    cmd.Parameters.AddWithValue("@SoNgayNghi", soNgayNghiKhongPhep);
                    cmd.Parameters.AddWithValue("@NgayCongTT", ngayCongThucTe); // <--- LƯU Ở ĐÂY
                    cmd.Parameters.AddWithValue("@TongLuong", tongLuong);

                    cmd.ExecuteNonQuery();
                }

                // 4. Cập nhật giao diện
                LoadDataToGridView();
                MessageBox.Show("Đã tính và lưu bảng lương thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboMaNV.Enabled = true;         // Cho phép chọn lại Mã NV
            dtpThangNam.Enabled = true;     // Cho phép chọn lại Tháng/Năm
            cboMaNV.SelectedIndex = -1;
            txtTenNV.Clear();
            dtpThangNam.Value = DateTime.Now;
            nudSoNgayTangCa.Value = 0;
            nudNgayNghiKhongPhep.Value = 0;
            txtLuongCoBan.Clear();
            txtPhuCap.Clear();
            txtThuong.Clear();
            isSelected = false; // Reset lại để nút Xóa không hoạt động cho đến khi click dòng mới
            // Tải lại bảng để đảm bảo dữ liệu mới nhất
            LoadDataToGridView();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (isSelected == false)
            {
                MessageBox.Show("Vui lòng chọn một bản ghi từ danh sách trước khi xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dgvLuong.CurrentRow == null) return;

            string maNV = dgvLuong.CurrentRow.Cells["MaNV"].Value.ToString();
            string thangNam = dgvLuong.CurrentRow.Cells["ThangNam"].Value.ToString();

            DialogResult dr = MessageBox.Show($"Bạn có chắc chắn muốn xóa bảng lương của NV {maNV} tháng {thangNam}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                string query = "DELETE FROM BangLuongs WHERE MaNV = @MaNV AND ThangNam = @ThangNam";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                    cmd.Parameters.AddWithValue("@ThangNam", thangNam);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã xóa thành công!");
                    LoadDataToGridView();
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã chọn nhân viên chưa
            if (string.IsNullOrEmpty(cboMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn bản ghi cần sửa từ danh sách!");
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn cập nhật thay đổi cho bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No) return;

            // Tính toán lại tổng lương trước khi sửa
            double luongCB = double.Parse(txtLuongCoBan.Text);
            double phuCap = double.Parse(txtPhuCap.Text);
            double thuong = double.Parse(txtThuong.Text);
            double tongLuong = luongCB + phuCap + thuong; // Hoặc dùng công thức riêng của bạn

            string query = @"UPDATE BangLuongs SET 
                        SoNgayTangCa = @TangCa, 
                        SoNgayNghiKhongPhep = @Nghi,
                        LuongCoBan = @LCB, 
                        PhuCap = @PC, 
                        Thuong = @Thuong, 
                        TongLuong = @Tong 
                    WHERE MaNV = @MaNV AND ThangNam = @ThangNam";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TangCa", nudSoNgayTangCa.Value);
                cmd.Parameters.AddWithValue("@Nghi", nudNgayNghiKhongPhep.Value);
                cmd.Parameters.AddWithValue("@LCB", luongCB);
                cmd.Parameters.AddWithValue("@PC", phuCap);
                cmd.Parameters.AddWithValue("@Thuong", thuong);
                cmd.Parameters.AddWithValue("@Tong", tongLuong);
                cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                cmd.Parameters.AddWithValue("@ThangNam", dtpThangNam.Value.ToString("MM-yyyy"));

                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Cập nhật thông tin lương thành công!");
                LoadDataToGridView();
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvLuong.Rows.Count > 0)
            {
                Microsoft.Office.Interop.Excel.Application xcelApp = new Microsoft.Office.Interop.Excel.Application();
                xcelApp.Application.Workbooks.Add(Type.Missing);

                // Xuất tiêu đề cột
                for (int i = 1; i < dgvLuong.Columns.Count + 1; i++)
                {
                    xcelApp.Cells[1, i] = dgvLuong.Columns[i - 1].HeaderText;
                }

                // Xuất dữ liệu
                for (int i = 0; i < dgvLuong.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvLuong.Columns.Count; j++)
                    {
                        xcelApp.Cells[i + 2, j + 1] = dgvLuong.Rows[i].Cells[j].Value?.ToString();
                    }
                }
                xcelApp.Columns.AutoFit();
                xcelApp.Visible = true;
            }
        }

        private void CapNhatNgayCongThucTe()
        {
            if (string.IsNullOrEmpty(cboMaNV.Text)) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Truy vấn tính tổng công tương tự như bên hàm Lọc
                    string query = @"SELECT 
                                SUM(CASE 
                                    WHEN TrangThai = N'Đi làm' THEN 1 
                                    WHEN TrangThai = N'Làm nửa ngày' THEN 0.5 
                                    WHEN TrangThai = N'Nghỉ phép' THEN 1 
                                    ELSE 0 END) 
                             FROM ChamCongs 
                             WHERE MaNV = @MaNV 
                             AND MONTH(Ngay) = @Thang 
                             AND YEAR(Ngay) = @Nam";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                    cmd.Parameters.AddWithValue("@Thang", dtpThangNam.Value.Month);
                    cmd.Parameters.AddWithValue("@Nam", dtpThangNam.Value.Year);

                    object result = cmd.ExecuteScalar();
                    decimal ngayCong = (result == DBNull.Value) ? 0 : Convert.ToDecimal(result);

                    // Đẩy vào ô NumericUpDown trên giao diện Tính Lương
                    numNgayCongThucTe.Value = ngayCong;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lấy ngày công: " + ex.Message);
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Truy vấn lấy dữ liệu từ bảng BangLuongs kết hợp với bảng NhanViens để lấy tên
                    // Sử dụng WHERE HoTen LIKE ... để tìm kiếm gần đúng
                    string query = @"SELECT bl.MaNV, nv.HoTen, bl.ThangNam, bl.SoNgayTangCa, 
                             bl.SoNgayNghiKhongPhep, bl.LuongCoBan, bl.PhuCap, bl.Thuong, 
                             bl.TongLuong, bl.SoNgayCongThucTe
                             FROM BangLuongs bl
                             INNER JOIN NhanViens nv ON bl.MaNV = nv.MaNV
                             WHERE nv.HoTen LIKE @HoTen";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    // Thêm dấu % vào trước và sau từ khóa để tìm kiếm mọi vị trí có chứa từ đó
                    da.SelectCommand.Parameters.AddWithValue("@HoTen", "%" + txtTimKiem.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvLuong.DataSource = dt; // 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }
    }
}
