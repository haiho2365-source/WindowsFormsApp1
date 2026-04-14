using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALQLBH;
namespace BUSQLBH
{
    public class BUSLoaiSanPham
    {
        DALLoaiSanPham dalloaisanpham = new DALLoaiSanPham();
        public DataTable loadLoaiSanPham()
        {
            return dalloaisanpham.loadLoaiSanPham();
        }
    }
}
