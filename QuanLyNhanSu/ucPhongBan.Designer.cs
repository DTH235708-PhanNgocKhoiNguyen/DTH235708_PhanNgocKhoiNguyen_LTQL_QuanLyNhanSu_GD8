namespace QuanLyNhanSu
{
    partial class ucPhongBan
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
            groupBox1 = new GroupBox();
            txtMoTa = new TextBox();
            label4 = new Label();
            btnThem = new Button();
            btnXuatExcel = new Button();
            btnLamMoi = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            txtHoTenNV = new TextBox();
            cboTenPB = new ComboBox();
            txtMaPB = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvPhongBan = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhongBan).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(btnXuatExcel);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(txtHoTenNV);
            groupBox1.Controls.Add(cboTenPB);
            groupBox1.Controls.Add(txtMaPB);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1228, 339);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin phòng ban";
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(276, 207);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(926, 31);
            txtMoTa.TabIndex = 54;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(129, 208);
            label4.Name = "label4";
            label4.Size = new Size(59, 25);
            label4.TabIndex = 53;
            label4.Text = "Mô tả";
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom;
            btnThem.Location = new Point(85, 280);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 34);
            btnThem.TabIndex = 52;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Bottom;
            btnXuatExcel.Location = new Point(1031, 280);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(112, 34);
            btnXuatExcel.TabIndex = 51;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Bottom;
            btnLamMoi.Location = new Point(819, 280);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 34);
            btnLamMoi.TabIndex = 50;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom;
            btnSua.Location = new Point(592, 280);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 49;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom;
            btnXoa.Location = new Point(345, 280);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 48;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // txtHoTenNV
            // 
            txtHoTenNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtHoTenNV.Location = new Point(772, 43);
            txtHoTenNV.Multiline = true;
            txtHoTenNV.Name = "txtHoTenNV";
            txtHoTenNV.ReadOnly = true;
            txtHoTenNV.Size = new Size(430, 31);
            txtHoTenNV.TabIndex = 5;
            // 
            // cboTenPB
            // 
            cboTenPB.FormattingEnabled = true;
            cboTenPB.Location = new Point(276, 125);
            cboTenPB.Name = "cboTenPB";
            cboTenPB.Size = new Size(306, 33);
            cboTenPB.TabIndex = 4;
            // 
            // txtMaPB
            // 
            txtMaPB.Enabled = false;
            txtMaPB.Location = new Point(276, 46);
            txtMaPB.Name = "txtMaPB";
            txtMaPB.ReadOnly = true;
            txtMaPB.Size = new Size(306, 31);
            txtMaPB.TabIndex = 3;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(609, 49);
            label3.Name = "label3";
            label3.Size = new Size(118, 25);
            label3.TabIndex = 2;
            label3.Text = "Họ và tên NV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(124, 128);
            label2.Name = "label2";
            label2.Size = new Size(131, 25);
            label2.TabIndex = 1;
            label2.Text = "Tên phòng ban";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(125, 49);
            label1.Name = "label1";
            label1.Size = new Size(130, 25);
            label1.TabIndex = 0;
            label1.Text = "Mã phòng ban";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvPhongBan);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 339);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1228, 463);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // dgvPhongBan
            // 
            dgvPhongBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhongBan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhongBan.Dock = DockStyle.Top;
            dgvPhongBan.Location = new Point(3, 27);
            dgvPhongBan.Name = "dgvPhongBan";
            dgvPhongBan.RowHeadersWidth = 62;
            dgvPhongBan.Size = new Size(1222, 462);
            dgvPhongBan.TabIndex = 0;
            dgvPhongBan.CellClick += dgvPhongBan_CellClick;
            // 
            // ucPhongBan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "ucPhongBan";
            Size = new Size(1228, 802);
            Load += ucPhongBan_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhongBan).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dgvPhongBan;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtHoTenNV;
        private ComboBox cboTenPB;
        private TextBox txtMaPB;
        private Button btnThem;
        private Button btnXuatExcel;
        private Button btnLamMoi;
        private Button btnSua;
        private Button btnXoa;
        private TextBox txtMoTa;
        private Label label4;
    }
}
