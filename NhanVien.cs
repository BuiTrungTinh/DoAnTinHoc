using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    [Serializable]
    public class NhanVien
    {
        private string maNV, tenNV, sodienthoai;
        private DateTime ngaysinh;
        private bool gioitinh;
        public string MaNV
        {
            get { return maNV; }
            set { maNV = value; }
        }
        public string TenNV
        {
            get { return tenNV; }
            set { tenNV = value; }
        }
        public string SoDienThoai
        {
            get { return sodienthoai; }
            set { sodienthoai = value; }
        }
        public DateTime NgaySinh
        {
            get { return ngaysinh; }
            set { ngaysinh = value; }
        }
        public bool GioiTinh
        {
            get { return gioitinh; }
            set { gioitinh = value; }
        }
        public NhanVien()
        {
            MaNV = "";
            TenNV = "";
            SoDienThoai = "";
            NgaySinh = DateTime.Now;
            GioiTinh = true;
        }
        public NhanVien(string maNV, string tenNV, string sodienthoai, DateTime ngaysinh, bool gioitinh)
        {
            MaNV= maNV;
            TenNV = tenNV;
            SoDienThoai = sodienthoai;
            NgaySinh = ngaysinh;
            GioiTinh = gioitinh;
        }
    }
}
