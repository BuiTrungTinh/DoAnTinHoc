using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    public class XuLyChiTietDangKy
    {
        public XuLyChiTietDangKy()
        {            
            TruyCapDuLieu duLieu = TruyCapDuLieu.khoiTao();
        }
        
        public XuLyChiTietDangKy(Dictionary<string, ChiTietDangKy> dsChiTiet)
        {
        }
        /*public Dictionary<string, ChiTietDangKy> DsChiTietDangKy
        {
            get { return dsChiTiet; }
        }*/
       /* public Dictionary<string,Lop_KhoaHoc> hienDSLopHoc()
        {
            Dictionary<string, Lop_KhoaHoc> dsLopHoc = new Dictionary<string, Lop_KhoaHoc>();
            foreach (Lop_KhoaHoc lkh in dsLopKhoaHoc.Values)
            {
                if (!dsLopHoc.ContainsKey(lkh.CuaLopHoc.MaLop))
                {
                    dsLopHoc.Add(lkh.CuaLopHoc.MaLop, lkh);
                }
            }
            return dsLopHoc;
        } */
    /*    public Dictionary<string, Lop_KhoaHoc> hienDSKhoaHoc()
        {
            Dictionary<string, Lop_KhoaHoc> dsKhoaHoc = new Dictionary<string, Lop_KhoaHoc>();
            foreach (Lop_KhoaHoc lkh in dsLopKhoaHoc.Values)
            {
                if (!dsKhoaHoc.ContainsKey(lkh.CuaKhoaHoc.MaKhoaHoc))
                {
                    dsKhoaHoc.Add(lkh.CuaKhoaHoc.MaKhoaHoc, lkh);
                }
            }
            return dsKhoaHoc;
        }*/
        //public bool themChiTietDangKy(PhieuDangKy pdk, ChiTietDangKy ct)
        //{

        //    if (pdk.DSChiTiet.ContainsKey(ct.Lop_KhoaHoc.MaL_KH))
        //    {
        //        return false;
        //    }
        //    else
        //    {
        //        pdk.DSChiTiet.Add(ct.Lop_KhoaHoc.MaL_KH, ct);
        //        return true;
        //    }

        //}
        
        

    }
}
