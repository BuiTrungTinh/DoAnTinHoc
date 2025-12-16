using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    public class XuLyPhieuDangKy
    {
        private Dictionary<string, PhieuDangKy> dicPDK;
        private Dictionary<string, HocVien> dicHV;
        private Dictionary<string, NhanVien> dicNV;
        public XuLyPhieuDangKy()
        {
            dicPDK = new Dictionary<string, PhieuDangKy>();
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
            this.dicPDK = duLieu.layDSPhieuDangKy();
            this.dicHV= duLieu.layDSHocVien();
            this.dicNV= duLieu.LayDanhSachNhanVien();            
        }
        public XuLyPhieuDangKy(Dictionary<string, PhieuDangKy> dicPDK)
        {
            this.dicPDK = dicPDK;
        }
        public Dictionary<string, PhieuDangKy> DsPhieuDangKy
        {
            get { return dicPDK; }
        }
        public Dictionary<string, HocVien> hienDSHocVien()
        {
            return dicHV;
        }
        public Dictionary<string, NhanVien> hienDSNhanVien()
        {
            return dicNV;
        }
        public bool kiemtraMaPDK(string maPDK)
        {
            return dicPDK.ContainsKey(maPDK);
        }
        public bool themPhieuDangKy(PhieuDangKy pdk)
        {
            if (this.dicPDK.ContainsKey(pdk.MaPDK))
            {
                return false;
            }
            else
            {
                dicPDK.Add(pdk.MaPDK, pdk);
                return true;
            }
        }
        public bool themChiTietDangKy(PhieuDangKy pdk, ChiTietDangKy ct)
        {
            if (pdk.DSChiTiet.ContainsKey(ct.Lop_KhoaHoc.MaL_KH))
            {
                return false;
            }
            else
            {
                pdk.DSChiTiet.Add(ct.Lop_KhoaHoc.MaL_KH, ct);
                return true;
            }
        }
        public bool xoaChiTietDangKy(PhieuDangKy pdk, string maLopKhoaHoc)
        {
            if (pdk.DSChiTiet.ContainsKey(maLopKhoaHoc))
            {
                pdk.DSChiTiet.Remove(maLopKhoaHoc);
                return true;
            }
            return false;
        }
        public bool suaPhieuDangKy(PhieuDangKy pdk)
        {
            if (this.dicPDK.ContainsKey(pdk.MaPDK))
            {
                dicPDK[pdk.MaPDK] = pdk;
                return true;
            }
            return false;
        }
        public bool xoaPhieuDangKy(string maPDK)
        {
            if (this.dicPDK.ContainsKey(maPDK))
            {
                dicPDK.Remove(maPDK);
                return true;
            }
            return false;
        }
        public Dictionary<string, PhieuDangKy> timPhieuDangKyTheoMa(string maPDK)
        {
            Dictionary<string, PhieuDangKy> ketQua = new Dictionary<string, PhieuDangKy>();
            foreach (PhieuDangKy pdk in dicPDK.Values)
            {
                if (pdk.MaPDK.Contains(maPDK))
                {
                    ketQua.Add(pdk.MaPDK, pdk);
                }
            }
            return ketQua;
        }
        public Dictionary<string, PhieuDangKy> layDSPhieuDangKy()
        {
            return dicPDK;
        }
        public Dictionary<string, ChiTietDangKy> hienDSChiTietDangKy(PhieuDangKy pdk)
        {
            return pdk.DSChiTiet;
        }
        public Dictionary<string, PhieuDangKy> layDSPhieuDangKyMoi(Dictionary<string, PhieuDangKy> dsMoi)
        {
            return dsMoi;
        }
    }
}
