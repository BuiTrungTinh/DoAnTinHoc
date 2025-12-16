using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTinHoc_2
{
    [Serializable]
    public class KhoaHoc
    {
        private string makh, tenkh;
        private DateTime thoigianbatdau, thoigianketthuc;
        public string MaKhoaHoc
        {
            get { return makh; }
            set { makh = value; }
        }
        public string TenKhoaHoc
        {
            get { return tenkh; }
            set { tenkh = value; }
        }
        public DateTime ThoiGianBatDau
        {
            get { return thoigianbatdau; }
            set { thoigianbatdau = value; }
        }
        public DateTime ThoiGianKetThuc
        {
            get { return thoigianketthuc; }
            set { thoigianketthuc = value; }
        }
        public KhoaHoc()
        {
            MaKhoaHoc="";
            TenKhoaHoc="";
            ThoiGianBatDau=DateTime.Now;
            ThoiGianKetThuc=DateTime.Now;
        }
        public KhoaHoc(string makh, string tenkh, DateTime thoigianbatdau, DateTime thoigianketthuc)
        {
            MaKhoaHoc = makh;
            TenKhoaHoc = tenkh;
            ThoiGianBatDau = thoigianbatdau;
            ThoiGianKetThuc = thoigianketthuc;
        }
    }
}
