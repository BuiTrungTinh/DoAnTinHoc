using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    [Serializable]
    public class HocVien
    {
        private string maHV;
        private string tenHV;
        private string emailHV;
        private string diaChi;
        private string sdt;
        private bool gioitinh;
        private DateTime ngaysinh;
        public string MaHocVien
        {
            get { return maHV; }
            set { maHV = value; }
        }
        public string tenHocVien
        {
            get { return tenHV; }
            set { tenHV = value; }
        }
        public string EmailHocVien
        {
            get { return emailHV; }
            set { emailHV = value; }
        }
        public string SoDienThoai
        {
            get { return sdt; }
            set { sdt = value; }
        }
        public string diaChiHocVien
        {
            get { return diaChi; }
            set { diaChi = value; }
        }
        public bool GioiTinh
        {
            get { return gioitinh; }
            set { gioitinh = value; }
        }
        public DateTime NgaySinh
        {
            get { return ngaysinh; }
            set { ngaysinh = value; }
        }
        public HocVien()
        {
            MaHocVien="";
            tenHocVien="";
            EmailHocVien="";
            diaChiHocVien="";
            SoDienThoai="";
            GioiTinh=true;
            NgaySinh=DateTime.Now;
        }
        public HocVien(string maHV, string tenHV, string emailHV, string diaChi, string sdt, bool gioitinh, DateTime ngaysinh)
        {
            MaHocVien=maHV;
            tenHocVien=tenHV;
            EmailHocVien=emailHV;
            diaChiHocVien = diaChi;
            SoDienThoai=sdt;
            GioiTinh=gioitinh;
            NgaySinh=ngaysinh;
        }
    }
}
