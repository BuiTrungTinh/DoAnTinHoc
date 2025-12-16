using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    public class XuLyLop_KhoaHoc
    {
        private Dictionary<string, Lop_KhoaHoc> dicL_KH;
        private Dictionary<string, LopHoc> dicLH;
        private Dictionary<string, KhoaHoc> dicKH;
        public XuLyLop_KhoaHoc()
        {
            dicL_KH= new Dictionary<string, Lop_KhoaHoc> ();
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
            this.dicL_KH= duLieu.layDSLopKhoaHoc();
            this.dicLH=duLieu.LayDanhSachLopHoc();
            this.dicKH=duLieu.LayDanhSachKhoaHoc();
        }
        public Dictionary<string, LopHoc> getDanhSachLopHoc()
        {
            return dicLH;
        }
        public Dictionary<string, KhoaHoc> getDanhSachKhoaHoc()
        {
            return dicKH;
        }
        public XuLyLop_KhoaHoc(Dictionary<string, Lop_KhoaHoc> dicL_KH)
        {
            this.dicL_KH=dicL_KH;
        }
        public Dictionary<string, Lop_KhoaHoc> dsLop_KhoaHoc
        {
            get { return dicL_KH;}
        }
        public bool kiemTraMaLop_KhoaHoc(string maLopKhoaHoc)
        {
            return dicL_KH.ContainsKey(maLopKhoaHoc);
        }
        public bool themLopKhoaHoc(Lop_KhoaHoc l)
        {
            if (this.dicL_KH.ContainsKey(l.MaL_KH))
                return false;
            else
            {
                dicL_KH.Add(l.MaL_KH, l);
                return true;
            }
        }
        public bool suaLopKhoaHoc(Lop_KhoaHoc l)
        {
            if (this.dicL_KH.ContainsKey(l.MaL_KH))
            {
                dicL_KH[l.MaL_KH]=l;
                return true;
            }
            return false;
        }
        public bool xoaLopKhoaHoc(string maLKH)
        {
            if (this.dicL_KH.ContainsKey(maLKH))
            {
                dicL_KH.Remove(maLKH);
                return true;
            }
            return false;
        }
        public Dictionary<string, Lop_KhoaHoc> timLopKhoaHocTheoTenLopHoc(string tenLKH)
        {
            Dictionary<string, Lop_KhoaHoc> dsTimThay = new Dictionary<string, Lop_KhoaHoc>();
            string ten = tenLKH.ToLower();
            foreach(Lop_KhoaHoc l in dicL_KH.Values)
            {
                if (l.TenLopKhoaHoc.ToLower().Contains(ten))
                    dsTimThay.Add(l.MaL_KH, l);
            }
            return dsTimThay;
        }
        public Dictionary<string, Lop_KhoaHoc> layDSLopKhoaHoc()
        {
            return dicL_KH;
        }
        public Dictionary<string, Lop_KhoaHoc> LayDSLopKhoaHocMoi(Dictionary<string, Lop_KhoaHoc> dsMoi)
        {
            return dsMoi;
        }
    }
}
