using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using DALQLBH;
using DTOQLBH;

namespace BUSQLBH
{

    public class BUSSanPham
    {
        DALSanPham dalSanPham = new DALSanPham();
        public DataTable loadSanPham()
        {
            return dalSanPham.loadSanPham();
        }

        public bool insertSanPham(DTOSanPham spMoi)
        {
            spMoi.TenSP = "[check] " + spMoi.TenSP;
            return dalSanPham.insertSanPham(spMoi);
        }
    }

    

  } 

