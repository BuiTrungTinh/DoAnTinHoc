using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    [Serializable]
    public class PhieuDangKy
    {
        private string mapdk;
        private DateTime ngaylapphieu;
        private NhanVien nhanvien;
        private HocVien hocvien;
        private Dictionary<string,ChiTietDangKy> dschitiet;
        public string MaPDK
        {
            get { return mapdk; }
            set { mapdk = value; }
        }
        public DateTime NgayLapPhieu
        {
            get { return ngaylapphieu; }
            set {  ngaylapphieu = value; }
        }
        public NhanVien NhanVien
        {
            get { return nhanvien; }
            set {  nhanvien = value; }
        }
        public HocVien HocVien
        {
            get { return  hocvien; }
            set { hocvien = value; }
        }
        public Dictionary<string, ChiTietDangKy> DSChiTiet
        {
            get { return dschitiet; }
            set { dschitiet = value; }
        }
        public PhieuDangKy()
        {
            MaPDK="";
            NgayLapPhieu= DateTime.Now;
            NhanVien= null;
            HocVien= null;
            DSChiTiet= new Dictionary<string, ChiTietDangKy>();
        }
        public PhieuDangKy(string mapdk, DateTime ngaylapphieu, NhanVien nhanvien, HocVien hocvien, Dictionary<string, ChiTietDangKy> dschitiet)
        {
            MaPDK = mapdk;
            NgayLapPhieu= ngaylapphieu;
            NhanVien= nhanvien;
            HocVien= hocvien;
            DSChiTiet= dschitiet;
        }
        private float tong()
        {
            float tong = 0;
            foreach (ChiTietDangKy ct in dschitiet.Values)
            {
                tong += ct.DonGia;
            }
            return tong;
        }
        public float ThanhTien
        {
            get
            {
                return tong();
            }
        }
        public string layTenHocVien()
        {
            return HocVien.tenHocVien.ToString();
        }
    }
}
