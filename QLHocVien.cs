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
    public partial class QLHocVien : Form
    {
        private XuLyHocVien xuLyHocVien;
        public QLHocVien()
        {
            InitializeComponent();
        }

        private void QLHocVien_Load(object sender, EventArgs e)
        {
            xuLyHocVien= new XuLyHocVien();
            radNam.Checked = true;
            hienDSHocVien();
        }
        private void hienDSHocVien()
        {
            dgvHocVien.DataSource = xuLyHocVien.layDSHocVien().Values.ToList();
        }
        private void hienDSMoi(Dictionary<string, HocVien> dsMoi)
        {
            dgvHocVien.DataSource = xuLyHocVien.layDSHocVienMoi(dsMoi).Values.ToList();
        }
        private void taoHV(HocVien n)
        {
            n.MaHocVien=txtMaHocVien.Text;
            n.tenHocVien=txtTenHocVien.Text;
            n.EmailHocVien=txtEmail.Text;
            n.diaChiHocVien = txtDiaChi.Text;
            n.SoDienThoai=txtSDT.Text;
            n.GioiTinh=radNam.Checked;
            n.NgaySinh=dateNgaySinh.Value;
        }
        private void clearTextBoxes()
        {
            txtMaHocVien.Clear();
            txtTenHocVien.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();
            radNam.Checked = true;
            dateNgaySinh.Value = DateTime.Now;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            HocVien n = new HocVien();
            taoHV(n);
            if (xuLyHocVien.themHocVien(n))
            {
                MessageBox.Show("Thêm học viên thành công!");
                hienDSHocVien();
                clearTextBoxes();
            }
            else
            {
                MessageBox.Show("Mã học viên " + n.MaHocVien + " đã tồn tại. Không thể thêm.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaHocVien.Text;
            if (xuLyHocVien.kiemtraMaHV(ma))
            {
                HocVien n = new HocVien();
                taoHV(n);
                if (xuLyHocVien.suaHocVien(n))
                {
                    MessageBox.Show("Sửa học viên thành công!");
                    hienDSHocVien();
                }
            }
            else
            {
                MessageBox.Show("Mã học viên " + txtMaHocVien.Text + " không tồn tại. Không thể sửa.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maHocVienCanXoa = dgvHocVien.CurrentRow.Cells[0].Value.ToString();
            DialogResult ketqua = MessageBox.Show(
                "Bạn có muốn xoá học viên có mã " + maHocVienCanXoa + " này?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (ketqua == DialogResult.Yes)
            {
                if (xuLyHocVien.xoaHocVien(maHocVienCanXoa))
                {
                    hienDSHocVien();
                    clearTextBoxes();

                    MessageBox.Show(
                        "Đã xoá học viên có mã " + maHocVienCanXoa + " thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi: Không tìm thấy học viên có mã " + maHocVienCanXoa + " trong danh sách.",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string search = txtTimKiem.Text.ToLower();
            Dictionary<string, HocVien> ketqua = xuLyHocVien.timHocVienTheoTen(search);
            if (ketqua!=null)
            {
                //dgvHocVien.DataSource = ketqua;
                hienDSMoi(ketqua);
            }
            else
            {
                MessageBox.Show("Không tìm thấy học viên với tên " + search);
            }
        }

        private void dgvHocVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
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
            if (dgvHocVien.Columns[e.ColumnIndex].Name == "NgaySinh" && e.Value != null)
            {
                if (e.Value is DateTime dateTimeValue)
                {
                    e.Value = dateTimeValue.ToString("dd/MM/yyyy");
                    e.FormattingApplied = true;
                }
            }
        }

        private void dgvHocVien_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            txtMaHocVien.Text = dgvHocVien.Rows[e.RowIndex].Cells["MaHocVien"].Value.ToString();
            txtTenHocVien.Text = dgvHocVien.Rows[e.RowIndex].Cells["TenHocVien"].Value.ToString();
            radNam.Checked = Convert.ToBoolean(dgvHocVien.Rows[e.RowIndex].Cells["GioiTinh"].Value);
            if (radNam.Checked==false)
                radNu.Checked=true;
            dateNgaySinh.Value = (DateTime)dgvHocVien.Rows[e.RowIndex].Cells["NgaySinh"].Value;
            txtEmail.Text=dgvHocVien.Rows[e.RowIndex].Cells["EmailHocVien"].Value.ToString();
            txtSDT.Text = dgvHocVien.Rows[e.RowIndex].Cells["SoDienThoai"].Value.ToString();
            txtDiaChi.Text = dgvHocVien.Rows[e.RowIndex].Cells["diaChiHocVien"].Value.ToString();

        }
    }
}
