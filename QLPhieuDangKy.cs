using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnTinHoc_2
{
    public partial class QLPhieuDangKy : Form
    {
        private XuLyPhieuDangKy xuLyPhieuDangKy;
        private XuLyLop_KhoaHoc xulyLopKhoaHoc;
        private Dictionary<string, PhieuDangKy> dsPhieuDangKy;

        public QLPhieuDangKy()
        {
            InitializeComponent();
        }

        private void QLPhieuDangKy_Load(object sender, EventArgs e)
        {
            xuLyPhieuDangKy = new XuLyPhieuDangKy();
            xulyLopKhoaHoc = new XuLyLop_KhoaHoc();
            dsPhieuDangKy = xuLyPhieuDangKy.layDSPhieuDangKy();
            hienDSHocVien(cbHocVien, xuLyPhieuDangKy.hienDSHocVien());
            hienDSNhanVien(cbNhanVien, xuLyPhieuDangKy.hienDSNhanVien());
            hienDSLopKhoaHoc(cbLopKhoaHoc, xulyLopKhoaHoc.layDSLopKhoaHoc());
            hienDSPhieuDangKy(dgvPhieuDangKy, xuLyPhieuDangKy.layDSPhieuDangKy()); 
            txtSoLuong.Text="0";
        }
        private void hienDSHocVien(ComboBox cbo, Dictionary<string, HocVien> ds)
        {
            cbo.DisplayMember="tenHocVien";
            cbo.ValueMember="MaHocVien";
            cbo.DataSource= ds.Values.ToList();
        }
        private void hienDSNhanVien(ComboBox cbo, Dictionary<string, NhanVien> ds)
        {
            cbo.DisplayMember="TenNV";
            cbo.ValueMember="MaNV";
            cbo.DataSource= ds.Values.ToList();
        }
        private void hienDSLopKhoaHoc(ComboBox comboBox, Dictionary<string, Lop_KhoaHoc> ds)
        {
            comboBox.DisplayMember = "TenLopKhoaHoc";
            comboBox.ValueMember = "MaL_KH";
            comboBox.DataSource = ds.Values.ToList();
        }
        private void hienDSPhieuDangKy(DataGridView dgv, Dictionary<string, PhieuDangKy> ds)
        {
            dgv.DataSource=null;
            dgv.DataSource=ds.Values.ToList();
            dgv.Refresh();
        }
        private void hienDSChiTietDangKy(DataGridView dgv, Dictionary<string, ChiTietDangKy> ds)
        {
            dgv.DataSource=null;
            dgv.DataSource=ds.Values.ToList();
            dgv.Refresh();
        }
        private void hienDSPhieuDangKyMoi(Dictionary<string, PhieuDangKy> dsMoi)
        {
            dgvPhieuDangKy.DataSource= dsMoi.Values.ToList();
        }
        private void clearPhieuDangKy()
        {
            txtMaPhieu.Clear();
            cbHocVien.SelectedIndex=0;
            cbNhanVien.SelectedIndex=0;
            dateNgayLapPhieu.Value= DateTime.Now;
            cbLopKhoaHoc.SelectedIndex=0;
            txtHocPhi.Clear();
            txtThanhTien.Clear();
        }
        private void clearChiTietDangKy()
        {
            cbLopKhoaHoc.SelectedIndex=0;
            txtHocPhi.Text="0";
        }
        private Lop_KhoaHoc lkhDangChon = null;
        private PhieuDangKy pdkTam;
        private void btnThem_Click(object sender, EventArgs e)
        {
            
            HocVien hv = new HocVien();
            hv.tenHocVien=cbHocVien.Text;
            hv.MaHocVien=cbHocVien.SelectedValue.ToString();

            NhanVien nv = new NhanVien();
            nv.TenNV=cbNhanVien.Text;
            nv.MaNV= cbNhanVien.SelectedValue.ToString();

            Dictionary<string, ChiTietDangKy> dsCTDK = new Dictionary<string, ChiTietDangKy>();
            PhieuDangKy pdk = new PhieuDangKy(txtMaPhieu.Text,dateNgayLapPhieu.Value,nv,hv,dsCTDK);
            

            if (xuLyPhieuDangKy.themPhieuDangKy(pdk))
            {
                hienDSPhieuDangKy(dgvPhieuDangKy, xuLyPhieuDangKy.layDSPhieuDangKy());
                MessageBox.Show("Thêm phiếu đăng ký thành công!");
                clearPhieuDangKy();
            }
            else
            {
                MessageBox.Show("Mã phiếu đăng ký đã tồn tại. Vui lòng sử dụng mã khác.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaPhieu.Text;
            if (xuLyPhieuDangKy.kiemtraMaPDK(ma))
            {
                HocVien hv = new HocVien();
                hv.tenHocVien=cbHocVien.Text;
                hv.MaHocVien=cbHocVien.SelectedValue.ToString();

                NhanVien nv = new NhanVien();
                nv.TenNV=cbNhanVien.Text;
                nv.MaNV= cbNhanVien.SelectedValue.ToString();

                Dictionary<string, ChiTietDangKy> dsCTDK = dsPhieuDangKy[ma].DSChiTiet;
                PhieuDangKy pdk = new PhieuDangKy(ma, dateNgayLapPhieu.Value, nv, hv, dsCTDK);

                if (xuLyPhieuDangKy.suaPhieuDangKy(pdk))
                {
                    hienDSPhieuDangKy(dgvPhieuDangKy, xuLyPhieuDangKy.layDSPhieuDangKy());
                    hienDSChiTietDangKy(dgvChiTietDangKy, dsPhieuDangKy[txtMaPhieu.Text].DSChiTiet);
                    MessageBox.Show("Sửa phiếu đăng ký thành công!");
                    clearPhieuDangKy();
                }
            }
            else
            {
                MessageBox.Show("Mã phiếu đăng ký không tồn tại.");
            }

        }

        private void btnChonLop_Click(object sender, EventArgs e)
        {
            string ma = txtMaPhieu.Text;
            pdkTam = dsPhieuDangKy[ma];
            Lop_KhoaHoc lkh = cbLopKhoaHoc.SelectedItem as Lop_KhoaHoc;
            if (lkh == null) { MessageBox.Show("Chưa chọn lớp-khóa học."); return; }
            ChiTietDangKy ctdk = new ChiTietDangKy(lkh,int.Parse(txtSoLuong.Text));
            if (xuLyPhieuDangKy.themChiTietDangKy(pdkTam, ctdk))
            {
                hienDSChiTietDangKy(dgvChiTietDangKy, dsPhieuDangKy[ma].DSChiTiet);
            }
            else
            {
                MessageBox.Show("Lớp - Khóa học đã được chọn. Vui lòng chọn lớp - khóa học khác.");
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = dgvPhieuDangKy.CurrentRow.Cells[0].Value.ToString();
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu đăng ký có mã " + ma + " không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq== DialogResult.Yes)
            {
                if (xuLyPhieuDangKy.xoaPhieuDangKy(ma))
                {
                    hienDSPhieuDangKy(dgvPhieuDangKy, xuLyPhieuDangKy.layDSPhieuDangKy());
                    clearPhieuDangKy();
                    MessageBox.Show("Xóa phiếu đăng ký thành công!");
                }
                else
                {
                    MessageBox.Show("Xóa phiếu đăng ký thất bại!");
                }
            }
        }
        private void btnXoaLopHoc_Click(object sender, EventArgs e)
        {
            string ma = dgvChiTietDangKy.CurrentRow.Cells[0].Value.ToString();
            pdkTam= dsPhieuDangKy[txtMaPhieu.Text];
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn xóa chi tiết đăng ký của lớp - khoá học có mã " + ma + " không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq== DialogResult.Yes)
            {
                if (xuLyPhieuDangKy.xoaChiTietDangKy(pdkTam, ma))
                {
                    hienDSChiTietDangKy(dgvChiTietDangKy, dsPhieuDangKy[txtMaPhieu.Text].DSChiTiet);
                    clearChiTietDangKy();
                    MessageBox.Show("Xóa lớp học khỏi phiếu thành công!");
                }
                else
                {
                    MessageBox.Show("Xóa lớp học khỏi phiếu thất bại!");
                }
            }
        }
        private void dgvChiTietDangKy_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var grid = (DataGridView)sender;
/*                if (grid.Columns[e.ColumnIndex].DataPropertyName == "CuaLopHoc")
                {
                    if (e.Value is LopHoc lopHoc)
                    {
                        e.Value = lopHoc.TenLop;
                        e.FormattingApplied = true;
                    }
                }
                else if (grid.Columns[e.ColumnIndex].DataPropertyName == "CuaKhoaHoc")
                {
                    if (e.Value is KhoaHoc khoaHoc)
                    {
                        e.Value = khoaHoc.TenKhoaHoc;
                        e.FormattingApplied = true;
                    }
                }*/
                if (grid.Columns[e.ColumnIndex].DataPropertyName == "Lop_KhoaHoc")
                {
                    if (e.Value is Lop_KhoaHoc lkh)
                    {
                        e.Value = lkh.MaL_KH;
                        e.FormattingApplied = true;
                    }
                }
            }
        }
        private void dgvChiTietDangKy_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var row = dgvChiTietDangKy.Rows[e.RowIndex];
                if (row.Cells["Lop_KhoaHoc"].Value is Lop_KhoaHoc lkh)
                {
                    cbLopKhoaHoc.SelectedValue = lkh.MaL_KH;
                }
                txtSoLuong.Text= dgvChiTietDangKy.Rows[e.RowIndex].Cells["SoLuong"].Value.ToString();
                txtHocPhi.Text= dgvChiTietDangKy.Rows[e.RowIndex].Cells["DonGia"].Value.ToString();
            }
        }
        private void dgvPhieuDangKy_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var grid = (DataGridView)sender;
                if (grid.Columns[e.ColumnIndex].DataPropertyName == "HocVien")
                {
                    if (e.Value is HocVien hv)
                    {
                        e.Value = hv.tenHocVien;
                        e.FormattingApplied = true;
                    }
                }
                if (grid.Columns[e.ColumnIndex].DataPropertyName == "NhanVien")
                {
                    if (e.Value is NhanVien nv)
                    {
                        e.Value = nv.TenNV;
                        e.FormattingApplied = true;
                    }
                }
            }
        }
        private void dgvPhieuDangKy_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            txtMaPhieu.Text= dgvPhieuDangKy.Rows[e.RowIndex].Cells["MaPDK"].Value.ToString();
            var row = dgvPhieuDangKy.Rows[e.RowIndex];
            if (row.Cells["HocVien"].Value is HocVien hocVien)
            {
                cbHocVien.SelectedValue = hocVien.MaHocVien;
            }
            if (row.Cells["NhanVien"].Value is NhanVien nhanVien)
            {
                cbNhanVien.SelectedValue = nhanVien.MaNV;
            }
            dateNgayLapPhieu.Value= Convert.ToDateTime(dgvPhieuDangKy.Rows[e.RowIndex].Cells["NgayLapPhieu"].Value);
            txtThanhTien.Text =dgvPhieuDangKy.Rows[e.RowIndex].Cells["ThanhTien"].Value.ToString();
            hienDSChiTietDangKy(dgvChiTietDangKy, dsPhieuDangKy[txtMaPhieu.Text].DSChiTiet);
        }
        private void cbLopKhoaHoc_SelectedValueChanged(object sender, EventArgs e)
        {
        }
        private void cbLopKhoaHoc_Enter(object sender, EventArgs e)
        {
            
        }

        private void cbLopKhoaHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
