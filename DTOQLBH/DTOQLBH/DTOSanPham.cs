using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DTOQLBH
{
    public class DTOSanPham
    {
        private string _MaSP;
        private string _TenSP;
        private string _DVTinh;
        private int _DonGia;
        private string _MaLoai;

        public string MaSP { get => _MaSP; set => _MaSP = value; }
        public string TenSP { get => _TenSP; set => _TenSP = value; }
        public string DVTinh { get => _DVTinh; set => _DVTinh = value; }
        public int DonGia { get => _DonGia; set => _DonGia = value; }
        public string MaLoai { get => _MaLoai; set => _MaLoai = value; }

        public DTOSanPham(string maSP, string tenSP, string dVTinh, int donGia, string maLoai)
        {
           this._MaSP = maSP;
            this._TenSP = tenSP;
            this._DVTinh = dVTinh;
            this._DonGia = donGia;
            this._MaLoai = maLoai;

        }
        public DTOSanPham() { }
    }
}
