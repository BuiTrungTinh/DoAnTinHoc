using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    [Serializable]
    public class PhieuThu
    {
        private string maphieuthu;
        private float sotiendathu;
        private DateTime ngaydong;
        private NhanVien nhanvien;
        private PhieuDangKy pdk;
        public string MaPhieuThu
        {
            get { return this.maphieuthu; }
            set { maphieuthu = value; }
        }
        public float SoTienDaThu
        {
            get { return sotiendathu; }
            set { sotiendathu = value;}
        }
        public DateTime NgayDong
        {
            get { return ngaydong;}
            set { ngaydong = value; }
        
        }
        public NhanVien NhanVien
        {
            get { return nhanvien;}
            set { nhanvien = value;}
        }
        public PhieuDangKy PhieuDangKy
        {
            get { return pdk; }
            set { pdk = value; }
        }
        public PhieuThu()
        {
            MaPhieuThu="";
            NhanVien=null;
            NgayDong = DateTime.Now;
            SoTienDaThu=0;          
            PhieuDangKy=null;
        }
        public PhieuThu(string maphieuthu, NhanVien nhanvien, DateTime ngaydong, float sotiendathu , PhieuDangKy pdk)
        {
            MaPhieuThu = maphieuthu;            
            NhanVien = nhanvien;
            NgayDong= ngaydong;
            SoTienDaThu = sotiendathu;
            PhieuDangKy= pdk;
        }
    }
}
