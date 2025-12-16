using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    [Serializable]
    public class LopHoc
    {
        private string malop, tenlop, thoiluong, mota;
        private float hocphi;
        public string MaLop { get { return malop; } set { malop= value; } }
        public string TenLop { get { return tenlop; } set { tenlop = value; } }
        public string ThoiLuong { get { return thoiluong; } set { thoiluong = value; } }
        public string MoTa { get { return mota; } set { mota = value; } }
        public float HocPhi { get { return hocphi; } set { hocphi = value; } }
        public LopHoc()
        {
            MaLop="";
            TenLop="";
            ThoiLuong="";
            MoTa="";
            HocPhi=0;
        }
        public LopHoc(string malop, string tenlop, string thoiluong, string mota, float hocphi)
        {
            MaLop = malop;
            TenLop = tenlop;
            ThoiLuong = thoiluong;
            MoTa = mota;
            HocPhi = hocphi;
        }
    }
}
