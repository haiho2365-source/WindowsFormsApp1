using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DALQLBH
{
    public class DALLoaiSanPham : DBconnect
    {
        
        public DataTable loadLoaiSanPham()
        {
            try
            {
                conn.Open();
                DataTable dataTable = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("select MaLoai, TenLoai from LoaiSanPham", conn);
                da.Fill(dataTable);
                return dataTable;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                conn.Close();

            } 
        }
    }
}
        
 
    
        
        
        
    

