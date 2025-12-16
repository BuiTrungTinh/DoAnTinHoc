using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    public class XuLyKhoaHoc
    {
        private Dictionary<string, KhoaHoc> dicKH;
        public XuLyKhoaHoc()
        {
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
            this.dicKH = duLieu.LayDanhSachKhoaHoc();
        }
        public XuLyKhoaHoc(Dictionary<string, KhoaHoc> dicKH)
        {
            this.dicKH = dicKH;
        }
        public Dictionary<string, KhoaHoc> DsKhoaHoc
        {
            get { return dicKH; }
        }
        public bool kiemtraMaKH(string maKH)
        {
            return dicKH.ContainsKey(maKH);
        }
        public bool themKhoaHoc(KhoaHoc kh)
        {
            if (this.dicKH.ContainsKey(kh.MaKhoaHoc))
            {
                return false;
            }
            else
            {
                dicKH.Add(kh.MaKhoaHoc, kh);
                return true;
            }
        }
        public bool suaKhoaHoc(KhoaHoc kh)
        {
            if (this.dicKH.ContainsKey(kh.MaKhoaHoc))
            {
                dicKH[kh.MaKhoaHoc] = kh;
                return true;
            }
            return false;
        }
        public bool xoaKhoaHoc(string maKH)
        {
            if (this.dicKH.ContainsKey(maKH))
            {
                dicKH.Remove(maKH);
                return true;
            }
            return false;
        }
        public Dictionary<string, KhoaHoc> TimKiemKhoaHocTheoTen(string tenkh)
        {
            Dictionary<string, KhoaHoc> ketqua = new Dictionary<string, KhoaHoc>();
            string tenkhLower = tenkh.ToLower();
            foreach (KhoaHoc kh in dicKH.Values)
            {
                if (kh.TenKhoaHoc.ToLower().Contains(tenkhLower))
                {
                    ketqua.Add(kh.MaKhoaHoc, kh);
                }
            }
            return ketqua;
        }
        public Dictionary<string, KhoaHoc> LayDanhSachKhoaHoc()
        {
            return dicKH;
        }
        public Dictionary<string, KhoaHoc> LayDanhSachKhoaHocMoi(Dictionary<string, KhoaHoc> dsMoi)
        {
            return dsMoi;
        }
    }
}
