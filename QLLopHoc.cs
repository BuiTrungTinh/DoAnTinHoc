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
    public partial class QLLopHoc : Form
    {
        public QLLopHoc()
        {
            InitializeComponent();
            xuLyLopHoc = new XuLyLopHoc();

        }
        public XuLyLopHoc xuLyLopHoc;

        private void QLLopHoc_Load(object sender, EventArgs e)
        {
            Dictionary<string, LopHoc> dsLopHoc = xuLyLopHoc.LayDanhSachLopHoc();
            hienDSLopHoc(dgvLopHoc, dsLopHoc);

        }
        private void hienDSLopHoc(DataGridView dgv, Dictionary<string, LopHoc> dsLopHoc)
        {
            dgv.DataSource = null;
            dgv.DataSource= dsLopHoc.Values.ToList();
            dgv.Refresh();
        }
        private void hienDSMoi(Dictionary<string, LopHoc> dsMoi)
        {
            dgvLopHoc.DataSource = dsMoi.Values.ToList();
        }
        private void taoLopHoc(LopHoc l)
        {
            l.MaLop= txtMaLop.Text;
            l.TenLop= txtTenLop.Text;
            l.ThoiLuong= txtThoiLuong.Text;
            l.MoTa= txtMoTa.Text;
            l.HocPhi= float.Parse(txtHocPhi.Text);
        }
        private void clearTextBox()
        {
            txtMaLop.Clear();
            txtTenLop.Clear();
            txtThoiLuong.Clear();
            txtMoTa.Clear();
            txtHocPhi.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            LopHoc l = new LopHoc();
            taoLopHoc(l);
            if (xuLyLopHoc.themLopHoc(l))
            {
                hienDSLopHoc(dgvLopHoc, xuLyLopHoc.LayDanhSachLopHoc());
                clearTextBox();
                MessageBox.Show("Thêm lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Mã lớp học đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaLop.Text;
            if (xuLyLopHoc.kiemtraMaLop(ma))
            {
                LopHoc l = new LopHoc();
                taoLopHoc(l);
                if (xuLyLopHoc.suaLopHoc(l))
                {
                    hienDSLopHoc(dgvLopHoc, xuLyLopHoc.LayDanhSachLopHoc());
                    MessageBox.Show("Sửa lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else MessageBox.Show("Mã lớp học không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maLopCanXoa = dgvLopHoc.CurrentRow.Cells[0].Value.ToString();
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn xóa lớp học có mã " + maLopCanXoa + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                if (xuLyLopHoc.xoaLopHoc(maLopCanXoa))
                {
                    hienDSLopHoc(dgvLopHoc, xuLyLopHoc.LayDanhSachLopHoc());
                    clearTextBox();
                    MessageBox.Show("Đã xóa lớp học có mã " + maLopCanXoa + " thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Lỗi: Không tìm thấy lớp học có mã " + maLopCanXoa + " trong danh sách.",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string search = txtTimKiem.Text;
            Dictionary<string, LopHoc> dsMoi = xuLyLopHoc.TimKiemLopHocTheoTen(search);
            if (dsMoi!=null)
            {
                hienDSMoi(dsMoi);
            }
            else
            {
                MessageBox.Show("Không tìm thấy lớp học với tên " + search, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void dgvLopHoc_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            txtMaLop.Text = dgvLopHoc.Rows[e.RowIndex].Cells["MaLop"].Value.ToString();
            txtTenLop.Text = dgvLopHoc.Rows[e.RowIndex].Cells["TenLop"].Value.ToString();
            txtThoiLuong.Text = dgvLopHoc.Rows[e.RowIndex].Cells["ThoiLuong"].Value.ToString();
            txtHocPhi.Text = dgvLopHoc.Rows[e.RowIndex].Cells["HocPhi"].Value.ToString();
            txtMoTa.Text = dgvLopHoc.Rows[e.RowIndex].Cells["MoTa"].Value.ToString();

        }
    }
}
