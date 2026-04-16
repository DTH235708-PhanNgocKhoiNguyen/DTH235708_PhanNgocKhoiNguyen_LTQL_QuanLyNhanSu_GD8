namespace QuanLyNhanSu
{
    partial class ucTinhLuong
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            dgvLuong = new DataGridView();
            MaNV = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            ThangNam = new DataGridViewTextBoxColumn();
            SoNgayTangCa = new DataGridViewTextBoxColumn();
            SoNgayNghiKhongPhep = new DataGridViewTextBoxColumn();
            LuongCoBan = new DataGridViewTextBoxColumn();
            PhuCap = new DataGridViewTextBoxColumn();
            Thuong = new DataGridViewTextBoxColumn();
            TongLuong = new DataGridViewTextBoxColumn();
            SoNgayCongThucTe = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            numNgayCongThucTe = new NumericUpDown();
            label9 = new Label();
            nudNgayNghiKhongPhep = new NumericUpDown();
            label8 = new Label();
            btnTinhLuong = new Button();
            txtThuong = new TextBox();
            txtPhuCap = new TextBox();
            txtLuongCoBan = new TextBox();
            nudSoNgayTangCa = new NumericUpDown();
            dtpThangNam = new DateTimePicker();
            btnXuatExcel = new Button();
            btnLamMoi = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label1 = new Label();
            txtTenNV = new TextBox();
            label3 = new Label();
            label2 = new Label();
            cboMaNV = new ComboBox();
            txtTimKiem = new TextBox();
            label10 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLuong).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNgayCongThucTe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNgayNghiKhongPhep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoNgayTangCa).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvLuong);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1295, 805);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // dgvLuong
            // 
            dgvLuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLuong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLuong.Columns.AddRange(new DataGridViewColumn[] { MaNV, HoTen, ThangNam, SoNgayTangCa, SoNgayNghiKhongPhep, LuongCoBan, PhuCap, Thuong, TongLuong, SoNgayCongThucTe });
            dgvLuong.Dock = DockStyle.Fill;
            dgvLuong.Location = new Point(0, 339);
            dgvLuong.Name = "dgvLuong";
            dgvLuong.RowHeadersWidth = 62;
            dgvLuong.Size = new Size(1295, 466);
            dgvLuong.TabIndex = 1;
            dgvLuong.CellClick += dgvLuong_CellClick;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.FillWeight = 50F;
            MaNV.HeaderText = "Mã NV";
            MaNV.MinimumWidth = 8;
            MaNV.Name = "MaNV";
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.FillWeight = 150F;
            HoTen.HeaderText = "Họ Tên ";
            HoTen.MinimumWidth = 8;
            HoTen.Name = "HoTen";
            // 
            // ThangNam
            // 
            ThangNam.DataPropertyName = "ThangNam";
            ThangNam.HeaderText = "Tháng/Năm";
            ThangNam.MinimumWidth = 8;
            ThangNam.Name = "ThangNam";
            // 
            // SoNgayTangCa
            // 
            SoNgayTangCa.DataPropertyName = "SoNgayTangCa";
            SoNgayTangCa.HeaderText = "Số ngày tăng ca";
            SoNgayTangCa.MinimumWidth = 8;
            SoNgayTangCa.Name = "SoNgayTangCa";
            // 
            // SoNgayNghiKhongPhep
            // 
            SoNgayNghiKhongPhep.DataPropertyName = "SoNgayNghiKhongPhep";
            SoNgayNghiKhongPhep.HeaderText = "Số ngày nghỉ không phép";
            SoNgayNghiKhongPhep.MinimumWidth = 8;
            SoNgayNghiKhongPhep.Name = "SoNgayNghiKhongPhep";
            // 
            // LuongCoBan
            // 
            LuongCoBan.DataPropertyName = "LuongCoBan";
            LuongCoBan.HeaderText = "Lương cơ bản";
            LuongCoBan.MinimumWidth = 8;
            LuongCoBan.Name = "LuongCoBan";
            // 
            // PhuCap
            // 
            PhuCap.DataPropertyName = "PhuCap";
            PhuCap.HeaderText = "Phụ cấp";
            PhuCap.MinimumWidth = 8;
            PhuCap.Name = "PhuCap";
            // 
            // Thuong
            // 
            Thuong.DataPropertyName = "Thuong";
            Thuong.HeaderText = "Thưởng";
            Thuong.MinimumWidth = 8;
            Thuong.Name = "Thuong";
            // 
            // TongLuong
            // 
            TongLuong.DataPropertyName = "TongLuong";
            TongLuong.HeaderText = "Tổng Lương";
            TongLuong.MinimumWidth = 8;
            TongLuong.Name = "TongLuong";
            // 
            // SoNgayCongThucTe
            // 
            SoNgayCongThucTe.DataPropertyName = "SoNgayCongThucTe";
            SoNgayCongThucTe.HeaderText = "Số ngày công thực tế";
            SoNgayCongThucTe.MinimumWidth = 8;
            SoNgayCongThucTe.Name = "SoNgayCongThucTe";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(numNgayCongThucTe);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(nudNgayNghiKhongPhep);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(btnTinhLuong);
            groupBox1.Controls.Add(txtThuong);
            groupBox1.Controls.Add(txtPhuCap);
            groupBox1.Controls.Add(txtLuongCoBan);
            groupBox1.Controls.Add(nudSoNgayTangCa);
            groupBox1.Controls.Add(dtpThangNam);
            groupBox1.Controls.Add(btnXuatExcel);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtTenNV);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboMaNV);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1295, 339);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bảng tính lương nhân viên";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // numNgayCongThucTe
            // 
            numNgayCongThucTe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numNgayCongThucTe.DecimalPlaces = 1;
            numNgayCongThucTe.Enabled = false;
            numNgayCongThucTe.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numNgayCongThucTe.Location = new Point(1131, 50);
            numNgayCongThucTe.Name = "numNgayCongThucTe";
            numNgayCongThucTe.Size = new Size(124, 31);
            numNgayCongThucTe.TabIndex = 51;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Location = new Point(941, 50);
            label9.Name = "label9";
            label9.Size = new Size(159, 25);
            label9.TabIndex = 50;
            label9.Text = "Ngày công thực tế";
            // 
            // nudNgayNghiKhongPhep
            // 
            nudNgayNghiKhongPhep.Anchor = AnchorStyles.Top;
            nudNgayNghiKhongPhep.Enabled = false;
            nudNgayNghiKhongPhep.Location = new Point(789, 100);
            nudNgayNghiKhongPhep.Name = "nudNgayNghiKhongPhep";
            nudNgayNghiKhongPhep.Size = new Size(124, 31);
            nudNgayNghiKhongPhep.TabIndex = 49;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top;
            label8.AutoSize = true;
            label8.Location = new Point(562, 103);
            label8.Name = "label8";
            label8.Size = new Size(196, 25);
            label8.TabIndex = 48;
            label8.Text = "Ngày nghỉ không phép";
            // 
            // btnTinhLuong
            // 
            btnTinhLuong.Anchor = AnchorStyles.Bottom;
            btnTinhLuong.Location = new Point(175, 284);
            btnTinhLuong.Name = "btnTinhLuong";
            btnTinhLuong.Size = new Size(112, 34);
            btnTinhLuong.TabIndex = 47;
            btnTinhLuong.Text = "Tính lương";
            btnTinhLuong.UseVisualStyleBackColor = true;
            btnTinhLuong.Click += btnTinhLuong_Click;
            // 
            // txtThuong
            // 
            txtThuong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtThuong.Location = new Point(1105, 150);
            txtThuong.Name = "txtThuong";
            txtThuong.Size = new Size(150, 31);
            txtThuong.TabIndex = 46;
            txtThuong.KeyPress += txtThuong_KeyPress;
            // 
            // txtPhuCap
            // 
            txtPhuCap.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtPhuCap.Location = new Point(1105, 97);
            txtPhuCap.Name = "txtPhuCap";
            txtPhuCap.Size = new Size(150, 31);
            txtPhuCap.TabIndex = 45;
            txtPhuCap.TextChanged += txtPhuCap_TextChanged;
            txtPhuCap.KeyPress += txtPhuCap_KeyPress;
            // 
            // txtLuongCoBan
            // 
            txtLuongCoBan.Anchor = AnchorStyles.Top;
            txtLuongCoBan.Enabled = false;
            txtLuongCoBan.Location = new Point(742, 150);
            txtLuongCoBan.Name = "txtLuongCoBan";
            txtLuongCoBan.ReadOnly = true;
            txtLuongCoBan.Size = new Size(171, 31);
            txtLuongCoBan.TabIndex = 44;
            txtLuongCoBan.KeyPress += txtLuongCoBan_KeyPress;
            // 
            // nudSoNgayTangCa
            // 
            nudSoNgayTangCa.Anchor = AnchorStyles.Top;
            nudSoNgayTangCa.Enabled = false;
            nudSoNgayTangCa.Location = new Point(789, 50);
            nudSoNgayTangCa.Name = "nudSoNgayTangCa";
            nudSoNgayTangCa.Size = new Size(124, 31);
            nudSoNgayTangCa.TabIndex = 43;
            // 
            // dtpThangNam
            // 
            dtpThangNam.CustomFormat = "MM-yyyy";
            dtpThangNam.Format = DateTimePickerFormat.Custom;
            dtpThangNam.Location = new Point(261, 150);
            dtpThangNam.Name = "dtpThangNam";
            dtpThangNam.ShowUpDown = true;
            dtpThangNam.Size = new Size(251, 31);
            dtpThangNam.TabIndex = 42;
            dtpThangNam.ValueChanged += dtpThangNam_ValueChanged;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Bottom;
            btnXuatExcel.Location = new Point(1121, 284);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(112, 34);
            btnXuatExcel.TabIndex = 41;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Bottom;
            btnLamMoi.Location = new Point(909, 284);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 34);
            btnLamMoi.TabIndex = 40;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom;
            btnSua.Location = new Point(682, 284);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 39;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom;
            btnXoa.Location = new Point(435, 284);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 38;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(116, 156);
            label7.Name = "label7";
            label7.Size = new Size(106, 25);
            label7.TabIndex = 36;
            label7.Text = "Tháng/Năm";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Location = new Point(561, 48);
            label6.Name = "label6";
            label6.Size = new Size(140, 25);
            label6.TabIndex = 35;
            label6.Text = "Số ngày tăng ca";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(969, 153);
            label5.Name = "label5";
            label5.Size = new Size(74, 25);
            label5.TabIndex = 34;
            label5.Text = "Thưởng";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(968, 100);
            label4.Name = "label4";
            label4.Size = new Size(75, 25);
            label4.TabIndex = 33;
            label4.Text = "Phụ cấp";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(566, 156);
            label1.Name = "label1";
            label1.Size = new Size(122, 25);
            label1.TabIndex = 32;
            label1.Text = "Lương cơ bản";
            // 
            // txtTenNV
            // 
            txtTenNV.Enabled = false;
            txtTenNV.Location = new Point(265, 100);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.ReadOnly = true;
            txtTenNV.Size = new Size(248, 31);
            txtTenNV.TabIndex = 31;
            txtTenNV.TextChanged += txtTenNV_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(115, 103);
            label3.Name = "label3";
            label3.Size = new Size(119, 25);
            label3.TabIndex = 30;
            label3.Text = "Tên nhân viên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(115, 48);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 29;
            label2.Text = "Mã nhân viên";
            // 
            // cboMaNV
            // 
            cboMaNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboMaNV.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboMaNV.FormattingEnabled = true;
            cboMaNV.Location = new Point(264, 48);
            cboMaNV.Name = "cboMaNV";
            cboMaNV.Size = new Size(248, 33);
            cboMaNV.TabIndex = 28;
            cboMaNV.SelectedIndexChanged += cboMaNV_SelectedIndexChanged;
            cboMaNV.TextChanged += cboMaNV_TextChanged;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Location = new Point(261, 221);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(252, 31);
            txtTimKiem.TabIndex = 52;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Location = new Point(83, 221);
            label10.Name = "label10";
            label10.Size = new Size(159, 25);
            label10.TabIndex = 53;
            label10.Text = "Tìm kiếm theo tên:";
            // 
            // ucTinhLuong
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "ucTinhLuong";
            Size = new Size(1295, 805);
            Load += ucTinhLuong_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNgayCongThucTe).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNgayNghiKhongPhep).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoNgayTangCa).EndInit();
            ResumeLayout(false);
        }

        private void dgvLuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLuong.Rows[e.RowIndex];

                // Kiểm tra nếu ô MaNV hoặc ThangNam bị null thì thoát hàm để tránh lỗi
                if (row.Cells["MaNV"].Value == null || row.Cells["ThangNam"].Value == null) return;

                // 1. Đưa dữ liệu lên các ô nhập liệu
                cboMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtTenNV.Text = row.Cells["HoTen"].Value?.ToString() ?? "";

                // Xử lý ngày tháng an toàn
                string thangNamStr = row.Cells["ThangNam"].Value.ToString().Trim();
                if (!string.IsNullOrEmpty(thangNamStr))
                {
                    // Thử ép kiểu, nếu thành công thì gán vào DateTimePicker
                    if (DateTime.TryParseExact(thangNamStr, "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                    {
                        dtpThangNam.Value = parsedDate;
                    }
                }

                // Đưa các số liệu khác lên (Dùng TryParse để tránh lỗi format số)
                nudSoNgayTangCa.Value = Convert.ToDecimal(row.Cells["SoNgayTangCa"].Value ?? 0);
                nudNgayNghiKhongPhep.Value = Convert.ToDecimal(row.Cells["SoNgayNghiKhongPhep"].Value ?? 0);

                txtLuongCoBan.Text = row.Cells["LuongCoBan"].Value?.ToString() ?? "0";
                txtPhuCap.Text = row.Cells["PhuCap"].Value?.ToString() ?? "0";
                txtThuong.Text = row.Cells["Thuong"].Value?.ToString() ?? "0";

                // 2. Thiết lập trạng thái điều khiển
                cboMaNV.Enabled = false;
                dtpThangNam.Enabled = false;
                isSelected = true;
            }
        }

        #endregion

        private Panel panel1;
        private DataGridView dgvLuong;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Label label1;
        private TextBox txtTenNV;
        private Label label3;
        private Label label2;
        private ComboBox cboMaNV;
        private Label label7;
        private Label label6;
        private Button btnXuatExcel;
        private Button btnLamMoi;
        private Button btnSua;
        private Button btnXoa;
        private DateTimePicker dtpThangNam;
        private NumericUpDown nudSoNgayTangCa;
        private TextBox txtThuong;
        private TextBox txtPhuCap;
        private TextBox txtLuongCoBan;
        private Button btnTinhLuong;
        private NumericUpDown nudNgayNghiKhongPhep;
        private Label label8;
        private Label label9;
        private NumericUpDown numNgayCongThucTe;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn ThangNam;
        private DataGridViewTextBoxColumn SoNgayTangCa;
        private DataGridViewTextBoxColumn SoNgayNghiKhongPhep;
        private DataGridViewTextBoxColumn LuongCoBan;
        private DataGridViewTextBoxColumn PhuCap;
        private DataGridViewTextBoxColumn Thuong;
        private DataGridViewTextBoxColumn TongLuong;
        private DataGridViewTextBoxColumn SoNgayCongThucTe;
        private TextBox txtTimKiem;
        private Label label10;
    }
}
