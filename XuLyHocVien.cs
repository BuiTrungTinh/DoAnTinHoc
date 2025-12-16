using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    public class XuLyHocVien
    {
        private Dictionary<string, HocVien> dicHV;
        public XuLyHocVien()
        {
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
            this.dicHV = duLieu.layDSHocVien();
        }
        public XuLyHocVien(Dictionary<string, HocVien> dicHV)
        {
            this.dicHV = dicHV;
        }
        public Dictionary<string, HocVien> DsHocVien
        {
            get { return dicHV; }
        }

        public bool kiemtraMaHV(string maHV)
        {
            return dicHV.ContainsKey(maHV);
        }

        public bool themHocVien(HocVien hv)
        {
            if (this.dicHV.ContainsKey(hv.MaHocVien))
            {
                return false;
            }
            else
            {
                dicHV.Add(hv.MaHocVien, hv);
                return true;

            }
        }
        public bool suaHocVien(HocVien hv)
        {
            if (this.dicHV.ContainsKey(hv.MaHocVien))
            {
                dicHV[hv.MaHocVien] = hv;
                return true;
            }
            return false;
        }
        public bool xoaHocVien(string maHV)
        {
            if (this.dicHV.ContainsKey(maHV))
            {
                dicHV.Remove(maHV);
                return true;
            }
            return false;
        }
        public Dictionary<string, HocVien> timHocVienTheoTen(string tenHV)
        {
            Dictionary<string, HocVien> dsTimThay = new Dictionary<string, HocVien>();
            string tenLower = tenHV.ToLower();
            foreach (HocVien hv in dicHV.Values)
            {
                if (hv.tenHocVien.ToLower().Contains(tenHV))
                {
                    dsTimThay.Add(hv.MaHocVien, hv);
                }
            }
            return dsTimThay;
        }
        public Dictionary<string, HocVien> layDSHocVienMoi(Dictionary<string, HocVien> dsMoi)
        {
            return dsMoi;
        }
        public Dictionary<string, HocVien> layDSHocVien()
        {
            return dicHV;
        }
    }
}
