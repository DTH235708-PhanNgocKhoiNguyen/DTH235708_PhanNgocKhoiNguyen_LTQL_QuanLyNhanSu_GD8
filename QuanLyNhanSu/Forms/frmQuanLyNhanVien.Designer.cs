namespace QuanLyNhanSu.Forms
{
    partial class frmQuanLyNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtHoTen = new TextBox();
            cboPhongBan = new ComboBox();
            rdoNam = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtDiaChi = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            label6 = new Label();
            cboChucVu = new ComboBox();
            rdoNu = new RadioButton();
            txtSoDienThoai = new TextBox();
            txtEmail = new TextBox();
            txtCCCD = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            dtpNgayVaoLam = new DateTimePicker();
            cboTrangThaiLamViec = new ComboBox();
            label12 = new Label();
            label13 = new Label();
            groupBox1 = new GroupBox();
            txtLuongCoBan = new TextBox();
            LuongCoBan = new Label();
            btnChonAnh = new Button();
            picAvatar = new PictureBox();
            btnXuatExcel = new Button();
            btnLamMoi = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            label8 = new Label();
            txtTimKiem = new TextBox();
            groupBox2 = new GroupBox();
            label7 = new Label();
            txtTimKiemMaNV = new TextBox();
            dgvNhanVien = new DataGridView();
            MaNV = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            SoDienThoai = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            CCCD = new DataGridViewTextBoxColumn();
            colLuongCoBan = new DataGridViewTextBoxColumn();
            NgayVaoLam = new DataGridViewTextBoxColumn();
            TrangThaiLamViec = new DataGridViewTextBoxColumn();
            TenPB = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            TenCV = new DataGridViewTextBoxColumn();
            MaCV = new DataGridViewTextBoxColumn();
            MaPB = new DataGridViewTextBoxColumn();
            NgaySinh = new DataGridViewTextBoxColumn();
            GioiTinh = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            btnDangXuat = new Button();
            btnAbout = new Button();
            btnTrangChu = new Button();
            btnPhongBan = new Button();
            button3 = new Button();
            btnChamCong = new Button();
            btnQuanLy = new Button();
            panel2 = new Panel();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(153, 46);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(248, 31);
            txtHoTen.TabIndex = 0;
            // 
            // cboPhongBan
            // 
            cboPhongBan.DisplayMember = "TenPB";
            cboPhongBan.DropDownWidth = 300;
            cboPhongBan.FormattingEnabled = true;
            cboPhongBan.Location = new Point(153, 263);
            cboPhongBan.Name = "cboPhongBan";
            cboPhongBan.Size = new Size(248, 33);
            cboPhongBan.TabIndex = 2;
            cboPhongBan.ValueMember = "MaPB";
            cboPhongBan.SelectedIndexChanged += cboPhongBan_SelectedIndexChanged;
            // 
            // rdoNam
            // 
            rdoNam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(991, 124);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(75, 29);
            rdoNam.TabIndex = 3;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 55);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 8;
            label1.Text = "Họ tên";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(848, 58);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 9;
            label2.Text = "Ngày sinh";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 263);
            label3.Name = "label3";
            label3.Size = new Size(99, 25);
            label3.TabIndex = 10;
            label3.Text = "Phòng ban";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(848, 128);
            label4.Name = "label4";
            label4.Size = new Size(78, 25);
            label4.TabIndex = 11;
            label4.Text = "Giới tính";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Location = new Point(452, 52);
            label5.Name = "label5";
            label5.Size = new Size(65, 25);
            label5.TabIndex = 12;
            label5.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Anchor = AnchorStyles.Top;
            txtDiaChi.Location = new Point(542, 52);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(254, 31);
            txtDiaChi.TabIndex = 13;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpNgaySinh.Location = new Point(976, 50);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(308, 31);
            dtpNgaySinh.TabIndex = 14;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Location = new Point(452, 263);
            label6.Name = "label6";
            label6.Size = new Size(76, 25);
            label6.TabIndex = 15;
            label6.Text = "Chức vụ";
            // 
            // cboChucVu
            // 
            cboChucVu.Anchor = AnchorStyles.Top;
            cboChucVu.DisplayMember = "TenCV";
            cboChucVu.DropDownWidth = 350;
            cboChucVu.FormattingEnabled = true;
            cboChucVu.Location = new Point(544, 263);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(252, 33);
            cboChucVu.TabIndex = 16;
            cboChucVu.ValueMember = "MaCV";
            // 
            // rdoNu
            // 
            rdoNu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(1102, 124);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(61, 29);
            rdoNu.TabIndex = 17;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(153, 128);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(248, 31);
            txtSoDienThoai.TabIndex = 18;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top;
            txtEmail.Location = new Point(542, 125);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(254, 31);
            txtEmail.TabIndex = 19;
            // 
            // txtCCCD
            // 
            txtCCCD.Location = new Point(153, 186);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(248, 31);
            txtCCCD.TabIndex = 20;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(19, 128);
            label9.Name = "label9";
            label9.Size = new Size(117, 25);
            label9.TabIndex = 21;
            label9.Text = "Số điện thoại";
            label9.Click += label9_Click;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top;
            label10.AutoSize = true;
            label10.Location = new Point(457, 134);
            label10.Name = "label10";
            label10.Size = new Size(54, 25);
            label10.TabIndex = 22;
            label10.Text = "Email";
            label10.Click += label10_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(32, 192);
            label11.Name = "label11";
            label11.Size = new Size(58, 25);
            label11.TabIndex = 23;
            label11.Text = "CCCD";
            // 
            // dtpNgayVaoLam
            // 
            dtpNgayVaoLam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpNgayVaoLam.Location = new Point(972, 192);
            dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            dtpNgayVaoLam.Size = new Size(318, 31);
            dtpNgayVaoLam.TabIndex = 24;
            // 
            // cboTrangThaiLamViec
            // 
            cboTrangThaiLamViec.Anchor = AnchorStyles.Top;
            cboTrangThaiLamViec.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiLamViec.FormattingEnabled = true;
            cboTrangThaiLamViec.Items.AddRange(new object[] { "Đang làm việc", "Đã nghỉ việc", "Nghỉ thai sản", "Thử việc" });
            cboTrangThaiLamViec.Location = new Point(542, 189);
            cboTrangThaiLamViec.Name = "cboTrangThaiLamViec";
            cboTrangThaiLamViec.Size = new Size(254, 33);
            cboTrangThaiLamViec.TabIndex = 25;
            cboTrangThaiLamViec.SelectedIndexChanged += cboTrangThaiLamViec_SelectedIndexChanged;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top;
            label12.AutoSize = true;
            label12.Location = new Point(444, 192);
            label12.Name = "label12";
            label12.Size = new Size(89, 25);
            label12.TabIndex = 26;
            label12.Text = "Trạng thái";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label13.AutoSize = true;
            label13.Location = new Point(848, 192);
            label13.Name = "label13";
            label13.Size = new Size(122, 25);
            label13.TabIndex = 27;
            label13.Text = "Ngày vào làm";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(txtLuongCoBan);
            groupBox1.Controls.Add(LuongCoBan);
            groupBox1.Controls.Add(btnChonAnh);
            groupBox1.Controls.Add(picAvatar);
            groupBox1.Controls.Add(btnXuatExcel);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(cboTrangThaiLamViec);
            groupBox1.Controls.Add(dtpNgayVaoLam);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtCCCD);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtSoDienThoai);
            groupBox1.Controls.Add(rdoNu);
            groupBox1.Controls.Add(cboChucVu);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(dtpNgaySinh);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(rdoNam);
            groupBox1.Controls.Add(cboPhongBan);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1295, 471);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Quản lý nhân viên";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txtLuongCoBan
            // 
            txtLuongCoBan.Location = new Point(157, 338);
            txtLuongCoBan.Name = "txtLuongCoBan";
            txtLuongCoBan.Size = new Size(244, 31);
            txtLuongCoBan.TabIndex = 45;
            txtLuongCoBan.TextChanged += txtLuongCoBan_TextChanged;
            txtLuongCoBan.KeyPress += txtLuongCoBan_KeyPress;
            // 
            // LuongCoBan
            // 
            LuongCoBan.AutoSize = true;
            LuongCoBan.Location = new Point(19, 341);
            LuongCoBan.Name = "LuongCoBan";
            LuongCoBan.Size = new Size(122, 25);
            LuongCoBan.TabIndex = 37;
            LuongCoBan.Text = "Lương cơ bản";
            // 
            // btnChonAnh
            // 
            btnChonAnh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChonAnh.Location = new Point(848, 263);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(112, 34);
            btnChonAnh.TabIndex = 36;
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = true;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // picAvatar
            // 
            picAvatar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picAvatar.Location = new Point(1003, 251);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(150, 105);
            picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar.TabIndex = 35;
            picAvatar.TabStop = false;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Top;
            btnXuatExcel.Location = new Point(1092, 421);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(112, 34);
            btnXuatExcel.TabIndex = 34;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Top;
            btnLamMoi.Location = new Point(880, 421);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 34);
            btnLamMoi.TabIndex = 33;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top;
            btnSua.Location = new Point(653, 421);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 32;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top;
            btnXoa.Location = new Point(406, 421);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 31;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Top;
            btnThem.Location = new Point(195, 421);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 34);
            btnThem.TabIndex = 30;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Location = new Point(804, 0);
            label8.Name = "label8";
            label8.Size = new Size(159, 25);
            label8.TabIndex = 20;
            label8.Text = "Tìm kiếm theo tên:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Location = new Point(982, 0);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(258, 31);
            txtTimKiem.TabIndex = 19;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtTimKiemMaNV);
            groupBox2.Controls.Add(dgvNhanVien);
            groupBox2.Controls.Add(txtTimKiem);
            groupBox2.Controls.Add(label8);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 471);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1295, 334);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách nhân viên";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top;
            label7.AutoSize = true;
            label7.Location = new Point(406, 0);
            label7.Name = "label7";
            label7.Size = new Size(188, 25);
            label7.TabIndex = 23;
            label7.Text = "Tìm kiếm theo mã NV:";
            // 
            // txtTimKiemMaNV
            // 
            txtTimKiemMaNV.Anchor = AnchorStyles.Top;
            txtTimKiemMaNV.Location = new Point(615, -3);
            txtTimKiemMaNV.Name = "txtTimKiemMaNV";
            txtTimKiemMaNV.Size = new Size(150, 31);
            txtTimKiemMaNV.TabIndex = 22;
            txtTimKiemMaNV.TextChanged += txtTimKiemMaNV_TextChanged;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AllowUserToDeleteRows = false;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Columns.AddRange(new DataGridViewColumn[] { MaNV, HoTen, SoDienThoai, Email, CCCD, colLuongCoBan, NgayVaoLam, TrangThaiLamViec, TenPB, DiaChi, TenCV, MaCV, MaPB, NgaySinh, GioiTinh });
            dgvNhanVien.Dock = DockStyle.Fill;
            dgvNhanVien.Location = new Point(3, 27);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.RowHeadersWidth = 62;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(1289, 304);
            dgvNhanVien.TabIndex = 21;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
            dgvNhanVien.CellContentClick += dgvNhanVien_CellContentClick_1;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.HeaderText = "Mã NV";
            MaNV.MinimumWidth = 8;
            MaNV.Name = "MaNV";
            MaNV.ReadOnly = true;
            MaNV.Width = 102;
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ tên";
            HoTen.MinimumWidth = 8;
            HoTen.Name = "HoTen";
            HoTen.ReadOnly = true;
            HoTen.Width = 102;
            // 
            // SoDienThoai
            // 
            SoDienThoai.DataPropertyName = "SoDienThoai";
            SoDienThoai.HeaderText = "Số điện thoại";
            SoDienThoai.MinimumWidth = 8;
            SoDienThoai.Name = "SoDienThoai";
            SoDienThoai.ReadOnly = true;
            SoDienThoai.Width = 153;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.MinimumWidth = 8;
            Email.Name = "Email";
            Email.ReadOnly = true;
            Email.Width = 90;
            // 
            // CCCD
            // 
            CCCD.DataPropertyName = "CCCD";
            CCCD.HeaderText = "CCCD / CMND";
            CCCD.MinimumWidth = 8;
            CCCD.Name = "CCCD";
            CCCD.ReadOnly = true;
            CCCD.Width = 164;
            // 
            // colLuongCoBan
            // 
            colLuongCoBan.DataPropertyName = "LuongCoBan";
            colLuongCoBan.HeaderText = "Lương cơ bản";
            colLuongCoBan.MinimumWidth = 8;
            colLuongCoBan.Name = "colLuongCoBan";
            colLuongCoBan.ReadOnly = true;
            colLuongCoBan.Width = 158;
            // 
            // NgayVaoLam
            // 
            NgayVaoLam.DataPropertyName = "NgayVaoLam";
            NgayVaoLam.HeaderText = "Ngày vào làm";
            NgayVaoLam.MinimumWidth = 8;
            NgayVaoLam.Name = "NgayVaoLam";
            NgayVaoLam.ReadOnly = true;
            NgayVaoLam.Width = 158;
            // 
            // TrangThaiLamViec
            // 
            TrangThaiLamViec.DataPropertyName = "TrangThaiLamViec";
            TrangThaiLamViec.HeaderText = "Trạng thái";
            TrangThaiLamViec.MinimumWidth = 8;
            TrangThaiLamViec.Name = "TrangThaiLamViec";
            TrangThaiLamViec.ReadOnly = true;
            TrangThaiLamViec.Width = 125;
            // 
            // TenPB
            // 
            TenPB.DataPropertyName = "TenPB";
            TenPB.HeaderText = "Phòng ban";
            TenPB.MinimumWidth = 8;
            TenPB.Name = "TenPB";
            TenPB.ReadOnly = true;
            TenPB.Width = 135;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 8;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            DiaChi.Width = 101;
            // 
            // TenCV
            // 
            TenCV.DataPropertyName = "TenCV";
            TenCV.HeaderText = "Chức vụ";
            TenCV.MinimumWidth = 8;
            TenCV.Name = "TenCV";
            TenCV.ReadOnly = true;
            TenCV.Width = 112;
            // 
            // MaCV
            // 
            MaCV.DataPropertyName = "MaCV";
            MaCV.HeaderText = "Mã CV";
            MaCV.MinimumWidth = 8;
            MaCV.Name = "MaCV";
            MaCV.ReadOnly = true;
            MaCV.Visible = false;
            MaCV.Width = 150;
            // 
            // MaPB
            // 
            MaPB.DataPropertyName = "MaPB";
            MaPB.HeaderText = "Mã PB";
            MaPB.MinimumWidth = 8;
            MaPB.Name = "MaPB";
            MaPB.ReadOnly = true;
            MaPB.Visible = false;
            MaPB.Width = 98;
            // 
            // NgaySinh
            // 
            NgaySinh.DataPropertyName = "NgaySinh";
            NgaySinh.HeaderText = "Ngày sinh";
            NgaySinh.MinimumWidth = 8;
            NgaySinh.Name = "NgaySinh";
            NgaySinh.ReadOnly = true;
            NgaySinh.Width = 127;
            // 
            // GioiTinh
            // 
            GioiTinh.DataPropertyName = "GioiTinh";
            GioiTinh.HeaderText = "Giới tính";
            GioiTinh.MinimumWidth = 8;
            GioiTinh.Name = "GioiTinh";
            GioiTinh.ReadOnly = true;
            GioiTinh.Width = 114;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnDangXuat);
            panel1.Controls.Add(btnAbout);
            panel1.Controls.Add(btnTrangChu);
            panel1.Controls.Add(btnPhongBan);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(btnChamCong);
            panel1.Controls.Add(btnQuanLy);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(283, 805);
            panel1.TabIndex = 35;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Location = new Point(68, 684);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(112, 34);
            btnDangXuat.TabIndex = 6;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnAbout
            // 
            btnAbout.Location = new Point(68, 570);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(112, 34);
            btnAbout.TabIndex = 5;
            btnAbout.Text = "About";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // btnTrangChu
            // 
            btnTrangChu.Location = new Point(68, 107);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(112, 34);
            btnTrangChu.TabIndex = 4;
            btnTrangChu.Text = "Trang chủ";
            btnTrangChu.UseVisualStyleBackColor = true;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // btnPhongBan
            // 
            btnPhongBan.Location = new Point(68, 471);
            btnPhongBan.Name = "btnPhongBan";
            btnPhongBan.Size = new Size(112, 34);
            btnPhongBan.TabIndex = 3;
            btnPhongBan.Text = "Phòng ban";
            btnPhongBan.UseVisualStyleBackColor = true;
            btnPhongBan.Click += btnPhongBan_Click;
            // 
            // button3
            // 
            button3.Location = new Point(68, 377);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 2;
            button3.Text = "Tính lương";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btnChamCong
            // 
            btnChamCong.Location = new Point(68, 292);
            btnChamCong.Name = "btnChamCong";
            btnChamCong.Size = new Size(112, 34);
            btnChamCong.TabIndex = 1;
            btnChamCong.Text = "Chấm công";
            btnChamCong.UseVisualStyleBackColor = true;
            btnChamCong.Click += btnChamCong_Click;
            // 
            // btnQuanLy
            // 
            btnQuanLy.Location = new Point(68, 198);
            btnQuanLy.Name = "btnQuanLy";
            btnQuanLy.Size = new Size(112, 34);
            btnQuanLy.TabIndex = 0;
            btnQuanLy.Text = "Quản lý nhân viên";
            btnQuanLy.UseVisualStyleBackColor = true;
            btnQuanLy.Click += btnQuanLy_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox2);
            panel2.Controls.Add(groupBox1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(283, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1295, 805);
            panel2.TabIndex = 36;
            // 
            // frmQuanLyNhanVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1578, 805);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "frmQuanLyNhanVien";
            Text = "frmQuanLyNhanVien";
            WindowState = FormWindowState.Maximized;
            Load += frmQuanLyNhanVien_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colPhongBan;
        private DataGridViewTextBoxColumn colDiaChi;
        private DataGridViewTextBoxColumn colChucVu;
        private DataGridViewTextBoxColumn colNgaySinh;
        private DataGridViewTextBoxColumn colGioiTinh;
        private DataGridViewTextBoxColumn PhongBan;
        private TextBox txtHoTen;
        private ComboBox cboPhongBan;
        private RadioButton rdoNam;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtDiaChi;
        private DateTimePicker dtpNgaySinh;
        private Label label6;
        private ComboBox cboChucVu;
        private RadioButton rdoNu;
        private TextBox txtSoDienThoai;
        private TextBox txtEmail;
        private TextBox txtCCCD;
        private Label label9;
        private Label label10;
        private Label label11;
        private DateTimePicker dtpNgayVaoLam;
        private ComboBox cboTrangThaiLamViec;
        private Label label12;
        private Label label13;
        private GroupBox groupBox1;
        private Button btnXuatExcel;
        private Button btnLamMoi;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
        private GroupBox groupBox2;
        private DataGridView dgvNhanVien;
        private Label label8;
        private TextBox txtTimKiem;
        private Panel panel1;
        private Button btnTrangChu;
        private Button btnPhongBan;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button btnChamCong;
        private Button btnQuanLy;
        private Button btnChonAnh;
        private PictureBox picAvatar;
        private Panel panel2;
        private Label LuongCoBan;
        private TextBox txtLuongCoBan;
        private TextBox txtTimKiemMaNV;
        private Label label7;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn SoDienThoai;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn CCCD;
        private DataGridViewTextBoxColumn colLuongCoBan;
        private DataGridViewTextBoxColumn NgayVaoLam;
        private DataGridViewTextBoxColumn TrangThaiLamViec;
        private DataGridViewTextBoxColumn TenPB;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn TenCV;
        private DataGridViewTextBoxColumn MaCV;
        private DataGridViewTextBoxColumn MaPB;
        private DataGridViewTextBoxColumn NgaySinh;
        private DataGridViewTextBoxColumn GioiTinh;
        private Button btnDangXuat;
        private Button btnAbout;
    }
}