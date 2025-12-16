namespace DoAnTinHoc_2
{
    partial class QLPhieuDangKy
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
            this.btnXoaLopHoc = new System.Windows.Forms.Button();
            this.cbLopKhoaHoc = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnChonLop = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.txtHocPhi = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbHocVien = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbNhanVien = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvPhieuDangKy = new System.Windows.Forms.DataGridView();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.txtThanhTien = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.dateNgayLapPhieu = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMaPhieu = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.dgvChiTietDangKy = new System.Windows.Forms.DataGridView();
            this.Lop_KhoaHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenLopKhoaHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaLopHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaKhoaHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaPDK = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayLapPhieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HocVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DSChiTiet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuDangKy)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDangKy)).BeginInit();
            this.SuspendLayout();
            // 
            // btnXoaLopHoc
            // 
            this.btnXoaLopHoc.Location = new System.Drawing.Point(464, 244);
            this.btnXoaLopHoc.Name = "btnXoaLopHoc";
            this.btnXoaLopHoc.Size = new System.Drawing.Size(125, 38);
            this.btnXoaLopHoc.TabIndex = 82;
            this.btnXoaLopHoc.Text = "Xoá lớp học";
            this.btnXoaLopHoc.UseVisualStyleBackColor = true;
            this.btnXoaLopHoc.Click += new System.EventHandler(this.btnXoaLopHoc_Click);
            // 
            // cbLopKhoaHoc
            // 
            this.cbLopKhoaHoc.FormattingEnabled = true;
            this.cbLopKhoaHoc.Location = new System.Drawing.Point(120, 167);
            this.cbLopKhoaHoc.Name = "cbLopKhoaHoc";
            this.cbLopKhoaHoc.Size = new System.Drawing.Size(449, 28);
            this.cbLopKhoaHoc.TabIndex = 81;
            this.cbLopKhoaHoc.SelectedIndexChanged += new System.EventHandler(this.cbLopKhoaHoc_SelectedIndexChanged);
            this.cbLopKhoaHoc.SelectedValueChanged += new System.EventHandler(this.cbLopKhoaHoc_SelectedValueChanged);
            this.cbLopKhoaHoc.Enter += new System.EventHandler(this.cbLopKhoaHoc_Enter);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(28, 170);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 20);
            this.label11.TabIndex = 80;
            this.label11.Text = "Mã L - KH";
            // 
            // btnChonLop
            // 
            this.btnChonLop.Location = new System.Drawing.Point(464, 200);
            this.btnChonLop.Name = "btnChonLop";
            this.btnChonLop.Size = new System.Drawing.Size(125, 38);
            this.btnChonLop.TabIndex = 79;
            this.btnChonLop.Text = "Chọn lớp học";
            this.btnChonLop.UseVisualStyleBackColor = true;
            this.btnChonLop.Click += new System.EventHandler(this.btnChonLop_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(42, 209);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(63, 20);
            this.label10.TabIndex = 76;
            this.label10.Text = "Học phí";
            // 
            // txtHocPhi
            // 
            this.txtHocPhi.Location = new System.Drawing.Point(120, 206);
            this.txtHocPhi.Name = "txtHocPhi";
            this.txtHocPhi.ReadOnly = true;
            this.txtHocPhi.Size = new System.Drawing.Size(120, 26);
            this.txtHocPhi.TabIndex = 77;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(102, 106);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 20);
            this.label8.TabIndex = 72;
            this.label8.Text = "Thành tiền";
            // 
            // cbHocVien
            // 
            this.cbHocVien.FormattingEnabled = true;
            this.cbHocVien.Location = new System.Drawing.Point(459, 98);
            this.cbHocVien.Name = "cbHocVien";
            this.cbHocVien.Size = new System.Drawing.Size(110, 28);
            this.cbHocVien.TabIndex = 71;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(374, 103);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 20);
            this.label7.TabIndex = 70;
            this.label7.Text = "Học viên";
            // 
            // cbNhanVien
            // 
            this.cbNhanVien.FormattingEnabled = true;
            this.cbNhanVien.Location = new System.Drawing.Point(459, 58);
            this.cbNhanVien.Name = "cbNhanVien";
            this.cbNhanVien.Size = new System.Drawing.Size(110, 28);
            this.cbNhanVien.TabIndex = 69;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(374, 63);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 20);
            this.label6.TabIndex = 68;
            this.label6.Text = "Nhân viên";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(643, 4);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(184, 20);
            this.label5.TabIndex = 67;
            this.label5.Text = "Danh mục phiếu đăng ký";
            // 
            // dgvPhieuDangKy
            // 
            this.dgvPhieuDangKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieuDangKy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaPDK,
            this.NgayLapPhieu,
            this.NhanVien,
            this.HocVien,
            this.ThanhTien,
            this.DSChiTiet});
            this.dgvPhieuDangKy.Location = new System.Drawing.Point(611, 98);
            this.dgvPhieuDangKy.Name = "dgvPhieuDangKy";
            this.dgvPhieuDangKy.RowHeadersWidth = 62;
            this.dgvPhieuDangKy.RowTemplate.Height = 28;
            this.dgvPhieuDangKy.Size = new System.Drawing.Size(521, 432);
            this.dgvPhieuDangKy.TabIndex = 66;
            this.dgvPhieuDangKy.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPhieuDangKy_CellFormatting);
            this.dgvPhieuDangKy.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuDangKy_RowEnter);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(344, 8);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(126, 26);
            this.txtTimKiem.TabIndex = 4;
            // 
            // txtThanhTien
            // 
            this.txtThanhTien.Location = new System.Drawing.Point(192, 103);
            this.txtThanhTien.Name = "txtThanhTien";
            this.txtThanhTien.ReadOnly = true;
            this.txtThanhTien.Size = new System.Drawing.Size(118, 26);
            this.txtThanhTien.TabIndex = 73;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(236, 1);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(101, 38);
            this.btnTimKiem.TabIndex = 3;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(161, 2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(69, 38);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(53, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 20);
            this.label1.TabIndex = 60;
            this.label1.Text = "Mã phiếu đăng ký";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.panel1.Controls.Add(this.txtTimKiem);
            this.panel1.Controls.Add(this.btnTimKiem);
            this.panel1.Controls.Add(this.btnXoa);
            this.panel1.Controls.Add(this.btnSua);
            this.panel1.Controls.Add(this.btnThem);
            this.panel1.Location = new System.Drawing.Point(611, 58);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(517, 41);
            this.panel1.TabIndex = 63;
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(88, 2);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(67, 38);
            this.btnSua.TabIndex = 1;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(3, 1);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(79, 38);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // dateNgayLapPhieu
            // 
            this.dateNgayLapPhieu.CustomFormat = "dd/MM/yyyy";
            this.dateNgayLapPhieu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateNgayLapPhieu.Location = new System.Drawing.Point(192, 63);
            this.dateNgayLapPhieu.Name = "dateNgayLapPhieu";
            this.dateNgayLapPhieu.Size = new System.Drawing.Size(171, 26);
            this.dateNgayLapPhieu.TabIndex = 65;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(48, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 20);
            this.label2.TabIndex = 61;
            this.label2.Text = "Ngày lập phiếu";
            // 
            // txtMaPhieu
            // 
            this.txtMaPhieu.Location = new System.Drawing.Point(192, 17);
            this.txtMaPhieu.Name = "txtMaPhieu";
            this.txtMaPhieu.Size = new System.Drawing.Size(118, 26);
            this.txtMaPhieu.TabIndex = 64;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(248, 209);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 20);
            this.label3.TabIndex = 83;
            this.label3.Text = "Số lượng";
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Location = new System.Drawing.Point(333, 206);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(120, 26);
            this.txtSoLuong.TabIndex = 84;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 247);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 20);
            this.label4.TabIndex = 85;
            this.label4.Text = "Thành tiền";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(120, 244);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(120, 26);
            this.textBox2.TabIndex = 86;
            // 
            // dgvChiTietDangKy
            // 
            this.dgvChiTietDangKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietDangKy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Lop_KhoaHoc,
            this.TenLopKhoaHoc,
            this.MaLopHoc,
            this.MaKhoaHoc,
            this.DonGia,
            this.SoLuong});
            this.dgvChiTietDangKy.Location = new System.Drawing.Point(0, 301);
            this.dgvChiTietDangKy.Name = "dgvChiTietDangKy";
            this.dgvChiTietDangKy.RowHeadersWidth = 62;
            this.dgvChiTietDangKy.RowTemplate.Height = 28;
            this.dgvChiTietDangKy.Size = new System.Drawing.Size(569, 229);
            this.dgvChiTietDangKy.TabIndex = 87;
            this.dgvChiTietDangKy.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvChiTietDangKy_CellFormatting);
            this.dgvChiTietDangKy.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTietDangKy_RowEnter);
            // 
            // Lop_KhoaHoc
            // 
            this.Lop_KhoaHoc.DataPropertyName = "Lop_KhoaHoc";
            this.Lop_KhoaHoc.HeaderText = "Mã lớp - khoá học";
            this.Lop_KhoaHoc.MinimumWidth = 8;
            this.Lop_KhoaHoc.Name = "Lop_KhoaHoc";
            this.Lop_KhoaHoc.Width = 150;
            // 
            // TenLopKhoaHoc
            // 
            this.TenLopKhoaHoc.DataPropertyName = "TenLopKhoaHoc";
            this.TenLopKhoaHoc.HeaderText = "Tên lớp - khoá học";
            this.TenLopKhoaHoc.MinimumWidth = 8;
            this.TenLopKhoaHoc.Name = "TenLopKhoaHoc";
            this.TenLopKhoaHoc.Width = 150;
            // 
            // MaLopHoc
            // 
            this.MaLopHoc.DataPropertyName = "MaLopHoc";
            this.MaLopHoc.HeaderText = "Lớp Học";
            this.MaLopHoc.MinimumWidth = 8;
            this.MaLopHoc.Name = "MaLopHoc";
            this.MaLopHoc.Width = 150;
            // 
            // MaKhoaHoc
            // 
            this.MaKhoaHoc.DataPropertyName = "MaKhoaHoc";
            this.MaKhoaHoc.HeaderText = "Khoá học";
            this.MaKhoaHoc.MinimumWidth = 8;
            this.MaKhoaHoc.Name = "MaKhoaHoc";
            this.MaKhoaHoc.Width = 150;
            // 
            // DonGia
            // 
            this.DonGia.DataPropertyName = "DonGia";
            this.DonGia.HeaderText = "Học phí";
            this.DonGia.MinimumWidth = 8;
            this.DonGia.Name = "DonGia";
            this.DonGia.Width = 150;
            // 
            // SoLuong
            // 
            this.SoLuong.DataPropertyName = "SoLuong";
            this.SoLuong.HeaderText = "Số Lượng";
            this.SoLuong.MinimumWidth = 8;
            this.SoLuong.Name = "SoLuong";
            this.SoLuong.Width = 150;
            // 
            // MaPDK
            // 
            this.MaPDK.DataPropertyName = "MaPDK";
            this.MaPDK.HeaderText = "MaPDK";
            this.MaPDK.MinimumWidth = 8;
            this.MaPDK.Name = "MaPDK";
            this.MaPDK.Width = 150;
            // 
            // NgayLapPhieu
            // 
            this.NgayLapPhieu.DataPropertyName = "NgayLapPhieu";
            this.NgayLapPhieu.HeaderText = "NgayLapPhieu";
            this.NgayLapPhieu.MinimumWidth = 8;
            this.NgayLapPhieu.Name = "NgayLapPhieu";
            this.NgayLapPhieu.Width = 150;
            // 
            // NhanVien
            // 
            this.NhanVien.DataPropertyName = "NhanVien";
            this.NhanVien.HeaderText = "NhanVien";
            this.NhanVien.MinimumWidth = 8;
            this.NhanVien.Name = "NhanVien";
            this.NhanVien.Width = 150;
            // 
            // HocVien
            // 
            this.HocVien.DataPropertyName = "HocVien";
            this.HocVien.HeaderText = "HocVien";
            this.HocVien.MinimumWidth = 8;
            this.HocVien.Name = "HocVien";
            this.HocVien.Width = 150;
            // 
            // ThanhTien
            // 
            this.ThanhTien.DataPropertyName = "ThanhTien";
            this.ThanhTien.HeaderText = "ThanhTien";
            this.ThanhTien.MinimumWidth = 8;
            this.ThanhTien.Name = "ThanhTien";
            this.ThanhTien.Width = 150;
            // 
            // DSChiTiet
            // 
            this.DSChiTiet.DataPropertyName = "DSChiTiet";
            this.DSChiTiet.HeaderText = "DSChiTiet";
            this.DSChiTiet.MinimumWidth = 8;
            this.DSChiTiet.Name = "DSChiTiet";
            this.DSChiTiet.Visible = false;
            this.DSChiTiet.Width = 150;
            // 
            // QLPhieuDangKy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1128, 524);
            this.Controls.Add(this.dgvChiTietDangKy);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtSoLuong);
            this.Controls.Add(this.btnXoaLopHoc);
            this.Controls.Add(this.cbLopKhoaHoc);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnChonLop);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtHocPhi);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cbHocVien);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cbNhanVien);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgvPhieuDangKy);
            this.Controls.Add(this.txtThanhTien);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dateNgayLapPhieu);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtMaPhieu);
            this.Name = "QLPhieuDangKy";
            this.Text = "QLPhieuDangKy";
            this.Load += new System.EventHandler(this.QLPhieuDangKy_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuDangKy)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDangKy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnXoaLopHoc;
        private System.Windows.Forms.ComboBox cbLopKhoaHoc;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnChonLop;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtHocPhi;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbHocVien;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbNhanVien;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvPhieuDangKy;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.TextBox txtThanhTien;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DateTimePicker dateNgayLapPhieu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaPhieu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DataGridView dgvChiTietDangKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn Lop_KhoaHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenLopKhoaHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaLopHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaKhoaHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaPDK;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayLapPhieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn NhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn HocVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn DSChiTiet;
    }
}