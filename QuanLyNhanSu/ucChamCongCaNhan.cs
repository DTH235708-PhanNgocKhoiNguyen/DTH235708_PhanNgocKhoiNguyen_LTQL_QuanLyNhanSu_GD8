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
    public partial class ucChamCongCaNhan : UserControl
    {

        public ucChamCongCaNhan()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void ucChamCongCaNhan_Load(object sender, EventArgs e)
        {

            // ==========================================
            // 1. XỬ LÝ THÁNG VÀ NĂM
            // ==========================================

            // Đổ danh sách từ tháng 1 đến tháng 12 vào cboThang
            cboThang.Items.Clear();
            for (int i = 1; i <= 12; i++)
            {
                cboThang.Items.Add(i.ToString());
            }

            // Tự động chọn luôn tháng và năm hiện tại cho người dùng đỡ phải chọn nhiều
            cboThang.Text = DateTime.Now.Month.ToString();
            numNam.Value = DateTime.Now.Year;

            // 2. XỬ LÝ NẠP DANH SÁCH NHÂN VIÊN
            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Lấy cột Mã nhân viên từ bảng NhanViens (Thay tên bảng cho đúng với CSDL của bạn)
                    string query = "SELECT MaNV FROM NhanViens";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        cboMaNV.Items.Clear(); // Xóa dữ liệu cũ đi trước khi tải mới

                        while (reader.Read())
                        {
                            // Thêm từng mã vào danh sách xổ xuống
                            cboMaNV.Items.Add(reader["MaNV"].ToString());
                        }
                    }
                }
            }                   

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            // 1.Kiểm tra xem người dùng đã chọn đủ thông tin chưa
            if (string.IsNullOrWhiteSpace(cboMaNV.Text) || string.IsNullOrWhiteSpace(cboThang.Text) || string.IsNullOrWhiteSpace(numNam.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã nhân viên, Tháng và Năm để lọc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Mở kết nối cơ sở dữ liệu (Thay chuỗi kết nối của bạn vào đây)
                string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 3. Câu lệnh SQL kết hợp lọc theo Mã NV, Tháng và Năm

                    string query = @"SELECT * FROM ChamCongs 
                             WHERE MaNV = @MaNV 
                             AND MONTH(Ngay) = @Thang 
                             AND YEAR(Ngay) = @Nam";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Truyền tham số an toàn để tránh lỗi SQL Injection
                        cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                        cmd.Parameters.AddWithValue("@Thang", cboThang.Text);
                        cmd.Parameters.AddWithValue("@Nam", numNam.Text);

                        // 4. Đổ dữ liệu ra DataGridView
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvChamCongCaNhan.DataSource = dt;

                        decimal tongNgayCong = 0;
                        decimal tongNgayNghiPhep = 0;
                        decimal tongNgayNghiKhongPhep = 0; // Thêm biến đếm cho Không phép

                        // Quét qua từng dòng dữ liệu trong tháng đó
                        foreach (DataRow row in dt.Rows)
                        {
                            // Dùng .Trim() để lỡ trong database có dư dấu cách (khoảng trắng) thì nó vẫn so sánh đúng
                            string trangThai = row["TrangThai"].ToString().Trim();

                            if (trangThai == "Đi làm")
                            {
                                tongNgayCong += 1;
                            }
                            else if (trangThai == "Làm nửa ngày")
                            {
                                // Chữ 'm' phía sau 0.5 là bắt buộc trong C# để máy tính hiểu đây là số thập phân (decimal)
                                tongNgayCong += 0.5m;
                            }
                            else if (trangThai == "Nghỉ phép")
                            {
                                tongNgayCong += 1;      // Được cộng công tính lương
                                tongNgayNghiPhep += 1;  // Đếm vào tổng ngày đã nghỉ phép
                            }
                            else if(trangThai == "Tăng ca")
                            {
                                tongNgayCong += 1; // cộng ngày công
                              
                            }
                            else if (trangThai == "Không phép")
                            {
                                // Không cộng ngày công
                                tongNgayNghiKhongPhep += 1; // Đếm vào tổng ngày nghỉ không phép
                            }
                        }

                        // 3. Đẩy kết quả lên 3 ô NumericUpDown trên giao diện
                        numNgayCong.Value = tongNgayCong;
                        numNgayNghi.Value = tongNgayNghiPhep;
                        numNgayNghiKhongPhep.Value = tongNgayNghiKhongPhep;
                        // Tùy chọn: Hiện thông báo nếu không tìm thấy dữ liệu
                        
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có dữ liệu chấm công của nhân viên này trong tháng " + cboThang.Text, "Thông báo");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Thay đổi tiêu đề cột sang tiếng Việt có dấu
            if (dgvChamCongCaNhan.Columns.Contains("MaCong"))
                dgvChamCongCaNhan.Columns["MaCong"].HeaderText = "Mã công";

            if (dgvChamCongCaNhan.Columns.Contains("MaNV"))
                dgvChamCongCaNhan.Columns["MaNV"].HeaderText = "Mã nhân viên";

            if (dgvChamCongCaNhan.Columns.Contains("Ngay"))
                dgvChamCongCaNhan.Columns["Ngay"].HeaderText = "Ngày chấm";

            if (dgvChamCongCaNhan.Columns.Contains("GioVao"))
                dgvChamCongCaNhan.Columns["GioVao"].HeaderText = "Giờ vào";

            if (dgvChamCongCaNhan.Columns.Contains("GioRa"))
                dgvChamCongCaNhan.Columns["GioRa"].HeaderText = "Giờ ra";

            if (dgvChamCongCaNhan.Columns.Contains("TrangThai"))
                dgvChamCongCaNhan.Columns["TrangThai"].HeaderText = "Trạng thái";

            dgvChamCongCaNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 2. Chỉnh độ cao tiêu đề và dòng dữ liệu
            dgvChamCongCaNhan.ColumnHeadersHeight = 35;
            dgvChamCongCaNhan.RowTemplate.Height = 30;

            // 3. Đổi màu xen kẽ giữa các dòng (Zebra stripes) cho đỡ hoa mắt
            dgvChamCongCaNhan.RowsDefaultCellStyle.BackColor = Color.White;
            dgvChamCongCaNhan.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // 4. "Thay áo" cho Header (Tiêu đề cột)
            dgvChamCongCaNhan.EnableHeadersVisualStyles = false;
            dgvChamCongCaNhan.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgvChamCongCaNhan.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvChamCongCaNhan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvChamCongCaNhan.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // 5. Căn giữa dữ liệu ở các cột quan trọng
            dgvChamCongCaNhan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvChamCongCaNhan.DefaultCellStyle.SelectionBackColor = Color.Blue; 

            // 6. Ẩn cột thừa bên trái và chặn dòng trống cuối cùng
            dgvChamCongCaNhan.RowHeadersVisible = false;
            dgvChamCongCaNhan.AllowUserToAddRows = false;

            // 7. Bo viền nhẹ nhàng
            dgvChamCongCaNhan.BorderStyle = BorderStyle.None;
            dgvChamCongCaNhan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa rỗng các ô nhập liệu
            cboMaNV.SelectedIndex = -1;
            cboMaNV.Text = "";
            cboThang.SelectedIndex = -1;
            cboThang.Text = "";

            // Gán năm hiện tại cho ô Năm (Ví dụ: 2024)
            numNam.Text = DateTime.Now.Year.ToString();

            // Xóa trắng bảng dữ liệu bên dưới
            dgvChamCongCaNhan.DataSource = null;
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvChamCongCaNhan.Rows.Count > 0)
            {
                try
                {
                    // Mở ứng dụng Excel ngầm
                    Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                    excelApp.Application.Workbooks.Add(Type.Missing);

                    // 1. Xuất tiêu đề cột
                    for (int i = 1; i < dgvChamCongCaNhan.Columns.Count + 1; i++)
                    {
                        excelApp.Cells[1, i] = dgvChamCongCaNhan.Columns[i - 1].HeaderText;
                    }

                    // 2. Xuất dữ liệu từng dòng
                    for (int i = 0; i < dgvChamCongCaNhan.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvChamCongCaNhan.Columns.Count; j++)
                        {
                            if (dgvChamCongCaNhan.Rows[i].Cells[j].Value != null)
                            {
                                excelApp.Cells[i + 2, j + 1] = dgvChamCongCaNhan.Rows[i].Cells[j].Value.ToString();
                            }
                        }
                    }

                    // Hiển thị file Excel lên cho người dùng xem và tự lưu
                    excelApp.Visible = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: Có thể máy bạn chưa cài Microsoft Excel. Chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu trong bảng để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
                    // Tìm Tên nhân viên tương ứng với Mã vừa chọn
                    string query = "SELECT HoTen FROM NhanViens WHERE MaNV = @MaNV";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", cboMaNV.SelectedItem.ToString());

                        // ExecuteScalar dùng để lấy duy nhất 1 ô dữ liệu (ở đây là cái tên)
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            txtTenNV.Text = result.ToString(); // In tên ra ô TextBox
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải tên nhân viên: " + ex.Message);
            }
        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cboMaNV_TextChanged(object sender, EventArgs e)
        {
            string maNV = cboMaNV.Text.Trim();

            // Kiểm tra xem ô Mã nhân viên có chữ nào không
            if (!string.IsNullOrEmpty(maNV))
            {
                string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        // Tìm Họ Tên dựa vào chữ đang gõ
                        string query = "SELECT HoTen FROM NhanViens WHERE MaNV = @MaNV";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@MaNV", maNV);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            // Nếu gõ đúng mã có trong SQL -> Hiển thị tên
                            txtTenNV.Text = result.ToString();
                        }
                        else
                        {
                            // Nếu đang gõ dở dang hoặc gõ sai mã -> Xóa trắng ô tên
                            txtTenNV.Clear();
                        }
                    }
                    catch
                    {
                        // Bỏ qua các lỗi lặt vặt trong lúc người dùng đang gõ liên tục
                    }
                }
            }
            else
            {
                // Nếu người dùng xóa hết chữ trong ô mã -> Xóa luôn ô tên
                txtTenNV.Clear();
            }
        }

        private void dgvChamCongCaNhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem người dùng có click đúng vào dòng chứa dữ liệu không
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvChamCongCaNhan.Rows[e.RowIndex];

                try
                {
                    // 1. Đẩy Ngày chấm công
                    if (row.Cells["Ngay"].Value != null && row.Cells["Ngay"].Value != DBNull.Value)
                    {
                        if (DateTime.TryParse(row.Cells["Ngay"].Value.ToString(), out DateTime ngay))
                            dtpNgayChamCong.Value = ngay;
                    }

                    // 2. Đẩy Giờ vào (Xử lý an toàn cho cả DateTime và TimeSpan)
                    if (row.Cells["GioVao"].Value != null && row.Cells["GioVao"].Value != DBNull.Value)
                    {
                        string valVao = row.Cells["GioVao"].Value.ToString();
                        if (DateTime.TryParse(valVao, out DateTime dtVao))
                            dtpGioVao.Value = dtVao;
                        else if (TimeSpan.TryParse(valVao, out TimeSpan tsVao))
                            dtpGioVao.Value = DateTime.Today.Add(tsVao); // Chuyển TimeSpan thành DateTime
                    }

                    // 3. Đẩy Giờ ra (Xử lý an toàn cho cả DateTime và TimeSpan)
                    if (row.Cells["GioRa"].Value != null && row.Cells["GioRa"].Value != DBNull.Value)
                    {
                        string valRa = row.Cells["GioRa"].Value.ToString();
                        if (DateTime.TryParse(valRa, out DateTime dtRa))
                            dtpGioRa.Value = dtRa;
                        else if (TimeSpan.TryParse(valRa, out TimeSpan tsRa))
                            dtpGioRa.Value = DateTime.Today.Add(tsRa);
                    }

                    // 4. Đẩy Trạng thái
                    if (row.Cells["TrangThai"].Value != null && row.Cells["TrangThai"].Value != DBNull.Value)
                    {
                        cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hiển thị dữ liệu: " + ex.Message, "Thông báo");
                }

            }    
        }

        private void txtTenNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void numNgayCong_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
