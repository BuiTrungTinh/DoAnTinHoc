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
    [Serializable]
    public class TruyCapDuLieu
    {
        private static TruyCapDuLieu instance = null;
        private Dictionary<string, HocVien> dsHocVien;
        private Dictionary<string, LopHoc> dsLopHoc;
        private Dictionary<string, KhoaHoc> dsKhoaHoc;
        private Dictionary<string, NhanVien> dsNhanVien;
        private Dictionary<string, Lop_KhoaHoc> dsLop_KhoaHoc;
        private Dictionary<string, PhieuDangKy> dsPhieuDangKy;
        private Dictionary<string, PhieuThu> dsPhieuThu;

        private TruyCapDuLieu()
        {
            dsHocVien = new Dictionary<string, HocVien>();
            dsLopHoc= new Dictionary<string, LopHoc>();
            dsKhoaHoc= new Dictionary<string, KhoaHoc>();
            dsNhanVien= new Dictionary<string, NhanVien>();
            dsLop_KhoaHoc= new Dictionary<string, Lop_KhoaHoc>();
            dsPhieuDangKy= new Dictionary<string, PhieuDangKy>();
            dsPhieuThu= new Dictionary<string, PhieuThu>();
        }
        public static TruyCapDuLieu khoiTao()
        {
            if(instance == null)
                instance = new TruyCapDuLieu();
            return instance;
        }
        public Dictionary<string, NhanVien> LayDanhSachNhanVien()
        {
            return dsNhanVien;
        }
        public Dictionary<string, LopHoc> LayDanhSachLopHoc()
        {
            return dsLopHoc;
        }
        public Dictionary<string, Lop_KhoaHoc> layDSLopKhoaHoc()
        {
            return dsLop_KhoaHoc;
        }
        public Dictionary<string, KhoaHoc> LayDanhSachKhoaHoc()
        {
            return dsKhoaHoc;
        }
        public Dictionary<string, HocVien> layDSHocVien()
        {
            return dsHocVien;
        }
        public Dictionary<string, PhieuDangKy> layDSPhieuDangKy()
        {
            return dsPhieuDangKy;
        }
        public Dictionary<string, PhieuThu> layDSPhieuThu()
        {
            return dsPhieuThu;
        }
        public static bool docFile(string tenFile)
        {
            try
            {
                FileStream fs = new FileStream(tenFile, FileMode.Open);
                BinaryFormatter bf = new BinaryFormatter();
                instance = (TruyCapDuLieu)bf.Deserialize(fs);
                fs.Close();
                return true;
            }
            catch (Exception ex) { return false; }
        }
        public static bool ghiFile(string tenFile)
        {
            try
            {
                FileStream fs = new FileStream(tenFile, FileMode.Create);
                BinaryFormatter bf= new BinaryFormatter();
                bf.Serialize(fs, instance);
                fs.Close();
                return true;
            }
            catch(Exception ex) { return false; }
        }
    }
}
