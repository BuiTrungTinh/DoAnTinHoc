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
    public partial class Form1 : Form
    {
        private TruyCapDuLieu duLieu;
        public Form1()
        {
            InitializeComponent();
        }

        private void splitContainer1_Panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }
        private void picQLHV_Click(object sender, EventArgs e)
        {
            QLHocVien frm = new QLHocVien();
            frm.ShowDialog();
          
        }

        private void txtQLHV_Click(object sender, EventArgs e)
        {
            QLHocVien frm = new QLHocVien();
            frm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            QLKhoaHoc frm = new QLKhoaHoc();
            frm.ShowDialog();
        }

        private void txtQLKH_Click(object sender, EventArgs e)
        {
            QLKhoaHoc frm = new QLKhoaHoc();
            frm.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            QLLopHoc frm = new QLLopHoc();
            frm.ShowDialog();
        }

        private void txtQLLH_Click(object sender, EventArgs e)
        {
            QLLopHoc frm = new QLLopHoc();
            frm.ShowDialog();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            QLNhanVien frm = new QLNhanVien();
            frm.ShowDialog();
        }

        private void txtQLNV_Click(object sender, EventArgs e)
        {
            QLNhanVien frm = new QLNhanVien();
            frm.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            bool kq = TruyCapDuLieu.ghiFile("TrungTamTiengAnh.dat");
            if (kq == true)
                MessageBox.Show("Đã ghi file!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else MessageBox.Show("Ghi file thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TruyCapDuLieu.docFile("TrungTamTiengAnh.dat");
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            QLLop_KhoaHoc frm = new QLLop_KhoaHoc();
            frm.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            QLLop_KhoaHoc frm = new QLLop_KhoaHoc();
            frm.ShowDialog();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            QLPhieuDangKy frm = new QLPhieuDangKy();
            frm.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            QLPhieuDangKy frm = new QLPhieuDangKy();
            frm.ShowDialog();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            QLPhieuThu frm = new QLPhieuThu();
            frm.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            QLPhieuThu frm = new QLPhieuThu();
            frm.ShowDialog();
        }

        private void splitContainer2_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
