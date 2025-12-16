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
    public partial class QLLop_KhoaHoc : Form
    {
        public QLLop_KhoaHoc()
        {
            InitializeComponent();
        }
        public XuLyLop_KhoaHoc xuLyLopKhoaHoc;

        private void QLLop_KhoaHoc_Load(object sender, EventArgs e)
        {
            xuLyLopKhoaHoc= new XuLyLop_KhoaHoc();
            radMo.Checked=true;
            hienDSLopHoc(cbLopHoc, xuLyLopKhoaHoc.getDanhSachLopHoc());
            hienDSKhoaHoc(cbKhoaHoc, xuLyLopKhoaHoc.getDanhSachKhoaHoc());
            txtSiSo.Text=0.ToString();
            hienDSLopKhoaHoc(dgvLopKhoaHoc, xuLyLopKhoaHoc.layDSLopKhoaHoc());

        }
        private void hienDSLopKhoaHoc(DataGridView dgv, Dictionary<string, Lop_KhoaHoc> ds)
        {
            dgv.DataSource=null;
            dgv.DataSource=ds.Values.ToList();
            dgv.Refresh();
        }
        private void hienDSLKH()
        {
            dgvLopKhoaHoc.DataSource=xuLyLopKhoaHoc.layDSLopKhoaHoc().Values.ToList();
        }
        private void hienDSMoi(Dictionary<string, Lop_KhoaHoc> dsMoi)
        {
            dgvLopKhoaHoc.DataSource= dsMoi.Values.ToList();
        }
        private void hienDSLopHoc(ComboBox cbo, Dictionary<string, LopHoc> ds)
        {
            cbo.DisplayMember="TenLop";
            cbo.ValueMember="MaLop";
            cbo.DataSource= ds.Values.ToList();
        }
        private void hienDSKhoaHoc(ComboBox cbo, Dictionary<string, KhoaHoc> ds)
        {
            cbo.DisplayMember="TenKhoaHoc";
            cbo.ValueMember="MaKhoaHoc";
            cbo.DataSource=ds.Values.ToList();
        }
        private void clearTextBox()
        {
            txtMaLopKhoaHoc.Clear();
            dateEnd.Value=DateTime.Now;
            dateStart.Value=DateTime.Now;
            txtSiSo.Text="0";
            radMo.Checked=true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            //LopHoc lh = cbLopHoc.SelectedItem as LopHoc;
            //KhoaHoc kh= cbKhoaHoc.SelectedItem as KhoaHoc;
            LopHoc lh = new LopHoc();
            lh.TenLop=cbLopHoc.Text;
            lh.MaLop=cbLopHoc.SelectedValue.ToString();

            KhoaHoc kh = new KhoaHoc();
            kh.TenKhoaHoc=cbKhoaHoc.Text;
            kh.MaKhoaHoc= cbKhoaHoc.SelectedValue.ToString();

            string tenlop = lh.TenLop + " - " + kh.TenKhoaHoc;

            Lop_KhoaHoc l = new Lop_KhoaHoc(txtMaLopKhoaHoc.Text, lh, kh, tenlop, dateStart.Value, dateEnd.Value, int.Parse(txtSiSo.Text), radMo.Checked);
            //taoLopKhoaHoc(l);
            if (xuLyLopKhoaHoc.themLopKhoaHoc(l))
            {
                hienDSLKH();
                //hienDSLopKhoaHoc(dgvLopKhoaHoc, xuLyLopKhoaHoc.layDSLopKhoaHoc());
                clearTextBox();
                MessageBox.Show("Thêm thành công!", "Thông báo");
            }
            else MessageBox.Show("Mã lớp - khoá học đã tồn tài",
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaLopKhoaHoc.Text;
            if (xuLyLopKhoaHoc.kiemTraMaLop_KhoaHoc(ma))
            {
                LopHoc lh = cbLopHoc.SelectedItem as LopHoc;
                lh.TenLop=cbLopHoc.Text;
                lh.MaLop=cbLopHoc.SelectedValue.ToString();

                KhoaHoc kh = cbKhoaHoc.SelectedItem as KhoaHoc;
                kh.TenKhoaHoc=cbKhoaHoc.Text;
                kh.MaKhoaHoc= cbKhoaHoc.SelectedValue.ToString();

                string tenlop = lh.TenLop + " - " + kh.TenKhoaHoc;

                Lop_KhoaHoc l = new Lop_KhoaHoc(txtMaLopKhoaHoc.Text, lh, kh, tenlop
                    , dateStart.Value, dateEnd.Value, int.Parse(txtSiSo.Text), radMo.Checked);
                
                if (xuLyLopKhoaHoc.suaLopKhoaHoc(l))
                {
                    hienDSLKH();
                    //hienDSLopKhoaHoc(dgvLopKhoaHoc, xuLyLopKhoaHoc.layDSLopKhoaHoc());
                    MessageBox.Show("Sửa thành công!");
                }
            }
            else MessageBox.Show("Mã lớp - khoá học không tồn tại");

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maCanXoa = dgvLopKhoaHoc.CurrentRow.Cells[0].Value.ToString();
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn xóa lớp - khoá học có mã " + maCanXoa + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                if (xuLyLopKhoaHoc.xoaLopKhoaHoc(maCanXoa))
                {
                    hienDSLopKhoaHoc(dgvLopKhoaHoc, xuLyLopKhoaHoc.layDSLopKhoaHoc());
                    clearTextBox();
                    MessageBox.Show("Đã xóa lớp - khoá học có mã " + maCanXoa + " thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Lỗi: Không tìm thấy lớp - khoá học có mã " + maCanXoa + " trong danh sách.",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string search = txtTimKiem.Text.ToLower();
            Dictionary<string, Lop_KhoaHoc> ketqua = xuLyLopKhoaHoc.timLopKhoaHocTheoTenLopHoc(search);
            if (ketqua!=null)
            {
                hienDSMoi(ketqua);
            }
            else
                MessageBox.Show(
                    "Không tìm thấy lớp - khoá học nào phù hợp",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

        }
        private void dgvLopKhoaHoc_RowEnter_2(object sender, DataGridViewCellEventArgs e)
        {

            {
                txtMaLopKhoaHoc.Text= dgvLopKhoaHoc.Rows[e.RowIndex].Cells["MaL_KH"].Value.ToString();
                //cbLopHoc.SelectedItem=dgvLopKhoaHoc.Rows[e.RowIndex].Cells["CuaLopHoc"].ToString();
                ////cbKhoaHoc.SelectedItem=dgvLopKhoaHoc.Rows[e.RowIndex].Cells["CuaKhoaHoc"].Value.ToString();
                //cbKhoaHoc.SelectedItem = dgvLopKhoaHoc.Rows[e.RowIndex].Cells["CuaKhoaHoc"].ToString();
                var row = dgvLopKhoaHoc.Rows[e.RowIndex];
                if (row.Cells["CuaLopHoc"].Value is LopHoc lopHoc)
                {
                    cbLopHoc.SelectedValue = lopHoc.MaLop;
                }
                if (row.Cells["CuaKhoaHoc"].Value is KhoaHoc khoaHoc)
                {
                    cbKhoaHoc.SelectedValue = khoaHoc.MaKhoaHoc;
                }
                txtTenLop.Text= dgvLopKhoaHoc.Rows[e.RowIndex].Cells[3].Value.ToString();
                dateStart.Value= Convert.ToDateTime(dgvLopKhoaHoc.Rows[e.RowIndex].Cells["ThoiGianBatDau"].Value);
                dateEnd.Value= Convert.ToDateTime(dgvLopKhoaHoc.Rows[e.RowIndex].Cells["ThoiGianKetThuc"].Value);
                txtSiSo.Text= dgvLopKhoaHoc.Rows[e.RowIndex].Cells["SiSoToiDa"].Value.ToString();

                radMo.Checked= Convert.ToBoolean(dgvLopKhoaHoc.Rows[e.RowIndex].Cells[7].Value);
                if (radMo.Checked==false)
                {
                    radDong.Checked=true;
                }
            }
        }

        private void dgvLopKhoaHoc_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = (DataGridView)sender;
            if (grid.Columns[e.ColumnIndex].Name== "TrangThai")
            {
                if (e.Value is bool)
                {
                    bool value = (bool)e.Value;
                    e.Value = (value) ? "Mở" : "Đóng";
                    e.FormattingApplied = true;
                }
            }
            if (grid.Columns[e.ColumnIndex].DataPropertyName == "CuaLopHoc")
            {
                if (e.Value is LopHoc lopHoc)
                {
                    e.Value = lopHoc.TenLop;
                    e.FormattingApplied = true;
                }
            }
            if (grid.Columns[e.ColumnIndex].DataPropertyName == "CuaKhoaHoc")
            {
                if (e.Value is KhoaHoc khoaHoc)
                {
                    e.Value = khoaHoc.TenKhoaHoc;
                    e.FormattingApplied = true;
                }
            }
    

            if (dgvLopKhoaHoc.Columns[e.ColumnIndex].Name == "ThoiGianBatDau" && e.Value != null)
            {
                if (e.Value is DateTime dateTimeValue)
                {
                    e.Value = dateTimeValue.ToString("dd/MM/yyyy");
                    e.FormattingApplied = true;
                }
            }
            if (dgvLopKhoaHoc.Columns[e.ColumnIndex].Name == "ThoiGianKetThuc" && e.Value != null)
            {
                if (e.Value is DateTime dateTimeValue)
                {
                    e.Value = dateTimeValue.ToString("dd/MM/yyyy");
                    e.FormattingApplied = true;
                }
            }

        }
    }
}
