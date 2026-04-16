namespace QuanLyNhanSu
{
    partial class ChamCong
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
            panel2 = new Panel();
            button2 = new Button();
            button1 = new Button();
            groupBox1 = new GroupBox();
            cboTrangThai = new ComboBox();
            btnLoc = new Button();
            numNam = new NumericUpDown();
            btnXuatExcel = new Button();
            cboThang = new ComboBox();
            dtpGioRa = new DateTimePicker();
            label9 = new Label();
            btnLamMoi = new Button();
            label8 = new Label();
            btnXoa = new Button();
            dtpGioVao = new DateTimePicker();
            btnSua = new Button();
            dtpNgayChamCong = new DateTimePicker();
            btnThem = new Button();
            txtTenNV = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cboMaNV = new ComboBox();
            ucChamCongCaNhan1 = new ucChamCongCaNhan();
            pnlNoiDungChamCong = new Panel();
            groupBox2 = new GroupBox();
            label1 = new Label();
            txtTimKiem = new TextBox();
            dgvChamCong = new DataGridView();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            pnlNoiDungChamCong.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChamCong).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1228, 46);
            panel2.TabIndex = 11;
            // 
            // button2
            // 
            button2.Location = new Point(216, 8);
            button2.Name = "button2";
            button2.Size = new Size(228, 34);
            button2.TabIndex = 1;
            button2.Text = "Chấm công cá nhân";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(32, 8);
            button1.Name = "button1";
            button1.Size = new Size(178, 34);
            button1.TabIndex = 0;
            button1.Text = "Chấm công chung";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboTrangThai);
            groupBox1.Controls.Add(btnLoc);
            groupBox1.Controls.Add(numNam);
            groupBox1.Controls.Add(btnXuatExcel);
            groupBox1.Controls.Add(cboThang);
            groupBox1.Controls.Add(dtpGioRa);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(dtpGioVao);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(dtpNgayChamCong);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtTenNV);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboMaNV);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1228, 466);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter_1;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Đi làm", "Nghỉ phép", "Không phép", "Làm nửa ngày", "Tăng ca" });
            cboTrangThai.Location = new Point(273, 223);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(248, 33);
            cboTrangThai.TabIndex = 11;
            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            // 
            // btnLoc
            // 
            btnLoc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoc.Location = new Point(919, 245);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(112, 36);
            btnLoc.TabIndex = 4;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // numNam
            // 
            numNam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numNam.Location = new Point(964, 173);
            numNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNam.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(115, 31);
            numNam.TabIndex = 3;
            numNam.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Bottom;
            btnXuatExcel.Cursor = Cursors.IBeam;
            btnXuatExcel.Location = new Point(976, 400);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(112, 34);
            btnXuatExcel.TabIndex = 13;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // cboThang
            // 
            cboThang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboThang.FormattingEnabled = true;
            cboThang.Location = new Point(964, 116);
            cboThang.Name = "cboThang";
            cboThang.Size = new Size(115, 33);
            cboThang.TabIndex = 2;
            // 
            // dtpGioRa
            // 
            dtpGioRa.Anchor = AnchorStyles.Top;
            dtpGioRa.Format = DateTimePickerFormat.Time;
            dtpGioRa.Location = new Point(664, 172);
            dtpGioRa.Name = "dtpGioRa";
            dtpGioRa.ShowUpDown = true;
            dtpGioRa.Size = new Size(158, 31);
            dtpGioRa.TabIndex = 10;
            dtpGioRa.ValueChanged += dtpGioRa_ValueChanged;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Location = new Point(879, 178);
            label9.Name = "label9";
            label9.Size = new Size(50, 25);
            label9.TabIndex = 1;
            label9.Text = "Năm";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Bottom;
            btnLamMoi.Cursor = Cursors.IBeam;
            btnLamMoi.Location = new Point(790, 400);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 34);
            btnLamMoi.TabIndex = 12;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Location = new Point(879, 121);
            label8.Name = "label8";
            label8.Size = new Size(61, 25);
            label8.TabIndex = 0;
            label8.Text = "Tháng";
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom;
            btnXoa.Cursor = Cursors.IBeam;
            btnXoa.Location = new Point(604, 400);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // dtpGioVao
            // 
            dtpGioVao.Anchor = AnchorStyles.Top;
            dtpGioVao.Format = DateTimePickerFormat.Time;
            dtpGioVao.Location = new Point(664, 120);
            dtpGioVao.Name = "dtpGioVao";
            dtpGioVao.ShowUpDown = true;
            dtpGioVao.Size = new Size(158, 31);
            dtpGioVao.TabIndex = 9;
            dtpGioVao.ValueChanged += dtpGioVao_ValueChanged;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom;
            btnSua.Cursor = Cursors.IBeam;
            btnSua.Location = new Point(418, 400);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 10;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // dtpNgayChamCong
            // 
            dtpNgayChamCong.Format = DateTimePickerFormat.Short;
            dtpNgayChamCong.Location = new Point(302, 272);
            dtpNgayChamCong.Name = "dtpNgayChamCong";
            dtpNgayChamCong.Size = new Size(246, 31);
            dtpNgayChamCong.TabIndex = 8;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom;
            btnThem.Cursor = Cursors.IBeam;
            btnThem.Location = new Point(232, 400);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 34);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(273, 176);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.ReadOnly = true;
            txtTenNV.Size = new Size(217, 31);
            txtTenNV.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(149, 228);
            label7.Name = "label7";
            label7.Size = new Size(89, 25);
            label7.TabIndex = 6;
            label7.Text = "Trạng thái";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Location = new Point(571, 172);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 5;
            label6.Text = "Giờ ra";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Location = new Point(564, 126);
            label5.Name = "label5";
            label5.Size = new Size(73, 25);
            label5.TabIndex = 4;
            label5.Text = "Giờ vào";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(149, 278);
            label4.Name = "label4";
            label4.Size = new Size(147, 25);
            label4.TabIndex = 3;
            label4.Text = "Ngày chấm công";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(149, 178);
            label3.Name = "label3";
            label3.Size = new Size(119, 25);
            label3.TabIndex = 2;
            label3.Text = "Tên nhân viên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(149, 128);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 1;
            label2.Text = "Mã nhân viên";
            // 
            // cboMaNV
            // 
            cboMaNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboMaNV.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboMaNV.FormattingEnabled = true;
            cboMaNV.Location = new Point(273, 127);
            cboMaNV.Name = "cboMaNV";
            cboMaNV.Size = new Size(217, 33);
            cboMaNV.TabIndex = 0;
            cboMaNV.SelectedIndexChanged += cboMaNV_SelectedIndexChanged;
            cboMaNV.TextChanged += cboMaNV_TextChanged;
            // 
            // ucChamCongCaNhan1
            // 
            ucChamCongCaNhan1.Dock = DockStyle.Fill;
            ucChamCongCaNhan1.Location = new Point(0, 0);
            ucChamCongCaNhan1.Name = "ucChamCongCaNhan1";
            ucChamCongCaNhan1.Size = new Size(1228, 802);
            ucChamCongCaNhan1.TabIndex = 14;
            ucChamCongCaNhan1.Visible = false;
            ucChamCongCaNhan1.Load += ucChamCongCaNhan1_Load;
            // 
            // pnlNoiDungChamCong
            // 
            pnlNoiDungChamCong.Controls.Add(groupBox2);
            pnlNoiDungChamCong.Controls.Add(groupBox1);
            pnlNoiDungChamCong.Dock = DockStyle.Fill;
            pnlNoiDungChamCong.Location = new Point(0, 0);
            pnlNoiDungChamCong.Name = "pnlNoiDungChamCong";
            pnlNoiDungChamCong.Size = new Size(1228, 802);
            pnlNoiDungChamCong.TabIndex = 12;
            pnlNoiDungChamCong.Paint += panel1_Paint;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtTimKiem);
            groupBox2.Controls.Add(dgvChamCong);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 466);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1228, 336);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(586, -1);
            label1.Name = "label1";
            label1.Size = new Size(159, 25);
            label1.TabIndex = 25;
            label1.Text = "Tìm kiếm theo tên:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top;
            txtTimKiem.Location = new Point(790, -4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(150, 31);
            txtTimKiem.TabIndex = 24;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // dgvChamCong
            // 
            dgvChamCong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvChamCong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChamCong.BorderStyle = BorderStyle.Fixed3D;
            dgvChamCong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChamCong.Location = new Point(3, 27);
            dgvChamCong.Name = "dgvChamCong";
            dgvChamCong.RowHeadersWidth = 62;
            dgvChamCong.Size = new Size(1222, 458);
            dgvChamCong.TabIndex = 0;
            dgvChamCong.CellClick += dgvChamCong_CellClick;
            dgvChamCong.DataBindingComplete += dgvChamCong_DataBindingComplete;
            // 
            // ChamCong
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(ucChamCongCaNhan1);
            Controls.Add(pnlNoiDungChamCong);
            Name = "ChamCong";
            Size = new Size(1228, 802);
            Load += ChamCong_Load;
            panel2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            pnlNoiDungChamCong.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChamCong).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private GroupBox groupBox1;
        private ComboBox cboTrangThai;
        private DateTimePicker dtpGioRa;
        private DateTimePicker dtpGioVao;
        private DateTimePicker dtpNgayChamCong;
        private TextBox txtTenNV;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cboMaNV;
        private Button btnLoc;
        private NumericUpDown numNam;
        private ComboBox cboThang;
        private Label label9;
        private Label label8;
        private Panel pnlNoiDungChamCong;
        private Button btnXuatExcel;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button button2;
        private Button button1;
        private DataGridView dgvChamCong;
        private ucChamCongCaNhan ucChamCongCaNhan1;
        private GroupBox groupBox2;
        private Label label1;
        private TextBox txtTimKiem;
    }
}
