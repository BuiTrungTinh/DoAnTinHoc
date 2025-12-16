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
    public partial class QLNhanVien : Form
    {
        public QLNhanVien()
        {
            InitializeComponent();
        }
        private XuLyNhanVien xuLyNhanVien;

        private void QLNhanVien_Load(object sender, EventArgs e)
        {
            xuLyNhanVien = new XuLyNhanVien();
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
            radNam.Checked = true;
            hienDSNhanVien();
        }
        private void hienDSNhanVien()
        {
            dgvNhanVien.DataSource=xuLyNhanVien.LayDanhSachNhanVien().Values.ToList();
        }
        private void hienDSNhanVienMoi(Dictionary<string, NhanVien> dsMoi)
        {
            dgvNhanVien.DataSource=xuLyNhanVien.LayDanhSachNhanVienMoi(dsMoi).Values.ToList();
        }
        private void taonv(NhanVien n)
        {
            n.MaNV = txtMaNV.Text;
            n.TenNV = txtTenNV.Text;
            n.NgaySinh=dateNgaySinh.Value;
            n.SoDienThoai= txtSoDienThoai.Text;
            n.GioiTinh= radNam.Checked;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            NhanVien n = new NhanVien();
            taonv(n);
            if (xuLyNhanVien.themNhanVien(n))
            {
                MessageBox.Show("Thêm nhân viên thành công!");
                hienDSNhanVien();

            }
            else MessageBox.Show("Mã nhân viên "+n.MaNV+" đã tồn tại. Không thể thêm.");

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaNV.Text;
            if (xuLyNhanVien.kiemtraMaNV(ma))
            {
                NhanVien n = new NhanVien();
                taonv(n);
                if (xuLyNhanVien.suaNhanVien(n))
                {
                    MessageBox.Show("Sửa nhân viên thành công!");
                    hienDSNhanVien();
                }
                else
                {
                    MessageBox.Show("Lỗi: Không thể sửa nhân viên có mã " + ma + ".");
                }
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maNhanVienCanXoa = dgvNhanVien.CurrentRow.Cells[0].Value.ToString();
            DialogResult ketqua = MessageBox.Show(
                "Bạn có muốn xoá nhân viên có mã " + maNhanVienCanXoa + " này?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (ketqua==DialogResult.Yes)
            {
                if (xuLyNhanVien.xoaNhanVien(maNhanVienCanXoa))
                {
                    hienDSNhanVien();
                    MessageBox.Show(
                        "Đã xoá nhân viên có mã " + maNhanVienCanXoa + " thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi: Không tìm thấy nhân viên có mã " + maNhanVienCanXoa + " trong danh sách.",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

        }

        private void btnTimKiemNV_Click(object sender, EventArgs e)
        {
            string searchTenNV = txtTimKiemNV.Text;
            Dictionary<string, NhanVien> dsTimKiem = xuLyNhanVien.TimKiemNhanVienTheoTen(searchTenNV);
            if (dsTimKiem!=null)
            {
                hienDSNhanVienMoi(dsTimKiem);
            }
            else MessageBox.Show("Không tìm thấy nhân viên với tên " + searchTenNV);

        }

        private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = (DataGridView)sender;
            if (grid.Columns[e.ColumnIndex].Name == "GioiTinh")
            {
                if (e.Value is bool)
                {
                    bool value = (bool)e.Value;
                    e.Value = (value) ? "Nam" : "Nữ";
                    e.FormattingApplied = true;
                }
            }

        }

        private void dgvNhanVien_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            txtMaNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
            txtTenNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells["TenNV"].Value.ToString();
            radNam.Checked = Convert.ToBoolean(dgvNhanVien.Rows[e.RowIndex].Cells["GioiTinh"].Value);
            if (radNam.Checked==false)
                radNu.Checked=true;
            dateNgaySinh.Value = Convert.ToDateTime(dgvNhanVien.Rows[e.RowIndex].Cells["NgaySinh"].Value.ToString());
            txtSoDienThoai.Text = dgvNhanVien.Rows[e.RowIndex].Cells["SoDienThoai"].Value.ToString();
        }
    }
}
