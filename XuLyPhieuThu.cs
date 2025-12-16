using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace DoAnTinHoc_2
{
    public class XuLyPhieuThu
    {
        private Dictionary<string, PhieuThu> dsPhieuThu;
        private Dictionary<string, NhanVien> dsNhanVien;
        private Dictionary<string, HocVien> dsHocVien;
        private Dictionary<string, PhieuDangKy> dsPhieuDangKy;
        public XuLyPhieuThu()
        {
            dsPhieuThu = new Dictionary<string, PhieuThu>();
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
            this.dsPhieuThu=duLieu.layDSPhieuThu();
            this.dsNhanVien= duLieu.LayDanhSachNhanVien();
            this.dsHocVien= duLieu.layDSHocVien();
            this.dsPhieuDangKy= duLieu.layDSPhieuDangKy();
        }
        public XuLyPhieuThu(Dictionary<string, PhieuThu> dsPhieuThu)
        {
            this.dsPhieuThu= dsPhieuThu;
        }
        public Dictionary<string, PhieuThu> danhSachPhieuThu
        {
            get { return dsPhieuThu; }
        }
        public bool KiemTraMaPhieuThu(string maPhieu)
        {
            return dsPhieuThu.ContainsKey(maPhieu);
        }
        public Dictionary<string, NhanVien> hienDSNhanVien()
        {
            return dsNhanVien;
        }
        public Dictionary<string, HocVien> hienDSHocVien()
        {
            return dsHocVien;
        }
        public Dictionary<string, PhieuDangKy> layDSPhieuDangKy()
        {
            return dsPhieuDangKy;
        }
        public Dictionary<string, PhieuThu> LayDSPhieuThu()
        {
            return dsPhieuThu;
        }
        public Dictionary<string, PhieuThu> DsPhieuThu(Dictionary<string, PhieuThu> dsMoi)
        {
            return dsMoi;
        }
        public bool them(PhieuThu p)
        {
            if (dsPhieuThu.ContainsKey(p.MaPhieuThu))
            {
                return false;
            }
            else
            {
                dsPhieuThu.Add(p.MaPhieuThu, p);
                return true;
            }
        }
        public bool sua(PhieuThu p)
        {
            if (dsPhieuThu.ContainsKey(p.MaPhieuThu))
            {
                dsPhieuThu[p.MaPhieuThu]=p;
                return true;
            }
            return false;
        }
        public bool xoa(string ma)
        {
            if (dsPhieuThu.ContainsKey(ma))
            {
                dsPhieuThu.Remove(ma);
                return true;
            }
            return false;
        }
        public Dictionary<string, PhieuThu> timPhieuThuTheoMa(string ma)
        {
            Dictionary<string, PhieuThu> dsTimThay= new Dictionary<string, PhieuThu> ();
            foreach (PhieuThu p in dsPhieuThu.Values)
            {
                if (p.MaPhieuThu.Contains(ma))
                {
                    dsTimThay.Add(p.MaPhieuThu, p);
                }
            }
            return dsTimThay;
        }
        public Dictionary<string, PhieuThu> layDSPhieuThu()
        {
            return dsPhieuThu;
        }
        public Dictionary<string, PhieuThu> layDSPhieuThuMoi(Dictionary<string, PhieuThu> dsMoi)
        {
            return dsMoi;
        }
    }
}
