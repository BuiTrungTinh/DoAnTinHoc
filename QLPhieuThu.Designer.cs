namespace DoAnTinHoc_2
{
    partial class QLPhieuThu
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
            this.txtSoTienDaThu = new System.Windows.Forms.TextBox();
            this.txtMaPhieuThu = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSua = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dateNgayDong = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvPhieuThu = new System.Windows.Forms.DataGridView();
            this.cboPDK = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.cboHocVien = new System.Windows.Forms.ComboBox();
            this.MaPhieuThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HocVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoTienDaThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhieuDangKy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuThu)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSoTienDaThu
            // 
            this.txtSoTienDaThu.Location = new System.Drawing.Point(178, 182);
            this.txtSoTienDaThu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSoTienDaThu.Name = "txtSoTienDaThu";
            this.txtSoTienDaThu.Size = new System.Drawing.Size(206, 26);
            this.txtSoTienDaThu.TabIndex = 73;
            // 
            // txtMaPhieuThu
            // 
            this.txtMaPhieuThu.Location = new System.Drawing.Point(179, 39);
            this.txtMaPhieuThu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMaPhieuThu.Name = "txtMaPhieuThu";
            this.txtMaPhieuThu.Size = new System.Drawing.Size(66, 26);
            this.txtMaPhieuThu.TabIndex = 71;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(43, 224);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 20);
            this.label5.TabIndex = 70;
            this.label5.Text = "Mã phiếu đăng kí";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(41, 188);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 20);
            this.label3.TabIndex = 68;
            this.label3.Text = "Số tiền đã đóng";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 45);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 20);
            this.label1.TabIndex = 66;
            this.label1.Text = "Mã phiếu thu:";
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(258, 1);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(98, 31);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(446, 1);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(81, 31);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.panel1.Controls.Add(this.btnThem);
            this.panel1.Controls.Add(this.btnXoa);
            this.panel1.Controls.Add(this.btnSua);
            this.panel1.Controls.Add(this.txtTimKiem);
            this.panel1.Controls.Add(this.btnTimKiem);
            this.panel1.Location = new System.Drawing.Point(6, 300);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1084, 34);
            this.panel1.TabIndex = 76;
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(361, 1);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(79, 31);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(102, 2);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(149, 26);
            this.txtTimKiem.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnTimKiem.Location = new System.Drawing.Point(4, 1);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(92, 31);
            this.btnTimKiem.TabIndex = 0;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(57, 76);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 20);
            this.label2.TabIndex = 67;
            this.label2.Text = "Nhân viên";
            // 
            // dateNgayDong
            // 
            this.dateNgayDong.CustomFormat = "dd/MM/yyyy";
            this.dateNgayDong.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateNgayDong.Location = new System.Drawing.Point(178, 148);
            this.dateNgayDong.Name = "dateNgayDong";
            this.dateNgayDong.Size = new System.Drawing.Size(141, 26);
            this.dateNgayDong.TabIndex = 78;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(47, 150);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(115, 20);
            this.label7.TabIndex = 79;
            this.label7.Text = "Ngày đóng tiền";
            // 
            // dgvPhieuThu
            // 
            this.dgvPhieuThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieuThu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaPhieuThu,
            this.NhanVien,
            this.HocVien,
            this.NgayDong,
            this.SoTienDaThu,
            this.PhieuDangKy});
            this.dgvPhieuThu.Location = new System.Drawing.Point(-6, 334);
            this.dgvPhieuThu.Name = "dgvPhieuThu";
            this.dgvPhieuThu.RowHeadersWidth = 62;
            this.dgvPhieuThu.RowTemplate.Height = 28;
            this.dgvPhieuThu.Size = new System.Drawing.Size(1084, 196);
            this.dgvPhieuThu.TabIndex = 80;
            this.dgvPhieuThu.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPhieuThu_CellFormatting);
            this.dgvPhieuThu.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuThu_RowEnter);
            // 
            // cboPDK
            // 
            this.cboPDK.FormattingEnabled = true;
            this.cboPDK.Location = new System.Drawing.Point(179, 216);
            this.cboPDK.Name = "cboPDK";
            this.cboPDK.Size = new System.Drawing.Size(121, 28);
            this.cboPDK.TabIndex = 81;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(60, 114);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 20);
            this.label4.TabIndex = 82;
            this.label4.Text = "Học viên";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(179, 76);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(205, 28);
            this.cboNhanVien.TabIndex = 84;
            // 
            // cboHocVien
            // 
            this.cboHocVien.FormattingEnabled = true;
            this.cboHocVien.Location = new System.Drawing.Point(179, 114);
            this.cboHocVien.Name = "cboHocVien";
            this.cboHocVien.Size = new System.Drawing.Size(205, 28);
            this.cboHocVien.TabIndex = 85;
            // 
            // MaPhieuThu
            // 
            this.MaPhieuThu.DataPropertyName = "MaPhieuThu";
            this.MaPhieuThu.HeaderText = "Mã phiếu thu";
            this.MaPhieuThu.MinimumWidth = 8;
            this.MaPhieuThu.Name = "MaPhieuThu";
            this.MaPhieuThu.Width = 150;
            // 
            // NhanVien
            // 
            this.NhanVien.DataPropertyName = "NhanVien";
            this.NhanVien.HeaderText = "Nhân viên";
            this.NhanVien.MinimumWidth = 8;
            this.NhanVien.Name = "NhanVien";
            this.NhanVien.Width = 150;
            // 
            // HocVien
            // 
            this.HocVien.DataPropertyName = "HocVien";
            this.HocVien.HeaderText = "Học viên";
            this.HocVien.MinimumWidth = 8;
            this.HocVien.Name = "HocVien";
            this.HocVien.Width = 150;
            // 
            // NgayDong
            // 
            this.NgayDong.DataPropertyName = "NgayDong";
            this.NgayDong.HeaderText = "Ngày đóng tiền";
            this.NgayDong.MinimumWidth = 8;
            this.NgayDong.Name = "NgayDong";
            this.NgayDong.Width = 150;
            // 
            // SoTienDaThu
            // 
            this.SoTienDaThu.DataPropertyName = "SoTienDaThu";
            this.SoTienDaThu.HeaderText = "Số tiền đã đóng";
            this.SoTienDaThu.MinimumWidth = 8;
            this.SoTienDaThu.Name = "SoTienDaThu";
            this.SoTienDaThu.Width = 150;
            // 
            // PhieuDangKy
            // 
            this.PhieuDangKy.DataPropertyName = "PhieuDangKy";
            this.PhieuDangKy.HeaderText = "Mã phiếu đăng ký";
            this.PhieuDangKy.MinimumWidth = 8;
            this.PhieuDangKy.Name = "PhieuDangKy";
            this.PhieuDangKy.Width = 150;
            // 
            // QLPhieuThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 489);
            this.Controls.Add(this.cboHocVien);
            this.Controls.Add(this.cboNhanVien);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboPDK);
            this.Controls.Add(this.txtSoTienDaThu);
            this.Controls.Add(this.txtMaPhieuThu);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dateNgayDong);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dgvPhieuThu);
            this.Name = "QLPhieuThu";
            this.Text = "QLPhieuThu";
            this.Load += new System.EventHandler(this.QLPhieuThu_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuThu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtSoTienDaThu;
        private System.Windows.Forms.TextBox txtMaPhieuThu;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateNgayDong;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvPhieuThu;
        private System.Windows.Forms.ComboBox cboPDK;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.ComboBox cboHocVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaPhieuThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn NhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn HocVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoTienDaThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhieuDangKy;
    }
}