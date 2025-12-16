using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace DoAnTinHoc_2
{
    public class XuLyLopHoc
    {
        private Dictionary<string, LopHoc> dicLopHoc;
        public XuLyLopHoc()
        {
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao(); 
            this.dicLopHoc = duLieu.LayDanhSachLopHoc();
        }
        public XuLyLopHoc(Dictionary<string, LopHoc> dicLopHoc)
        {
            this.dicLopHoc = dicLopHoc;
        }
        public Dictionary<string, LopHoc> dsLopHoc
        {
            get { return dicLopHoc; }
        }
        public bool kiemtraMaLop(string malop)
        {
            return dicLopHoc.ContainsKey(malop);
        }
        public bool themLopHoc(LopHoc lop)
        {
            if (this.dicLopHoc.ContainsKey(lop.MaLop))
            {
                return false;
            }
            else
            {
                dicLopHoc.Add(lop.MaLop, lop);
                return true;
            }
        }
        public bool suaLopHoc(LopHoc lop)
        {
            if (this.dicLopHoc.ContainsKey(lop.MaLop))
            {
                dicLopHoc[lop.MaLop] = lop;
                return true;
            }
            return false;
        }
        public bool xoaLopHoc(string maLop)
        {
            if (this.dicLopHoc.ContainsKey(maLop))
            {
                dicLopHoc.Remove(maLop);
                return true;
            }
            return false;
        }
        public Dictionary<string, LopHoc> TimKiemLopHocTheoTen(string tenlop)
        {
            Dictionary<string, LopHoc> dsTimKiem = new Dictionary<string, LopHoc>();
            string tenlopLower = tenlop.ToLower();
            foreach (LopHoc lop in dicLopHoc.Values)
            {
                if (lop.TenLop.ToLower().Contains(tenlopLower))
                {
                    dsTimKiem.Add(lop.MaLop, lop);
                }
            }
            return dsTimKiem;
        }
        public Dictionary<string, LopHoc> LayDanhSachLopHoc()
        {
            return dicLopHoc;
        }
        public Dictionary<string, LopHoc> layDSLHMoi(Dictionary<string, LopHoc> dsMoi)
        {
            return dsMoi;
        }
    }
}
