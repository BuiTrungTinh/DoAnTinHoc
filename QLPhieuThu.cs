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
    public partial class QLPhieuThu : Form
    {
        private XuLyPhieuThu xulyPhieuThu;
        public QLPhieuThu()
        {
            InitializeComponent();
        }

        private void QLPhieuThu_Load(object sender, EventArgs e)
        {
            xulyPhieuThu = new XuLyPhieuThu();
            hienDSHocVien(cboHocVien, xulyPhieuThu.hienDSHocVien());
            hienDSNhanVien(cboNhanVien, xulyPhieuThu.hienDSNhanVien());
            hienDSPhieuDangKy(cboPDK, xulyPhieuThu.layDSPhieuDangKy());
            hienDSPhieuThu(dgvPhieuThu, xulyPhieuThu.LayDSPhieuThu());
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
        private void hienDSPhieuDangKy(ComboBox comboBox, Dictionary<string, PhieuDangKy> ds)
        {
            comboBox.DisplayMember = "MaPDK";
            comboBox.ValueMember = "MaPDK";
            comboBox.DataSource = ds.Values.ToList();
        }
        private void hienDSPhieuThu(DataGridView dgv, Dictionary<string, PhieuThu> ds)
        {
            dgv.DataSource=null;
            dgv.DataSource=ds.Values.ToList();
            dgv.Refresh();
        }
        private void hienDSPTMoi(Dictionary<string, PhieuThu> dsMoi)
        {
            dgvPhieuThu.DataSource=xulyPhieuThu.layDSPhieuThuMoi(dsMoi);
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            HocVien hv = new HocVien();
            hv.tenHocVien=cboHocVien.Text;
            hv.MaHocVien=cboHocVien.SelectedValue.ToString();

            NhanVien nv = new NhanVien();
            nv.TenNV=cboNhanVien.Text;
            nv.MaNV= cboNhanVien.SelectedValue.ToString();

            PhieuDangKy pdk = new PhieuDangKy();
            pdk.MaPDK=cboPDK.SelectedValue.ToString();

            PhieuThu pt = new PhieuThu(txtMaPhieuThu.Text, nv, dateNgayDong.Value, float.Parse(txtSoTienDaThu.Text), pdk);
            if (xulyPhieuThu.them(pt))
            {
                MessageBox.Show("Thêm phiếu thu thành công!");
                hienDSPhieuThu(dgvPhieuThu, xulyPhieuThu.LayDSPhieuThu());
            }
            else
            {
                MessageBox.Show("Thêm phiếu thu thất bại!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaPhieuThu.Text;
            if (xulyPhieuThu.KiemTraMaPhieuThu(ma))
            {
                HocVien hv = new HocVien();
                hv.tenHocVien=cboHocVien.Text;
                hv.MaHocVien=cboHocVien.SelectedValue.ToString();

                NhanVien nv = new NhanVien();
                nv.TenNV=cboNhanVien.Text;
                nv.MaNV= cboNhanVien.SelectedValue.ToString();

                PhieuDangKy pdk = new PhieuDangKy();
                pdk.MaPDK=cboPDK.SelectedValue.ToString();

                PhieuThu pt = new PhieuThu(txtMaPhieuThu.Text, nv, dateNgayDong.Value, float.Parse(txtSoTienDaThu.Text), pdk);
                if (xulyPhieuThu.sua(pt))
                {
                    MessageBox.Show("Sửa phiếu thu thành công!");
                    hienDSPhieuThu(dgvPhieuThu, xulyPhieuThu.LayDSPhieuThu());
                }
                else
                {
                    MessageBox.Show("Sửa phiếu thu thất bại!");
                }
            }
            else
            {
                MessageBox.Show("Mã phiếu thu không tồn tại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = dgvPhieuThu.CurrentRow.Cells[0].Value.ToString();
            DialogResult kq = MessageBox.Show("Bạn có chắc muốn xóa phiếu thu này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq== DialogResult.Yes)
            {
                if (xulyPhieuThu.xoa(ma))
                {
                    MessageBox.Show("Xóa phiếu thu thành công!");
                    hienDSPhieuThu(dgvPhieuThu, xulyPhieuThu.LayDSPhieuThu());
                }
                else
                {
                    MessageBox.Show("Xóa phiếu thu thất bại!");
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string searchMa = txtTimKiem.Text.ToLower();
            Dictionary<string, PhieuThu> ketqua = xulyPhieuThu.timPhieuThuTheoMa(searchMa);
            if (ketqua!=null)
            {
                hienDSPTMoi(ketqua);
            }
            else MessageBox.Show("Không tìm thấy phiếu thu với mã " + txtTimKiem.Text);
        }

        private void dgvPhieuThu_RowEnter(object sender, DataGridViewCellEventArgs e)
        {

            txtMaPhieuThu.Text=dgvPhieuThu.Rows[e.RowIndex].Cells["MaPhieuThu"].Value.ToString();
            var row = dgvPhieuThu.Rows[e.RowIndex];
            if (row.Cells["HocVien"].Value is HocVien hocVien)
            {
                cboHocVien.SelectedValue = hocVien.MaHocVien;
            }
            if (row.Cells["NhanVien"].Value is NhanVien nhanVien)
            {
                cboNhanVien.SelectedValue = nhanVien.MaNV;
            }

            dateNgayDong.Value= Convert.ToDateTime(dgvPhieuThu.Rows[e.RowIndex].Cells["NgayDong"].Value);
            txtSoTienDaThu.Text=dgvPhieuThu.Rows[e.RowIndex].Cells["SoTienDaThu"].Value.ToString();
            if (row.Cells["PhieuDangKy"].Value is PhieuDangKy phieuDangKy)
            {
                cboPDK.SelectedValue = phieuDangKy.MaPDK;
            }
        }

        private void dgvPhieuThu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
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
                if(grid.Columns[e.ColumnIndex].DataPropertyName == "PhieuDangKy")
                {
                    if (e.Value is PhieuDangKy pdk)
                    {
                        e.Value = pdk.MaPDK;
                        e.FormattingApplied = true;
                    }
                }
            }

        }
    }
}
