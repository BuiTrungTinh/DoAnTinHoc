using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    [Serializable]
    public class Lop_KhoaHoc
    {
        private string mal_kh, tenlkh;
        private DateTime thoigianbatdau, thoigianketthuc;
        private int sisotoida;
        private bool trangthai;
        private LopHoc cuaLopHoc;
        private KhoaHoc cuaKhoaHoc;
        public string MaL_KH
        {
            get { return mal_kh; }
            set { mal_kh=value; }
        }
        public LopHoc CuaLopHoc
        {
            get { return cuaLopHoc; }
            set { cuaLopHoc=value; }
        }
        public KhoaHoc CuaKhoaHoc
        {
            get { return cuaKhoaHoc; }
            set { cuaKhoaHoc= value; }
        }
        public string TenLopKhoaHoc
        {
            get { return tenlkh; }
            set { tenlkh=value; }
        }
        public DateTime ThoiGianBatDau
        {
            get { return thoigianbatdau; }
            set { thoigianbatdau=value; }
        }
        public DateTime ThoiGianKetThuc
        {
            get { return thoigianketthuc; }
            set { thoigianketthuc=value; }
        }
        public int SiSoToiDa
        {
            get { return sisotoida; }
            set { sisotoida=value; }
        }
        public bool TrangThai
        {
            get { return trangthai; }
            set { trangthai=value; }
        }

        public Lop_KhoaHoc()
        {
            MaL_KH="";
            CuaLopHoc=null;
            CuaKhoaHoc =null;
            TenLopKhoaHoc="";          
            ThoiGianBatDau=DateTime.Now;
            ThoiGianKetThuc=DateTime.Now;
            SiSoToiDa=0;
            TrangThai=true;       

        }
        public Lop_KhoaHoc(string mal_kh, LopHoc cuaLopHoc, KhoaHoc cuaKhoaHoc, string tenlkh
            , DateTime thoigianbatdau, DateTime thoigianketthuc, int sisotoida, bool trangthai )
        {
            MaL_KH= mal_kh;
            CuaLopHoc=cuaLopHoc;
            CuaKhoaHoc= cuaKhoaHoc;
            TenLopKhoaHoc= tenlkh;   
            ThoiGianBatDau=thoigianbatdau;
            ThoiGianKetThuc= thoigianketthuc;
            SiSoToiDa=sisotoida;
            TrangThai=trangthai;            
        }
        public float HocPhi
        {
            get { return cuaLopHoc.HocPhi; }
        }
    }
}
