using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.Devices;
using QuanLyNhanSu.Data;

namespace QuanLyNhanSu.Forms
{
    public partial class frmQuanLyNhanVien : Form
    {
        string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";
        public frmQuanLyNhanVien()
        {
            InitializeComponent();
            dgvNhanVien.AutoGenerateColumns = false;
        }
        private void ShowTrangChu()
        {
            // 1. Kiểm tra xem màn hình Trang chủ đã được tạo chưa
            if (!this.Controls.ContainsKey("ucTrangChu"))
            {
                ucTrangChu uc = new ucTrangChu(); // Dùng đúng tên Class của bạn
                uc.Name = "ucTrangChu";

                // Thiết lập vị trí (giống hệt Chấm công để khớp với menu bên trái)
                uc.Location = new Point(283, 0);
                uc.Width = this.Width - 283;
                uc.Height = this.Height;
                uc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                uc.BackColor = Color.White;

                this.Controls.Add(uc);
            }

            // 2. Hiển thị và đưa lên trên cùng
            this.Controls["ucTrangChu"].Visible = true;
            this.Controls["ucTrangChu"].BringToFront();

            HideAllUserControlsExcept("ucTrangChu");
        }

        // 1. SỰ KIỆN LOAD FORM: Nơi thiết lập ban đầu
        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            ShowTrangChu();
            SetupNgaySinh(); // Chặn ngày sinh vô lý
            LoadCombos();
            LoadData();
            LoadComboBoxPhongBan();
            if (frmDangNhap.Quyen == "User")
            {
                // User chỉ được giữ lại nút Chấm công và Trang chủ (nếu có)
                btnQuanLy.Enabled = false;   // Không cho vào Quản lý nhân viên

                // Bạn có thể dùng .Visible = false nếu muốn ẩn hẳn nút đó đi
            }
        }

        private void LoadComboBoxPhongBan()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT MaPB, TenPB FROM PhongBans";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    System.Data.DataTable dt = new System.Data.DataTable();
                    da.Fill(dt);

                    // Gán dữ liệu cho ComboBox
                    cboPhongBan.DataSource = dt;
                    cboPhongBan.DisplayMember = "TenPB"; // Hiển thị tên phòng
                    cboPhongBan.ValueMember = "MaPB";   // Giá trị ẩn bên dưới là mã phòng

                    // Để mặc định không chọn dòng nào khi vừa load
                    cboPhongBan.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh sách phòng: " + ex.Message);
            }
        }

        private ucTinhLuong ucLuong;
        private void SetupNgaySinh()
        {
            // Thiết lập MinDate về năm 1900 để an toàn cho mọi lứa tuổi
            dtpNgaySinh.MinDate = new DateTime(1900, 1, 1);
            dtpNgaySinh.MaxDate = DateTime.Now;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        }

        // 2. LỌC CHỨC VỤ THEO PHÒNG BAN
        private void cboPhongBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhongBan.SelectedValue != null && cboPhongBan.SelectedValue is int idPhongBan)
            {
                LoadChucVuTheoPhongBan(idPhongBan);
                cboChucVu.Enabled = true;
            }
        }

        private void LoadChucVuTheoPhongBan(int maPB)
        {
            using (var db = new NhanSuDbContext())
            {
                var dsChucVu = db.ChucVus
                                 .Where(cv => cv.MaPB == maPB || cv.MaPB == null)
                                 .OrderBy(cv => cv.TenCV)
                                 .ToList();

                cboChucVu.DataSource = dsChucVu;
                cboChucVu.DisplayMember = "TenCV";
                cboChucVu.ValueMember = "MaCV";
                cboChucVu.SelectedIndex = -1;
            }
        }

        // 3. LOAD DỮ LIỆU BAN ĐẦU
        private void LoadCombos()
        {
            using (var db = new NhanSuDbContext())
            {
                cboPhongBan.DataSource = db.PhongBans.OrderBy(p => p.TenPB).ToList();
                cboPhongBan.DisplayMember = "TenPB";
                cboPhongBan.ValueMember = "MaPB";
                cboPhongBan.SelectedIndex = -1;

                cboChucVu.Enabled = true;
            }
        }

        private void LoadData()
        {
            using (var db = new NhanSuDbContext())
            {
                var danhSach = from nv in db.NhanViens
                               join pb in db.PhongBans on nv.MaPB equals pb.MaPB
                               join cv in db.ChucVus on nv.MaCV equals cv.MaCV
                               select new
                               {
                                   MaNV = nv.MaNV,
                                   HoTen = nv.HoTen,
                                   NgaySinh = nv.NgaySinh,
                                   GioiTinh = nv.GioiTinh,
                                   DiaChi = nv.DiaChi,
                                   SoDienThoai = nv.SoDienThoai,
                                   Email = nv.Email,
                                   CCCD = nv.CCCD,
                                   NgayVaoLam = nv.NgayVaoLam,
                                   TrangThaiLamViec = nv.TrangThaiLamViec,
                                   TenPB = pb.TenPB,
                                   TenCV = cv.TenCV,
                                   MaPB = nv.MaPB,
                                   MaCV = nv.MaCV,
                                   LuongCoBan = nv.LuongCoBan
                               };
                dgvNhanVien.DataSource = danhSach.ToList();
                if (dgvNhanVien.Columns.Contains("LuongCoBan"))
                {
                    dgvNhanVien.Columns["LuongCoBan"].HeaderText = "Lương cơ bản";
                    dgvNhanVien.Columns["LuongCoBan"].DefaultCellStyle.Format = "N0";
                }
            }
            dgvNhanVien.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Chỉnh chiều cao dòng cho dễ nhìn
            dgvNhanVien.RowTemplate.Height = 30;

            // Đổi màu xen kẽ giữa các dòng cho đỡ hoa mắt
            dgvNhanVien.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Không cho phép người dùng thêm dòng trống ở cuối bảng
            dgvNhanVien.AllowUserToAddRows = false;
        }

        private byte[] ChuyenAnhThanhByte(PictureBox pic)
        {
            if (pic.Image == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                pic.Image.Save(ms, pic.Image.RawFormat);
                return ms.ToArray();
            }
        }

        // 4. CÁC NÚT CHỨC NĂNG (Thêm, Sửa, Xóa, Tìm)
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng có đang chọn nhân viên trên bảng không
            if (btnSua.Tag != null)
            {
                MessageBox.Show("Bạn đang chọn một nhân viên có sẵn.\nHệ thống sẽ xóa trắng các ô nhập liệu để bạn có thể nhập nhân viên mới!", "Chuyển sang chế độ Thêm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInput(); // Dọn sạch các ô cũ
                return;       // Dừng lại, chờ người dùng nhập thông tin mới rồi bấm "Thêm" lần nữa
            }

            // Kiểm tra Lương cơ bản không được để trống hoặc bằng 0
            if (string.IsNullOrEmpty(txtLuongCoBan.Text) || txtLuongCoBan.Text.Trim() == "0")
            {
                MessageBox.Show("Lương cơ bản không được để trống và phải lớn hơn 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLuongCoBan.Focus(); // Đưa con trỏ chuột vào ô này để người dùng nhập ngay
                return;
            }
            // try { using(var db = ...) { ... } }
            if (!ValidateInput()) return;

            try
            {
                using (var db = new NhanSuDbContext())
                {
                    decimal luongCB = 0;
                    decimal.TryParse(txtLuongCoBan.Text.Trim(), out luongCB);

                    var nv = new NhanVien
                    {
                        HoTen = txtHoTen.Text.Trim(),
                        DiaChi = txtDiaChi.Text.Trim(),
                        NgaySinh = dtpNgaySinh.Value,
                        GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                        MaPB = (int)cboPhongBan.SelectedValue,
                        MaCV = (int)cboChucVu.SelectedValue,
                        SoDienThoai = string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ? null : txtSoDienThoai.Text.Trim(),
                        Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                        CCCD = string.IsNullOrWhiteSpace(txtCCCD.Text) ? null : txtCCCD.Text.Trim(),
                        NgayVaoLam = dtpNgayVaoLam.Value,
                        TrangThaiLamViec = string.IsNullOrWhiteSpace(cboTrangThaiLamViec.Text) ? null : cboTrangThaiLamViec.Text,

                        LuongCoBan = luongCB,
                        HinhAnh = ChuyenAnhThanhByte(picAvatar)
                    };

                    db.NhanViens.Add(nv);
                    db.SaveChanges();
                    MessageBox.Show("Thêm thành công!");
                    LoadData();
                    ClearInput();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (btnSua.Tag == null) return;
            int maNV = (int)btnSua.Tag;

            if (MessageBox.Show("Xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new NhanSuDbContext())
                {
                    var nv = db.NhanViens.Find(maNV);
                    if (nv != null)
                    {
                        db.NhanViens.Remove(nv);
                        db.SaveChanges();
                        LoadData();
                        ClearInput();
                    }
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (btnSua.Tag == null || !ValidateInput()) return;
            int MaNV = (int)btnSua.Tag;

            // Kiểm tra Lương cơ bản không được để trống hoặc bằng 0
            if (string.IsNullOrEmpty(txtLuongCoBan.Text) || txtLuongCoBan.Text.Trim() == "0")
            {
                MessageBox.Show("Lương cơ bản không được để trống và phải lớn hơn 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLuongCoBan.Focus(); // Đưa con trỏ chuột vào ô này để người dùng nhập ngay
                return;
            }
            using (var db = new NhanSuDbContext())
            {
                var nv = db.NhanViens.Find(MaNV);
                if (nv != null)
                {
                    nv.HoTen = txtHoTen.Text.Trim();
                    nv.DiaChi = txtDiaChi.Text.Trim();
                    nv.NgaySinh = dtpNgaySinh.Value;
                    nv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
                    nv.MaPB = (int)cboPhongBan.SelectedValue;
                    nv.MaCV = (int)cboChucVu.SelectedValue;

                    int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;
                    nv.SoDienThoai = string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ? null : txtSoDienThoai.Text.Trim();
                    nv.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
                    nv.CCCD = string.IsNullOrWhiteSpace(txtCCCD.Text) ? null : txtCCCD.Text.Trim();
                    nv.NgayVaoLam = dtpNgayVaoLam.Value;
                    nv.TrangThaiLamViec = string.IsNullOrWhiteSpace(cboTrangThaiLamViec.Text) ? null : cboTrangThaiLamViec.Text;

                    decimal luongCB = 0;
                    if (decimal.TryParse(txtLuongCoBan.Text.Trim(), out luongCB))
                    {
                        nv.LuongCoBan = luongCB;
                    }

                    // THÊM ĐOẠN LƯU ẢNH VÀO ĐÂY:
                    nv.HinhAnh = ChuyenAnhThanhByte(picAvatar);

                    // Kiểm tra nếu chưa đủ 18 tuổi
                    db.SaveChanges();
                    LoadData();
                    ClearInput();
                }
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            using (var db = new NhanSuDbContext())
            {
                var query = from nv in db.NhanViens
                            join pb in db.PhongBans on nv.MaPB equals pb.MaPB
                            join cv in db.ChucVus on nv.MaCV equals cv.MaCV
                            where nv.HoTen.Contains(keyword)
                            select new
                            {
                                nv.MaNV,
                                nv.HoTen,
                                nv.DiaChi,
                                nv.NgaySinh,
                                nv.GioiTinh,
                                nv.SoDienThoai,
                                nv.Email,
                                nv.CCCD,
                                nv.NgayVaoLam,
                                nv.TrangThaiLamViec,
                                TenPB = pb.TenPB,
                                TenCV = cv.TenCV,
                                LuongCoBan = nv.LuongCoBan
                            };
                dgvNhanVien.DataSource = query.ToList();
            }
        }

        // 5. HÀM HỖ TRỢ (Validate, Clear, Click Grid)
        private bool ValidateInput()
        {
            // Kiểm tra các trường cơ bản
            if (string.IsNullOrWhiteSpace(txtHoTen.Text)) { MessageBox.Show("Vui lòng nhập họ tên!"); txtHoTen.Focus(); return false; }
            if (cboPhongBan.SelectedValue == null) { MessageBox.Show("Vui lòng chọn phòng ban!"); return false; }
            if (cboChucVu.SelectedValue == null) { MessageBox.Show("Vui lòng chọn chức vụ!"); return false; }

            // --- KIỂM TRA NGÀY VÀO LÀM VÀ TUỔI ---
            DateTime ngaySinh = dtpNgaySinh.Value;
            DateTime ngayVaoLam = dtpNgayVaoLam.Value;

            // 1. Ràng buộc tương lai: Không được quá 6 tháng kể từ hôm nay
            DateTime mienToiDa = DateTime.Now.AddMonths(6);
            if (ngayVaoLam > mienToiDa)
            {
                MessageBox.Show("Ngày vào làm không hợp lý! Không được vượt quá 6 tháng trong tương lai.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgayVaoLam.Focus();
                return false;
            }

            // 2. Ràng buộc tuổi lao động: Tính đến "Ngày vào làm", nhân viên phải đủ 18 tuổi trở lên
            int tuoiKhiVaoLam = ngayVaoLam.Year - ngaySinh.Year;
            // Nếu ngày sinh (trong năm vào làm) vẫn lớn hơn ngày vào làm thì trừ đi 1 tuổi (chưa qua sinh nhật)
            if (ngaySinh.Date > ngayVaoLam.AddYears(-tuoiKhiVaoLam))
            {
                tuoiKhiVaoLam--;
            }

            if (tuoiKhiVaoLam < 18)
            {
                MessageBox.Show("Tính đến ngày vào làm, nhân viên chưa đủ 18 tuổi! Vui lòng kiểm tra lại Ngày sinh hoặc Ngày vào làm.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgayVaoLam.Focus();
                return false;
            }

            // Nếu qua được hết các bài kiểm tra trên thì trả về true (cho phép lưu)
            return true;
        }

        private void ClearInput()
        {
            txtHoTen.Clear();
            txtDiaChi.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtCCCD.Clear();
            txtTimKiemMaNV.Clear();
            txtLuongCoBan.Clear();
            cboPhongBan.SelectedIndex = -1;
            cboChucVu.SelectedIndex = -1;
            btnSua.Tag = null;
            cboTrangThaiLamViec.SelectedIndex = -1;
            dtpNgayVaoLam.Value = DateTime.Now;
            btnSua.Tag = null;
            picAvatar.Image = null; // Xóa ảnh đang hiển thị trên giao diện
            picAvatar.Tag = null;   // Xóa đường dẫn tạm (nếu trước đó có dùng)
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                // Lấy Mã nhân viên
                if (row.Cells["MaNV"].Value == null) return;
                int maNV = Convert.ToInt32(row.Cells["MaNV"].Value);
                btnSua.Tag = maNV;

                using (var db = new NhanSuDbContext())
                {
                    var nv = db.NhanViens.Find(maNV);

                    if (nv != null)
                    {
                        // 1. Hiển thị thông tin cơ bản
                        txtHoTen.Text = nv.HoTen;
                        txtDiaChi.Text = nv.DiaChi;
                        txtSoDienThoai.Text = nv.SoDienThoai;
                        txtEmail.Text = nv.Email;
                        txtCCCD.Text = nv.CCCD;
                        txtLuongCoBan.Text = nv.LuongCoBan.HasValue ? nv.LuongCoBan.Value.ToString("N0") : "0";

                        // Giới tính
                        rdoNam.Checked = nv.GioiTinh == "Nam";
                        rdoNu.Checked = nv.GioiTinh == "Nữ";

                        // 2. HIỂN THỊ PHÒNG BAN VÀ CHỨC VỤ (Quan trọng ở đây)
                        // Ní nên ưu tiên lấy trực tiếp từ đối tượng 'nv' để chính xác nhất
                        if (nv.MaPB != null)
                        {
                            cboPhongBan.SelectedValue = nv.MaPB;
                        }

                        if (nv.MaCV != null)
                        {
                            cboChucVu.SelectedValue = nv.MaCV;
                        }

                        // Trạng thái làm việc
                        cboTrangThaiLamViec.Text = nv.TrangThaiLamViec;

                        // 3. Xử lý Ngày tháng (Tránh lỗi ngày ngoài phạm vi 1753-9999 của SQL)
                        if (nv.NgayVaoLam.HasValue)
                        {
                            dtpNgayVaoLam.Value = nv.NgayVaoLam.Value;
                        }

                        // Nếu ní có ô Ngày Sinh thì thêm vào luôn
                        /*
                        if (nv.NgaySinh.HasValue)
                        {
                            dtpNgaySinh.Value = nv.NgaySinh.Value;
                        }
                        */

                        // 4. Xử lý Hình ảnh
                        if (nv.HinhAnh != null)
                        {
                            using (MemoryStream ms = new MemoryStream(nv.HinhAnh))
                            {
                                picAvatar.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            picAvatar.Image = null;
                        }
                    }
                }
            }
        }


        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInput(); // Gọi hàm xóa trắng Form và hủy trạng thái đang chọn nhân viên
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem bảng có dữ liệu không
            if (dgvNhanVien.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Đổi biểu tượng chuột thành đồng hồ cát (chờ đợi) vì xuất Excel có thể tốn 1-2 giây
                this.Cursor = Cursors.WaitCursor;

                // 2. Khởi tạo ứng dụng Excel ngầm
                Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Application.Workbooks.Add(Type.Missing);

                // 3. Xuất tiêu đề của các cột từ DataGridView sang Excel
                for (int i = 0; i < dgvNhanVien.Columns.Count; i++)
                {
                    // Excel đánh số từ 1, DataGridView đánh số từ 0
                    excelApp.Cells[1, i + 1] = dgvNhanVien.Columns[i].HeaderText;
                }

                // 4. Xuất dữ liệu từng dòng
                for (int i = 0; i < dgvNhanVien.Rows.Count; i++)
                {
                    // Bỏ qua dòng trắng tự động ở cuối bảng (nếu có)
                    if (dgvNhanVien.Rows[i].IsNewRow) continue;

                    for (int j = 0; j < dgvNhanVien.Columns.Count; j++)
                    {
                        if (dgvNhanVien.Rows[i].Cells[j].Value != null)
                        {
                            // Thêm dấu "'" phía trước để Excel hiểu đây là chuỗi (đặc biệt hữu ích cho Số điện thoại/CCCD để không bị mất số 0 ở đầu)
                            excelApp.Cells[i + 2, j + 1] = "'" + dgvNhanVien.Rows[i].Cells[j].Value.ToString();
                        }
                    }
                }

                // 5. Tự động căn chỉnh độ rộng các cột cho đẹp mắt
                excelApp.Columns.AutoFit();

                // 6. Hiển thị file Excel lên màn hình để người dùng xem và tự lưu (File -> Save As)
                excelApp.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi xuất file Excel. Vui lòng đảm bảo máy tính của bạn đã cài đặt Microsoft Excel.\nChi tiết lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Trả lại con trỏ chuột bình thường
                this.Cursor = Cursors.Default;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void dgvNhanVien_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cboTrangThaiLamViec_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnChamCong_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem màn hình Chấm công đã được tạo chưa
            if (!this.Controls.ContainsKey("ucChamCong"))
            {
                ChamCong uc = new ChamCong();
                uc.Name = "ucChamCong"; // Đặt tên để sau này nút Quản lý tìm thấy

                // Thiết lập vị trí và kích thước
                uc.Location = new Point(283, 0);
                uc.Width = this.Width - 283;
                uc.Height = this.Height;
                uc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                uc.BackColor = Color.White;

                this.Controls.Add(uc);
            }

            // 2. Hiển thị và đưa lên trên cùng
            this.Controls["ucChamCong"].Visible = true;
            this.Controls["ucChamCong"].BringToFront();

            // 3. Ẩn màn hình Tính lương (nếu nó đang mở) để tránh chồng chéo
            if (this.Controls.ContainsKey("ucTinhLuong"))
            {
                this.Controls["ucTinhLuong"].Visible = false;
            }
        }



        private void btnQuanLy_Click(object sender, EventArgs e)
        {

            // Duyệt qua tất cả các Control có trên Form chính
            foreach (Control ctrl in this.Controls)
            {
                // Nếu Control đó là một UserControl thì ẩn nó đi
                if (ctrl is UserControl)
                {
                    ctrl.Visible = false;
                }
            }

            // Sau đó bạn gọi Form Danh sách nhân viên lên (nếu cần)
            // frmDanhSachNV frm = new frmDanhSachNV();
            // frm.Show();

        }


        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            // Tạo hộp thoại chọn file
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Title = "Chọn ảnh nhân viên";

            // Chỉ cho phép chọn các file định dạng hình ảnh
            openFile.Filter = "Image Files(*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            // Nếu người dùng chọn OK
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                // Hiển thị bức ảnh đó lên PictureBox
                picAvatar.Image = Image.FromFile(openFile.FileName);

                // Mẹo: Gắn luôn đường dẫn ảnh vào thuộc tính Tag để lát lưu xuống SQL cho dễ
                picAvatar.Tag = openFile.FileName;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem màn hình Tính lương đã được tạo chưa
            if (!this.Controls.ContainsKey("ucTinhLuong"))
            {
                ucTinhLuong uc = new ucTinhLuong(); // Dùng đúng tên Class của bạn
                uc.Name = "ucTinhLuong";

                // Thiết lập vị trí (giống hệt Chấm công để khớp với menu bên trái)
                uc.Location = new Point(283, 0);
                uc.Width = this.Width - 283;
                uc.Height = this.Height;
                uc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                uc.BackColor = Color.White;

                this.Controls.Add(uc);
            }

            // 2. Hiển thị và đưa lên trên cùng
            this.Controls["ucTinhLuong"].Visible = true;
            this.Controls["ucTinhLuong"].BringToFront();

            HideAllUserControlsExcept("ucTinhLuong");
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {


        }

        private void txtLuongCoBan_TextChanged(object sender, EventArgs e)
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

        private void txtTimKiemMaNV_TextChanged(object sender, EventArgs e)
        {
            string filter = txtTimKiemMaNV.Text.Trim();

            using (var db = new NhanSuDbContext())
            {
                if (string.IsNullOrEmpty(filter))
                {
                    // Nếu ô tìm kiếm trống thì hiện lại toàn bộ danh sách
                    LoadData();
                }
                else
                {
                    var query = from nv in db.NhanViens
                                join pb in db.PhongBans on nv.MaPB equals pb.MaPB
                                join cv in db.ChucVus on nv.MaCV equals cv.MaCV
                                where nv.MaNV.ToString().Contains(filter)
                                select new
                                {
                                    nv.MaNV,
                                    nv.HoTen,
                                    nv.DiaChi,
                                    nv.NgaySinh,
                                    nv.GioiTinh,
                                    nv.SoDienThoai,
                                    nv.Email,
                                    nv.CCCD,
                                    nv.NgayVaoLam,
                                    nv.TrangThaiLamViec,
                                    TenPB = pb.TenPB,
                                    TenCV = cv.TenCV,
                                    LuongCoBan = nv.LuongCoBan
                                };
                    dgvNhanVien.DataSource = query.ToList();
                }
            }
        }
        private void HideAllUserControlsExcept(string activeControlName)
        {
            foreach (Control ctrl in this.Controls)
            {
                // Kiểm tra xem control đó có phải là UserControl không (ucTinhLuong, ucChamCong, ucPhongBan...)
                if (ctrl is UserControl)
                {
                    if (ctrl.Name == activeControlName)
                        ctrl.Visible = true;
                    else
                        ctrl.Visible = false;
                }
            }
        }

        private void btnPhongBan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem ucPhongBan đã tạo chưa
            if (!this.Controls.ContainsKey("ucPhongBan"))
            {
                ucPhongBan uc = new ucPhongBan();
                uc.Name = "ucPhongBan";

                // Thiết lập vị trí y hệt các màn hình khác
                uc.Location = new Point(283, 0);
                uc.Width = this.Width - 283;
                uc.Height = this.Height;
                uc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

                this.Controls.Add(uc);
            }

            // 2. Hiển thị ucPhongBan và đưa lên trước
            this.Controls["ucPhongBan"].Visible = true;
            this.Controls["ucPhongBan"].BringToFront();

            // 3. Ẩn tất cả các màn hình khác để tránh lỗi hiển thị
            HideAllUserControlsExcept("ucPhongBan");
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            ShowTrangChu();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem màn hình About đã được tạo chưa
            if (!this.Controls.ContainsKey("ucAbout"))
            {
                ucAbout uc = new ucAbout(); // Dùng đúng tên Class của bạn
                uc.Name = "ucAbout";
                // Thiết lập vị trí (giống hệt Chấm công để khớp với menu bên trái)
                uc.Location = new Point(283, 0);
                uc.Width = this.Width - 283;
                uc.Height = this.Height;
                uc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                uc.BackColor = Color.White;

                this.Controls.Add(uc);
            }

            // 2. Hiển thị và đưa lên trên cùng
            this.Controls["ucAbout"].Visible = true;
            this.Controls["ucAbout"].BringToFront();

            HideAllUserControlsExcept("ucAbout");
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            // 1. Hỏi xác nhận để tránh bấm nhầm
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                // 2. Reset biến quyền về rỗng
                frmDangNhap.Quyen = "";

                // 3. Đóng Form chính
                this.Close();

                // Lưu ý: Vì ở Program.cs chúng ta chạy frmDangNhap trước, 
                // và ở frmDangNhap chúng ta dùng ShowDialog cho Form chính,
                // nên khi Form chính Close(), nó sẽ quay về lệnh tiếp theo trong frmDangNhap.
            }
        }
    }
}
