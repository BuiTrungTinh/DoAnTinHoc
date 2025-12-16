using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    public class XuLyNhanVien
    {
        private Dictionary<string, NhanVien> dicNV;
        public XuLyNhanVien()
        {
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
            this.dicNV = duLieu.LayDanhSachNhanVien();
        }
        public XuLyNhanVien(Dictionary<string, NhanVien> dicNV)
        {
            this.dicNV = dicNV;
        }
        public Dictionary<string, NhanVien> DsNhanVien
        {
            get { return dicNV; }
        }
        public bool kiemtraMaNV(string maNV)
        {
            return dicNV.ContainsKey(maNV);
        }
        public bool themNhanVien(NhanVien nv)
        {
            if (this.dicNV.ContainsKey(nv.MaNV))
            {
                return false;
            }
            else
            {
                dicNV.Add(nv.MaNV, nv);
                return true;
            }
        }
        public bool suaNhanVien(NhanVien nv)
        {
            if (this.dicNV.ContainsKey(nv.MaNV))
            {
                dicNV[nv.MaNV] = nv;
                return true;
            }
            return false;
        }
        public bool xoaNhanVien(string maNV)
        {
            if (this.dicNV.ContainsKey(maNV))
            {
                dicNV.Remove(maNV);
                return true;
            }
            return false;
        }

        public Dictionary<string, NhanVien> TimKiemNhanVienTheoTen(string tennv)
        {
            Dictionary<string, NhanVien> ketqua = new Dictionary<string, NhanVien>();
            string tennvLower = tennv.ToLower();
            foreach (NhanVien nv in dicNV.Values)
            {
                if (nv.TenNV.ToLower().Contains(tennvLower))
                {
                    ketqua.Add(nv.MaNV, nv);
                }
            }
            return ketqua;
        }
        public Dictionary<string, NhanVien> LayDanhSachNhanVien()
        {
            return dicNV;
        }
        public Dictionary<string, NhanVien> LayDanhSachNhanVienMoi(Dictionary<string, NhanVien> nvMoi)
        {
            return nvMoi;
        }

    }
}
