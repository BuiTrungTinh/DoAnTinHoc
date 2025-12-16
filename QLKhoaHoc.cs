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
    public partial class QLKhoaHoc : Form
    {
        public QLKhoaHoc()
        {
            InitializeComponent();
            xuLyKhoaHoc= new XuLyKhoaHoc();

        }
        private XuLyKhoaHoc xuLyKhoaHoc;

        private void QLKhoaHoc_Load(object sender, EventArgs e)
        {
            Dictionary<string, KhoaHoc> dsKhoaHoc = xuLyKhoaHoc.LayDanhSachKhoaHoc();
            hienDSKhoaHoc(dgvKhoaHoc, dsKhoaHoc);

        }
        private void hienDSKhoaHoc(DataGridView dgv, Dictionary<string, KhoaHoc> dsKhoaHoc)
        {
            dgv.DataSource=null;
            dgv.DataSource= dsKhoaHoc.Values.ToList();
            dgv.Refresh();
        }
        private void hienDSKhoaHocMoi(Dictionary<string, KhoaHoc> dsMoi)
        {
            dgvKhoaHoc.DataSource=xuLyKhoaHoc.LayDanhSachKhoaHocMoi(dsMoi).Values.ToList();
        }
        private void taokh(KhoaHoc kh)
        {
            kh.MaKhoaHoc=txtMaKhoaHoc.Text;
            kh.TenKhoaHoc=txtTenKhoaHoc.Text;
            kh.ThoiGianBatDau=dateTGBatDau.Value;
            kh.ThoiGianKetThuc=dateTGKetThuc.Value;
        }
        private void clearTextBox()
        {
            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            dateTGBatDau.Value=DateTime.Now;
            dateTGKetThuc.Value=DateTime.Now;
        }
        private bool kiemTraNgayHopLe()
        {
            if (dateTGKetThuc.Value < dateTGBatDau.Value)
            {
                MessageBox.Show("Lỗi: Ngày kết thúc không thể nhỏ hơn ngày bắt đầu. Vui lòng kiểm tra lại.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!kiemTraNgayHopLe())
            {
                return;
            }
            KhoaHoc n = new KhoaHoc();
            taokh(n);
            if (xuLyKhoaHoc.themKhoaHoc(n))
            {
                MessageBox.Show("Thêm khoá học thành công!");
                hienDSKhoaHoc(dgvKhoaHoc, xuLyKhoaHoc.LayDanhSachKhoaHoc());
                clearTextBox();
            }
            else
            {
                clearTextBox();
                MessageBox.Show("Mã học viên "+n.MaKhoaHoc+ " đã tồn tại. Không thể thêm.");
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaKhoaHoc.Text;
            if (!kiemTraNgayHopLe())
            {
                return;
            }
            if (xuLyKhoaHoc.kiemtraMaKH(ma))
            {
                KhoaHoc kh = new KhoaHoc();
                taokh(kh);
                if (xuLyKhoaHoc.suaKhoaHoc(kh))
                {
                    MessageBox.Show("Sửa khoá học thành công!");
                    hienDSKhoaHoc(dgvKhoaHoc, xuLyKhoaHoc.LayDanhSachKhoaHoc());
                    clearTextBox();
                }
                else
                {
                    MessageBox.Show("Lỗi: Không thể sửa khoá học có mã " + kh.MaKhoaHoc + ".");
                }
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maKhoaHocCanXoa = dgvKhoaHoc.CurrentRow.Cells[0].Value.ToString();
            DialogResult ketqua = MessageBox.Show(
                "Bạn có muốn xoá khoá học có mã "+maKhoaHocCanXoa+ " này?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (ketqua == DialogResult.Yes)
            {
                if (xuLyKhoaHoc.xoaKhoaHoc(maKhoaHocCanXoa))
                {
                    hienDSKhoaHoc(dgvKhoaHoc, xuLyKhoaHoc.LayDanhSachKhoaHoc());
                    clearTextBox();
                    MessageBox.Show(
                        "Đã xoá học viên có mã "+maKhoaHocCanXoa+" thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi: Không tìm thấy khoá học có mã "+maKhoaHocCanXoa+" trong danh sách.",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string searchLower = txtTimKiem.Text.ToLower();
            Dictionary<string, KhoaHoc> ketqua = xuLyKhoaHoc.TimKiemKhoaHocTheoTen(searchLower); ;
            if (ketqua!=null)
            {
                hienDSKhoaHocMoi(ketqua);
            }
            else
            {
                MessageBox.Show("Không tìm thấy khoá học với tên " + searchLower);
            }

        }

        private void dgvKhoaHoc_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvKhoaHoc.Columns[e.ColumnIndex].Name == "ThoiGianBatDau" && e.Value != null)
            {
                // 1. Kiểm tra xem giá trị có phải là kiểu DateTime không
                if (e.Value is DateTime dateTimeValue)
                {
                    // 2. Định dạng lại giá trị hiển thị (e.Value)
                    e.Value = dateTimeValue.ToString("dd/MM/yyyy");
                    // 3. Báo hiệu rằng việc định dạng đã được xử lý xong
                    e.FormattingApplied = true;
                }
            }
            if (dgvKhoaHoc.Columns[e.ColumnIndex].Name == "ThoiGianKetThuc" && e.Value != null)
            {
                if (e.Value is DateTime dateTimeValue)
                {
                    e.Value = dateTimeValue.ToString("dd/MM/yyyy");
                    e.FormattingApplied = true;
                }
            }

        }

        private void dgvKhoaHoc_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            txtMaKhoaHoc.Text = dgvKhoaHoc.Rows[e.RowIndex].Cells["MaKhoaHoc"].Value.ToString();
            txtTenKhoaHoc.Text = dgvKhoaHoc.Rows[e.RowIndex].Cells["TenKhoaHoc"].Value.ToString();
            dateTGBatDau.Value=Convert.ToDateTime(dgvKhoaHoc.Rows[e.RowIndex].Cells["ThoiGianBatDau"].Value);
            dateTGKetThuc.Value=Convert.ToDateTime(dgvKhoaHoc.Rows[e.RowIndex].Cells["ThoiGianKetThuc"].Value);

        }
    }
}
