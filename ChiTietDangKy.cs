using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{    
    public class ChiTietDangKy
    {
        private Lop_KhoaHoc lopkhoahoc;
        private int soluong;
        public Lop_KhoaHoc Lop_KhoaHoc
        {
            get { return lopkhoahoc; }
            set { lopkhoahoc = value; }
        }
        public string TenLopKhoaHoc
        {
            get { return lopkhoahoc.TenLopKhoaHoc; }
            set { lopkhoahoc.TenLopKhoaHoc=value; }
        }
        public string MaLopHoc
        {
            get { return lopkhoahoc.CuaLopHoc.MaLop; }
            set { lopkhoahoc.CuaLopHoc.MaLop=value; }
        }
        public string MaKhoaHoc
        {
            get { return lopkhoahoc.CuaKhoaHoc.MaKhoaHoc; }
            set { lopkhoahoc.CuaKhoaHoc.MaKhoaHoc=value; }
        }
        public float DonGia
        {
            get { return lopkhoahoc.CuaLopHoc.HocPhi; }
            set { lopkhoahoc.CuaLopHoc.HocPhi = value; }
        }                
        public int SoLuong
        {
            get { return soluong; }
            set { soluong = value; }
        }
        public ChiTietDangKy()
        {
            SoLuong=0;
            Lop_KhoaHoc=null;
        }
        public ChiTietDangKy( Lop_KhoaHoc lopkhoahoc, int soluong)
        {
            Lop_KhoaHoc=lopkhoahoc;
            SoLuong=soluong;
        }
    }
}
