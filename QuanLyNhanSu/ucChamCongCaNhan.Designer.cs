namespace QuanLyNhanSu
{
    partial class ucChamCongCaNhan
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
            dgvChamCongCaNhan = new DataGridView();
            groupBox1 = new GroupBox();
            numNgayNghiKhongPhep = new NumericUpDown();
            label11 = new Label();
            numNgayNghi = new NumericUpDown();
            numNgayCong = new NumericUpDown();
            label10 = new Label();
            label1 = new Label();
            cboTrangThai = new ComboBox();
            btnLoc = new Button();
            numNam = new NumericUpDown();
            btnXuatExcel = new Button();
            cboThang = new ComboBox();
            dtpGioRa = new DateTimePicker();
            label9 = new Label();
            btnLamMoi = new Button();
            label8 = new Label();
            dtpGioVao = new DateTimePicker();
            dtpNgayChamCong = new DateTimePicker();
            txtTenNV = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cboMaNV = new ComboBox();
            groupBox2 = new GroupBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChamCongCaNhan).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNgayNghiKhongPhep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNgayNghi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNgayCong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1228, 802);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // dgvChamCongCaNhan
            // 
            dgvChamCongCaNhan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChamCongCaNhan.Dock = DockStyle.Top;
            dgvChamCongCaNhan.Location = new Point(3, 27);
            dgvChamCongCaNhan.Name = "dgvChamCongCaNhan";
            dgvChamCongCaNhan.RowHeadersWidth = 62;
            dgvChamCongCaNhan.Size = new Size(1222, 336);
            dgvChamCongCaNhan.TabIndex = 0;
            dgvChamCongCaNhan.CellClick += dgvChamCongCaNhan_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numNgayNghiKhongPhep);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(numNgayNghi);
            groupBox1.Controls.Add(numNgayCong);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cboTrangThai);
            groupBox1.Controls.Add(btnLoc);
            groupBox1.Controls.Add(numNam);
            groupBox1.Controls.Add(btnXuatExcel);
            groupBox1.Controls.Add(cboThang);
            groupBox1.Controls.Add(dtpGioRa);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(dtpGioVao);
            groupBox1.Controls.Add(dtpNgayChamCong);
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
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter_1;
            // 
            // numNgayNghiKhongPhep
            // 
            numNgayNghiKhongPhep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numNgayNghiKhongPhep.Enabled = false;
            numNgayNghiKhongPhep.Location = new Point(1085, 185);
            numNgayNghiKhongPhep.Name = "numNgayNghiKhongPhep";
            numNgayNghiKhongPhep.Size = new Size(66, 31);
            numNgayNghiKhongPhep.TabIndex = 42;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Location = new Point(879, 187);
            label11.Name = "label11";
            label11.Size = new Size(200, 25);
            label11.TabIndex = 41;
            label11.Text = "Ngày nghỉ không phép:";
            // 
            // numNgayNghi
            // 
            numNgayNghi.Anchor = AnchorStyles.Top;
            numNgayNghi.Enabled = false;
            numNgayNghi.Location = new Point(756, 227);
            numNgayNghi.Name = "numNgayNghi";
            numNgayNghi.Size = new Size(66, 31);
            numNgayNghi.TabIndex = 40;
            // 
            // numNgayCong
            // 
            numNgayCong.Anchor = AnchorStyles.Top;
            numNgayCong.DecimalPlaces = 1;
            numNgayCong.Enabled = false;
            numNgayCong.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numNgayCong.Location = new Point(756, 181);
            numNgayCong.Name = "numNgayCong";
            numNgayCong.Size = new Size(66, 31);
            numNgayCong.TabIndex = 39;
            numNgayCong.ValueChanged += numNgayCong_ValueChanged;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top;
            label10.AutoSize = true;
            label10.Location = new Point(564, 233);
            label10.Name = "label10";
            label10.Size = new Size(149, 25);
            label10.TabIndex = 38;
            label10.Text = "Ngày nghỉ phép: ";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(564, 186);
            label1.Name = "label1";
            label1.Size = new Size(163, 25);
            label1.TabIndex = 37;
            label1.Text = "Ngày công thực tế:";
            label1.Click += label1_Click;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Enabled = false;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Đi làm", "Nghỉ phép", "Không phép", "Làm nửa ngày", "Tăng ca" });
            cboTrangThai.Location = new Point(273, 178);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(248, 33);
            cboTrangThai.TabIndex = 33;
            // 
            // btnLoc
            // 
            btnLoc.Anchor = AnchorStyles.Top;
            btnLoc.Location = new Point(376, 377);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(112, 36);
            btnLoc.TabIndex = 22;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // numNam
            // 
            numNam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numNam.Location = new Point(964, 128);
            numNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNam.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(115, 31);
            numNam.TabIndex = 20;
            numNam.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Top;
            btnXuatExcel.Cursor = Cursors.IBeam;
            btnXuatExcel.Location = new Point(543, 377);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(112, 36);
            btnXuatExcel.TabIndex = 36;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // cboThang
            // 
            cboThang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboThang.FormattingEnabled = true;
            cboThang.Location = new Point(964, 71);
            cboThang.Name = "cboThang";
            cboThang.Size = new Size(115, 33);
            cboThang.TabIndex = 19;
            // 
            // dtpGioRa
            // 
            dtpGioRa.Anchor = AnchorStyles.Top;
            dtpGioRa.Enabled = false;
            dtpGioRa.Format = DateTimePickerFormat.Time;
            dtpGioRa.Location = new Point(664, 127);
            dtpGioRa.Name = "dtpGioRa";
            dtpGioRa.ShowUpDown = true;
            dtpGioRa.Size = new Size(158, 31);
            dtpGioRa.TabIndex = 32;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Location = new Point(879, 133);
            label9.Name = "label9";
            label9.Size = new Size(50, 25);
            label9.TabIndex = 16;
            label9.Text = "Năm";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Top;
            btnLamMoi.Cursor = Cursors.IBeam;
            btnLamMoi.Location = new Point(710, 377);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 36);
            btnLamMoi.TabIndex = 35;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Location = new Point(879, 76);
            label8.Name = "label8";
            label8.Size = new Size(61, 25);
            label8.TabIndex = 15;
            label8.Text = "Tháng";
            // 
            // dtpGioVao
            // 
            dtpGioVao.Anchor = AnchorStyles.Top;
            dtpGioVao.Enabled = false;
            dtpGioVao.Format = DateTimePickerFormat.Time;
            dtpGioVao.Location = new Point(664, 75);
            dtpGioVao.Name = "dtpGioVao";
            dtpGioVao.ShowUpDown = true;
            dtpGioVao.Size = new Size(158, 31);
            dtpGioVao.TabIndex = 30;
            // 
            // dtpNgayChamCong
            // 
            dtpNgayChamCong.Enabled = false;
            dtpNgayChamCong.Format = DateTimePickerFormat.Short;
            dtpNgayChamCong.Location = new Point(302, 227);
            dtpNgayChamCong.Name = "dtpNgayChamCong";
            dtpNgayChamCong.Size = new Size(246, 31);
            dtpNgayChamCong.TabIndex = 28;
            // 
            // txtTenNV
            // 
            txtTenNV.Enabled = false;
            txtTenNV.Location = new Point(273, 131);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.ReadOnly = true;
            txtTenNV.Size = new Size(248, 31);
            txtTenNV.TabIndex = 27;
            txtTenNV.TextChanged += txtTenNV_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(149, 183);
            label7.Name = "label7";
            label7.Size = new Size(89, 25);
            label7.TabIndex = 26;
            label7.Text = "Trạng thái";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Location = new Point(564, 133);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 24;
            label6.Text = "Giờ ra";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Location = new Point(564, 81);
            label5.Name = "label5";
            label5.Size = new Size(73, 25);
            label5.TabIndex = 23;
            label5.Text = "Giờ vào";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(149, 233);
            label4.Name = "label4";
            label4.Size = new Size(147, 25);
            label4.TabIndex = 21;
            label4.Text = "Ngày chấm công";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(149, 133);
            label3.Name = "label3";
            label3.Size = new Size(119, 25);
            label3.TabIndex = 18;
            label3.Text = "Tên nhân viên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(149, 83);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 17;
            label2.Text = "Mã nhân viên";
            // 
            // cboMaNV
            // 
            cboMaNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboMaNV.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboMaNV.FormattingEnabled = true;
            cboMaNV.Location = new Point(273, 82);
            cboMaNV.Name = "cboMaNV";
            cboMaNV.Size = new Size(248, 33);
            cboMaNV.TabIndex = 14;
            cboMaNV.SelectedIndexChanged += cboMaNV_SelectedIndexChanged;
            cboMaNV.TextChanged += cboMaNV_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvChamCongCaNhan);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 466);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1228, 336);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // ucChamCongCaNhan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "ucChamCongCaNhan";
            Size = new Size(1228, 802);
            Load += ucChamCongCaNhan_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChamCongCaNhan).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNgayNghiKhongPhep).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNgayNghi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNgayCong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private Button btnLoc;
        private NumericUpDown numNam;
        private Button btnXuatExcel;
        private ComboBox cboThang;
        private DateTimePicker dtpGioRa;
        private Label label9;
        private Button btnLamMoi;
        private Label label8;
        private DateTimePicker dtpGioVao;
        private DateTimePicker dtpNgayChamCong;
        private TextBox txtTenNV;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cboMaNV;
        private DataGridView dgvChamCongCaNhan;
        private Label label1;
        private Label label10;
        private NumericUpDown numNgayNghi;
        private NumericUpDown numNgayCong;
        private ComboBox cboTrangThai;
        private Label label7;
        private NumericUpDown numNgayNghiKhongPhep;
        private Label label11;
        private GroupBox groupBox2;
    }
}
